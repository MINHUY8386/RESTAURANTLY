using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;
using RestaurantlyMvc.Models.ViewModels;

namespace RestaurantlyMvc.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _db;

        public PaymentController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var id = HttpContext.Session.GetInt32("PendingReservationId");
            if (id is null or 0) return View("NotFound");

            var reservation = await _db.Reservations
                .Include(r => r.PreOrderItems)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null) return View("NotFound");

            var settings = await _db.SystemSettings.FirstOrDefaultAsync() ?? new SystemSettings();
            var vm = new PaymentViewModel
            {
                Reservation = reservation,
                Method = "qr",
                RestaurantName = settings.RestaurantName,
                BankCode = settings.BankCode,
                BankAccountNumber = settings.BankAccountNumber,
                BankAccountName = settings.BankAccountName
            };
            vm.QrImageUrl = BuildQrUrl(reservation, settings);
            vm.BankAppDeeplinks = BuildBankAppDeeplinks(reservation, settings);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(string method)
        {
            var id = HttpContext.Session.GetInt32("PendingReservationId");
            if (id is null or 0) return RedirectToAction("Index", "Home");

            var reservation = await _db.Reservations.FindAsync(id);
            if (reservation == null) return RedirectToAction("Index", "Home");

            // Simulated payment processing: the deposit is received, but the booking still
            // needs staff review, so it stays "Chờ xử lý" (Pending) until an admin/staff
            // member explicitly moves it forward in Admin > Đặt bàn.
            reservation.IsPaid = true;
            await _db.SaveChangesAsync();

            HttpContext.Session.Remove("PendingReservationId");
            TempData["PaymentSuccessName"] = reservation.Name;
            return RedirectToAction("Success");
        }

        [HttpGet]
        public IActionResult Success()
        {
            if (TempData["PaymentSuccessName"] == null) return RedirectToAction("Index", "Home");
            ViewBag.Name = TempData["PaymentSuccessName"];
            return View();
        }

        // Real, scannable VietQR code for the restaurant's own bank account. Any VietQR-compliant
        // app (all major Vietnamese banks, plus e-wallets such as MoMo/ZaloPay via their "Quét mã"
        // scanner) can read this code directly - no partner registration or API key required for
        // the basic image endpoint.
        private static string BuildQrUrl(Reservation r, SystemSettings s)
        {
            var addInfo = Uri.EscapeDataString($"DAT BAN {r.Name} {r.Phone}");
            var accountName = Uri.EscapeDataString(s.BankAccountName);
            return $"https://img.vietqr.io/image/{s.BankCode}-{s.BankAccountNumber}-compact.png?amount={(long)r.DepositAmount}&addInfo={addInfo}&accountName={accountName}";
        }

        // "Mở app ngân hàng để thanh toán nhanh" buttons: on a phone, these deep-links jump straight
        // into the chosen app with the transfer already filled in, instead of having to scan the QR
        // with a second device. Format documented at https://www.vietqr.io/danh-sach-api/deeplink-app-ngan-hang/
        private static List<BankAppLink> BuildBankAppDeeplinks(Reservation r, SystemSettings s)
        {
            var amount = (long)r.DepositAmount;
            var content = Uri.EscapeDataString($"DAT BAN {r.Name} {r.Phone}");
            var beneficiary = Uri.EscapeDataString(s.BankAccountName);
            var ba = $"{s.BankAccountNumber}@{s.BankCode}";

            string Link(string app) =>
                $"https://dl.vietqr.io/pay?app={app}&ba={ba}&am={amount}&tn={content}&bn={beneficiary}";

            return new List<BankAppLink>
            {
                new("BIDV SmartBanking", Link("bidv")),
                new("MoMo", Link("momo")),
                new("Vietcombank", Link("vcb")),
                new("MB Bank", Link("mbbank")),
                new("Techcombank", Link("techcombank")),
                new("ZaloPay", Link("zalopay")),
            };
        }
    }
}

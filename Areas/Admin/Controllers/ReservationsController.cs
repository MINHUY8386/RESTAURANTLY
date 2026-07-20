using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _db;
        public ReservationsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Reservations
                .Include(r => r.PreOrderItems)
                .OrderByDescending(r => r.Id)
                .ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ReservationStatus status)
        {
            var r = await _db.Reservations.FindAsync(id);
            if (r != null)
            {
                var wasCompleted = r.Status == ReservationStatus.Completed;
                var isNowCompleted = status == ReservationStatus.Completed;

                if (wasCompleted != isNowCompleted && r.UserAccountId is int uid)
                {
                    var account = await _db.UserAccounts.FindAsync(uid);
                    if (account != null)
                    {
                        if (isNowCompleted)
                        {
                            // Order just finished -> now it actually counts as revenue.
                            account.TotalReservations += 1;
                            account.TotalSpent += r.DepositAmount;
                        }
                        else
                        {
                            // Admin moved it back out of "Hoàn thành" -> undo the stats.
                            account.TotalReservations = Math.Max(0, account.TotalReservations - 1);
                            account.TotalSpent = Math.Max(0, account.TotalSpent - r.DepositAmount);
                        }
                    }
                }

                r.Status = status;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _db.Reservations.Include(x => x.PreOrderItems).FirstOrDefaultAsync(x => x.Id == id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var r = await _db.Reservations.FindAsync(id);
            if (r != null)
            {
                _db.Reservations.Remove(r);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã xóa đặt bàn.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

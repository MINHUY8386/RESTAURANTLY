using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class SettingsController : Controller
    {
        private readonly AppDbContext _db;
        public SettingsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var settings = await _db.SystemSettings.FirstOrDefaultAsync();
            return View(settings ?? new SystemSettings());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SystemSettings model)
        {
            if (!ModelState.IsValid) return View(model);

            var existing = await _db.SystemSettings.FirstOrDefaultAsync();
            if (existing == null)
            {
                _db.SystemSettings.Add(model);
            }
            else
            {
                existing.RestaurantName = model.RestaurantName;
                existing.Address = model.Address;
                existing.Phone = model.Phone;
                existing.Email = model.Email;
                existing.OpenHours = model.OpenHours;
                existing.FacebookUrl = model.FacebookUrl;
                existing.InstagramUrl = model.InstagramUrl;
                existing.TwitterUrl = model.TwitterUrl;
                existing.DepositPerGuest = model.DepositPerGuest;
                existing.BankCode = model.BankCode;
                existing.BankAccountNumber = model.BankAccountNumber;
                existing.BankAccountName = model.BankAccountName;
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Cập nhật cài đặt thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}

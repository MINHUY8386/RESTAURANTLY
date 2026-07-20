using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;
        public DashboardController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalReservations = await _db.Reservations.CountAsync();
            ViewBag.TotalMenuItems = await _db.MenuItems.CountAsync();
            ViewBag.TotalStaff = await _db.StaffItems.CountAsync();
            ViewBag.TotalContacts = await _db.ContactMessages.CountAsync();

            // SQLite's EF Core provider cannot translate Sum() over a decimal column into SQL,
            // so pull the (small) set of deposit amounts back and sum them in memory instead.
            var paidDeposits = await _db.Reservations.Where(r => r.Status == ReservationStatus.Completed).Select(r => r.DepositAmount).ToListAsync();
            ViewBag.TotalRevenue = paidDeposits.Sum();

            ViewBag.RecentReservations = await _db.Reservations
                .OrderByDescending(r => r.Id).Take(3).ToListAsync();
            ViewBag.RecentContacts = await _db.ContactMessages
                .OrderByDescending(c => c.Id).Take(3).ToListAsync();

            return View();
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;
using RestaurantlyMvc.Models.ViewModels;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class RevenueController : Controller
    {
        private readonly AppDbContext _db;
        public RevenueController(AppDbContext db) => _db = db;

        private static readonly string[] MonthLabels =
            { "Th.1", "Th.2", "Th.3", "Th.4", "Th.5", "Th.6", "Th.7", "Th.8", "Th.9", "Th.10", "Th.11", "Th.12" };

        public async Task<IActionResult> Index()
        {
            // Years that actually have at least one paid order, for the year dropdown.
            var years = await _db.Reservations
                .Where(r => r.Status == ReservationStatus.Completed)
                .Select(r => r.Date.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();
            if (!years.Contains(DateTime.Now.Year)) years.Insert(0, DateTime.Now.Year);
            ViewBag.Years = years;
            return View();
        }

        // Only reservations an admin has marked "Hoàn thành" (Completed) count towards revenue -
        // "Chờ xử lý", "Đã xác nhận" or "Đã huỷ" orders never contribute here.
        [HttpGet]
        public async Task<IActionResult> Data(string period = "month", int year = 0, int month = 0)
        {
            if (year <= 0) year = DateTime.Now.Year;
            if (month <= 0) month = DateTime.Now.Month;

            var paid = await _db.Reservations
                .Where(r => r.Status == ReservationStatus.Completed)
                .Select(r => new { r.Date, r.DepositAmount })
                .ToListAsync();

            var result = new RevenueDataResult();

            switch (period)
            {
                case "day":
                    var daysInMonth = DateTime.DaysInMonth(year, month);
                    var byDay = paid.Where(r => r.Date.Year == year && r.Date.Month == month)
                                     .GroupBy(r => r.Date.Day)
                                     .ToDictionary(g => g.Key, g => (Sum: g.Sum(x => x.DepositAmount), Count: g.Count()));
                    for (int d = 1; d <= daysInMonth; d++)
                    {
                        byDay.TryGetValue(d, out var v);
                        result.Points.Add(new RevenuePoint { Label = d.ToString(), Amount = v.Sum, OrderCount = v.Count });
                    }
                    break;

                case "quarter":
                    var byQuarter = paid.Where(r => r.Date.Year == year)
                                         .GroupBy(r => (r.Date.Month - 1) / 3 + 1)
                                         .ToDictionary(g => g.Key, g => (Sum: g.Sum(x => x.DepositAmount), Count: g.Count()));
                    for (int q = 1; q <= 4; q++)
                    {
                        byQuarter.TryGetValue(q, out var v);
                        result.Points.Add(new RevenuePoint { Label = $"Quý {q}", Amount = v.Sum, OrderCount = v.Count });
                    }
                    break;

                case "year":
                    var byYear = paid.GroupBy(r => r.Date.Year)
                                      .ToDictionary(g => g.Key, g => (Sum: g.Sum(x => x.DepositAmount), Count: g.Count()));
                    var minYear = byYear.Keys.Any() ? Math.Min(byYear.Keys.Min(), DateTime.Now.Year - 2) : DateTime.Now.Year - 2;
                    var maxYear = byYear.Keys.Any() ? Math.Max(byYear.Keys.Max(), DateTime.Now.Year) : DateTime.Now.Year;
                    for (int y = minYear; y <= maxYear; y++)
                    {
                        byYear.TryGetValue(y, out var v);
                        result.Points.Add(new RevenuePoint { Label = y.ToString(), Amount = v.Sum, OrderCount = v.Count });
                    }
                    break;

                default: // month
                    var byMonth = paid.Where(r => r.Date.Year == year)
                                       .GroupBy(r => r.Date.Month)
                                       .ToDictionary(g => g.Key, g => (Sum: g.Sum(x => x.DepositAmount), Count: g.Count()));
                    for (int m = 1; m <= 12; m++)
                    {
                        byMonth.TryGetValue(m, out var v);
                        result.Points.Add(new RevenuePoint { Label = MonthLabels[m - 1], Amount = v.Sum, OrderCount = v.Count });
                    }
                    break;
            }

            result.Total = result.Points.Sum(p => p.Amount);
            result.TotalOrders = result.Points.Sum(p => p.OrderCount);
            return Json(result);
        }
    }
}

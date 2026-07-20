using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _db;
        public UsersController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? search, string role = "all", string status = "all")
        {
            var query = _db.UserAccounts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(u => u.Name.ToLower().Contains(s) || u.Email.ToLower().Contains(s) || u.Phone.Contains(search));
            }
            if (role != "all" && Enum.TryParse<UserRole>(role, true, out var roleEnum))
                query = query.Where(u => u.Role == roleEnum);
            if (status != "all" && Enum.TryParse<UserStatus>(status, true, out var statusEnum))
                query = query.Where(u => u.Status == statusEnum);

            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewBag.Status = status;

            return View(await query.OrderByDescending(u => u.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult Create() => View(new UserAccount());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserAccount model, string password)
        {
            ModelState.Remove(nameof(UserAccount.PasswordHash));
            ModelState.Remove(nameof(UserAccount.PasswordSalt));

            if (await _db.UserAccounts.AnyAsync(u => u.Email.ToLower() == model.Email.ToLower()))
                ModelState.AddModelError(nameof(model.Email), "Email này đã tồn tại.");

            if (!ModelState.IsValid) return View(model);

            var salt = PasswordHasher.GenerateSalt();
            model.PasswordSalt = salt;
            model.PasswordHash = PasswordHasher.Hash(string.IsNullOrEmpty(password) ? "123456" : password, salt);

            _db.UserAccounts.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã thêm người dùng mới.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _db.UserAccounts.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserAccount model, string? newPassword)
        {
            if (id != model.Id) return NotFound();
            ModelState.Remove(nameof(UserAccount.PasswordHash));
            ModelState.Remove(nameof(UserAccount.PasswordSalt));

            var existing = await _db.UserAccounts.FindAsync(id);
            if (existing == null) return NotFound();

            if (await _db.UserAccounts.AnyAsync(u => u.Id != id && u.Email.ToLower() == model.Email.ToLower()))
                ModelState.AddModelError(nameof(model.Email), "Email này đã được sử dụng bởi tài khoản khác.");

            if (!ModelState.IsValid) return View(model);

            existing.Name = model.Name;
            existing.Email = model.Email;
            existing.Phone = model.Phone;
            existing.Role = model.Role;
            existing.Status = model.Status;
            existing.TotalReservations = model.TotalReservations;
            existing.TotalSpent = model.TotalSpent;

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                var salt = PasswordHasher.GenerateSalt();
                existing.PasswordSalt = salt;
                existing.PasswordHash = PasswordHasher.Hash(newPassword, salt);
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật người dùng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var user = await _db.UserAccounts.FindAsync(id);
            if (user != null)
            {
                user.Status = user.Status == UserStatus.Active ? UserStatus.Blocked : UserStatus.Active;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _db.UserAccounts.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _db.UserAccounts.FindAsync(id);
            if (user != null)
            {
                _db.UserAccounts.Remove(user);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã xóa người dùng.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

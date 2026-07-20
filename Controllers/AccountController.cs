using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;
using RestaurantlyMvc.Models.ViewModels;

namespace RestaurantlyMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var input = model.UsernameOrEmail.Trim();

            var user = await _db.UserAccounts.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == input.ToLower() || u.Name.ToLower() == input.ToLower());

            if (user == null || !PasswordHasher.Verify(model.Password, user.PasswordSalt, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Thông tin đăng nhập không chính xác.");
                return View(model);
            }

            if (user.Status == UserStatus.Blocked)
            {
                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ với ban quản lý.");
                return View(model);
            }

            await SignInUser(user);

            if (user.Role is UserRole.Admin or UserRole.Staff)
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var existingByEmail = await _db.UserAccounts.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());

            if (existingByEmail != null && !existingByEmail.IsGuestAccount)
            {
                ModelState.AddModelError(nameof(model.Email), "Email này đã được đăng ký.");
                return View(model);
            }
            if (await _db.UserAccounts.AnyAsync(u => u.Id != (existingByEmail != null ? existingByEmail.Id : 0) && u.Name.ToLower() == model.Name.ToLower()))
            {
                ModelState.AddModelError(nameof(model.Name), "Tên đăng nhập này đã được sử dụng.");
                return View(model);
            }

            var salt = PasswordHasher.GenerateSalt();

            if (existingByEmail != null)
            {
                // This email previously booked as a guest - claim that account instead of
                // creating a duplicate, so past reservation/spending history carries over.
                existingByEmail.Name = model.Name;
                existingByEmail.Phone = model.Phone;
                existingByEmail.PasswordSalt = salt;
                existingByEmail.PasswordHash = PasswordHasher.Hash(model.Password, salt);
                existingByEmail.IsGuestAccount = false;
            }
            else
            {
                _db.UserAccounts.Add(new UserAccount
                {
                    Name = model.Name,
                    Email = model.Email,
                    Phone = model.Phone,
                    Role = UserRole.Customer,
                    Status = UserStatus.Active,
                    PasswordSalt = salt,
                    PasswordHash = PasswordHasher.Hash(model.Password, salt)
                });
            }
            await _db.SaveChangesAsync();

            TempData["RegisterSuccess"] = "Đăng ký tài khoản thành công! Bạn có thể dùng tài khoản này để đăng nhập.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();

        // Customer-facing "Tài khoản của tôi" page: their own booking history + any
        // replies staff have sent to their contact messages (matched by e-mail).
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyAccount()
        {
            var idClaim = User.FindFirst("UserAccountId")?.Value;
            if (!int.TryParse(idClaim, out var userId)) return RedirectToAction("Login");

            var user = await _db.UserAccounts.FindAsync(userId);
            if (user == null) return RedirectToAction("Login");

            var reservations = await _db.Reservations
                .Include(r => r.PreOrderItems)
                .Where(r => r.UserAccountId == userId)
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            var messages = await _db.ContactMessages
                .Where(m => m.Email.ToLower() == user.Email.ToLower())
                .OrderByDescending(m => m.Id)
                .ToListAsync();

            return View(new MyAccountViewModel
            {
                CurrentUser = user,
                Reservations = reservations,
                Messages = messages
            });
        }

        private async Task SignInUser(UserAccount user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new("UserAccountId", user.Id.ToString()),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = true });
        }
    }
}

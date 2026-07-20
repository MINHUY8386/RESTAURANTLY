using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;
using RestaurantlyMvc.Models.ViewModels;

namespace RestaurantlyMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private const int PageSize = 6;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Settings = await _db.SystemSettings.FirstOrDefaultAsync() ?? new SystemSettings();
            ViewBag.Staff = await _db.StaffItems.ToListAsync();
            ViewBag.AllMenuItems = await _db.MenuItems.OrderBy(m => m.Id).ToListAsync();
            return View();
        }

        // AJAX: returns the menu grid + pagination partial for a given category/page,
        // used by the client-side filter/pagination controls (extra feature: no full page reload).
        [HttpGet]
        public async Task<IActionResult> MenuGrid(string category = "all", int page = 1)
        {
            var query = _db.MenuItems.AsQueryable();
            if (!string.IsNullOrEmpty(category) && category != "all")
                query = query.Where(m => m.Category == category);

            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            var items = await query.OrderBy(m => m.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.Category = category;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            return PartialView("_MenuGridPartial", items);
        }

        [HttpGet]
        public async Task<IActionResult> MenuDetails(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item == null) return NotFound();
            return PartialView("_MenuDetailsPartial", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookTable(BookTableViewModel model)
        {
            var settings = await _db.SystemSettings.FirstOrDefaultAsync() ?? new SystemSettings();

            if (!ModelState.IsValid)
            {
                ViewBag.Settings = settings;
                ViewBag.Staff = await _db.StaffItems.ToListAsync();
                ViewBag.AllMenuItems = await _db.MenuItems.OrderBy(m => m.Id).ToListAsync();
                ViewBag.BookTableError = true;
                return View("Index");
            }

            var reservation = new Reservation
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Date = model.Date,
                Time = model.Time,
                Guests = model.Guests,
                Message = model.Message,
                TableLocation = string.IsNullOrWhiteSpace(model.TableLocation) ? "Bất kỳ" : model.TableLocation,
                PreOrderMode = model.PreOrderMode == "preorder" ? PreOrderMode.PreOrder : PreOrderMode.Later,
                DepositAmount = model.Guests * settings.DepositPerGuest,
                Status = ReservationStatus.Pending
            };

            if (reservation.PreOrderMode == PreOrderMode.PreOrder && !string.IsNullOrEmpty(model.PreOrderItemsRaw))
            {
                var menuItems = await _db.MenuItems.ToDictionaryAsync(m => m.Id, m => m.Name);
                foreach (var part in model.PreOrderItemsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var pieces = part.Split(':');
                    if (pieces.Length == 2 && int.TryParse(pieces[0], out var menuId) && int.TryParse(pieces[1], out var qty) && qty > 0)
                    {
                        if (menuItems.TryGetValue(menuId, out var name))
                        {
                            reservation.PreOrderItems.Add(new ReservationPreOrderItem
                            {
                                MenuItemId = menuId,
                                MenuItemName = name,
                                Quantity = qty
                            });
                        }
                    }
                }
            }

            // Link to a customer account so every booking shows up under Admin > Người dùng,
            // whether the person is logged in or booking as a guest.
            var userIdClaim = User.FindFirst("UserAccountId")?.Value;
            if (int.TryParse(userIdClaim, out var uid))
            {
                reservation.UserAccountId = uid;
            }
            else
            {
                // Guest checkout: find an existing account by email, or create a lightweight
                // "guest" account so the customer is tracked (name/phone kept in sync).
                var existing = await _db.UserAccounts.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());
                if (existing != null)
                {
                    existing.Name = model.Name;
                    existing.Phone = model.Phone;
                    reservation.UserAccountId = existing.Id;
                }
                else
                {
                    var salt = PasswordHasher.GenerateSalt();
                    var guestAccount = new UserAccount
                    {
                        Name = model.Name,
                        Email = model.Email,
                        Phone = model.Phone,
                        Role = UserRole.Customer,
                        Status = UserStatus.Active,
                        IsGuestAccount = true,
                        PasswordSalt = salt,
                        PasswordHash = PasswordHasher.Hash(Guid.NewGuid().ToString("N"), salt)
                    };
                    _db.UserAccounts.Add(guestAccount);
                    await _db.SaveChangesAsync();
                    reservation.UserAccountId = guestAccount.Id;
                }
            }

            // Stash in session, mirroring the SPA's react-router `navigate('/payment', {state})`
            _db.Reservations.Add(reservation);
            await _db.SaveChangesAsync();
            HttpContext.Session.SetInt32("PendingReservationId", reservation.Id);

            return RedirectToAction("Index", "Payment");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            ModelState.Remove(nameof(ContactMessage.Status));
            if (ModelState.IsValid)
            {
                model.Status = ContactMessageStatus.Unread;
                model.CreatedAt = DateTime.Now;
                _db.ContactMessages.Add(model);
                await _db.SaveChangesAsync();
                TempData["ContactSuccess"] = "Tin nhắn của bạn đã được gửi. Cảm ơn bạn!";
            }
            else
            {
                TempData["ContactError"] = "Vui lòng điền đầy đủ thông tin hợp lệ.";
            }
            return RedirectToAction("Index", "Home", new { }, "contact");
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}

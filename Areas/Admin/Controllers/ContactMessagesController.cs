using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class ContactMessagesController : Controller
    {
        private readonly AppDbContext _db;
        public ContactMessagesController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string filter = "all")
        {
            var query = _db.ContactMessages.AsQueryable();
            if (filter != "all" && Enum.TryParse<ContactMessageStatus>(filter, true, out var statusEnum))
                query = query.Where(m => m.Status == statusEnum);

            ViewBag.Filter = filter;
            ViewBag.TotalAll = await _db.ContactMessages.CountAsync();
            ViewBag.TotalUnread = await _db.ContactMessages.CountAsync(m => m.Status == ContactMessageStatus.Unread);
            ViewBag.TotalRead = await _db.ContactMessages.CountAsync(m => m.Status == ContactMessageStatus.Read);
            ViewBag.TotalReplied = await _db.ContactMessages.CountAsync(m => m.Status == ContactMessageStatus.Replied);

            return View(await query.OrderByDescending(m => m.Id).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var msg = await _db.ContactMessages.FindAsync(id);
            if (msg == null) return NotFound();
            if (msg.Status == ContactMessageStatus.Unread)
            {
                msg.Status = ContactMessageStatus.Read;
                await _db.SaveChangesAsync();
            }
            return PartialView("_MessageDetailsPartial", msg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int id, string replyText)
        {
            var msg = await _db.ContactMessages.FindAsync(id);
            if (msg != null && !string.IsNullOrWhiteSpace(replyText))
            {
                msg.ReplyText = replyText;
                msg.RepliedAt = DateTime.Now;
                msg.Status = ContactMessageStatus.Replied;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleReplied(int id)
        {
            var msg = await _db.ContactMessages.FindAsync(id);
            if (msg != null)
            {
                msg.Status = msg.Status == ContactMessageStatus.Replied ? ContactMessageStatus.Read : ContactMessageStatus.Replied;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var msg = await _db.ContactMessages.FindAsync(id);
            if (msg != null)
            {
                _db.ContactMessages.Remove(msg);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

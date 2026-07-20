using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class StaffController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public StaffController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index() =>
            View(await _db.StaffItems.OrderBy(s => s.Id).ToListAsync());

        [HttpGet]
        public IActionResult Create() => View(new StaffItem());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StaffItem model, IFormFile? uploadFile)
        {
            if (uploadFile != null && uploadFile.Length > 0)
                model.ImageUrl = await SaveUploadAsync(uploadFile);

            if (!ModelState.IsValid) return View(model);

            _db.StaffItems.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã thêm nhân viên mới.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.StaffItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StaffItem model, IFormFile? uploadFile)
        {
            if (id != model.Id) return NotFound();

            if (uploadFile != null && uploadFile.Length > 0)
                model.ImageUrl = await SaveUploadAsync(uploadFile);

            if (!ModelState.IsValid) return View(model);

            _db.StaffItems.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật thông tin nhân viên.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.StaffItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.StaffItems.FindAsync(id);
            if (item != null)
            {
                _db.StaffItems.Remove(item);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã xóa nhân viên.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveUploadAsync(IFormFile file)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "img", "uploads");
            Directory.CreateDirectory(uploadsDir);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadsDir, fileName);
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/img/uploads/{fileName}";
        }
    }
}

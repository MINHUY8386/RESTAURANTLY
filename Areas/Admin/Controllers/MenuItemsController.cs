using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;
using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOrStaff")]
    public class MenuItemsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public MenuItemsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _db.MenuItems.OrderBy(m => m.Id).ToListAsync());
        }

        [HttpGet]
        public IActionResult Create() => View(new MenuItem());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItem model, IFormFile? uploadFile)
        {
            if (uploadFile != null && uploadFile.Length > 0)
                model.ImageUrl = await SaveUploadAsync(uploadFile);

            if (!ModelState.IsValid) return View(model);

            _db.MenuItems.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã thêm món ăn mới.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MenuItem model, IFormFile? uploadFile)
        {
            if (id != model.Id) return NotFound();

            if (uploadFile != null && uploadFile.Length > 0)
                model.ImageUrl = await SaveUploadAsync(uploadFile);

            if (!ModelState.IsValid) return View(model);

            _db.MenuItems.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật món ăn.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item != null)
            {
                _db.MenuItems.Remove(item);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã xóa món ăn.";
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

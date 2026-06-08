using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Services;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FaceTestController : Controller
    {
        private readonly AiFaceService _ai;
        private readonly AppDbContext _context;

        public FaceTestController(AiFaceService ai, AppDbContext context)
        {
            _ai = ai;
            _context = context;
        }

        // ================== UPLOAD FORM ==================
        [HttpGet]
        public async Task<IActionResult> Upload()
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            return View();
        }

        // ================== HANDLE UPLOAD ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ảnh khuôn mặt");
                return View();
            }

            var embedding = await _ai.EncodeFaceAsync(file);

            ViewBag.Length = embedding.Length;
            return View("Result");
        }
    }
}
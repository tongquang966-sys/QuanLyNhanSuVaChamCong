using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NghiPhepController : Controller
    {
        private readonly AppDbContext _context;

        public NghiPhepController(AppDbContext context)
        {
            _context = context;
        }

        // ===== DANH SÁCH ĐƠN CHỜ DUYỆT =====
        public IActionResult Index()
        {
            var list = _context.DonNghiPheps
                .Include(x => x.NhanVien)
                .Where(x =>
    x.TrangThai == null ||
    x.TrangThai == "" ||
    x.TrangThai == "DaGui" ||
    x.TrangThai == "Đã gửi" ||
    x.TrangThai == "ChoDuyet" ||
    x.TrangThai == "Chờ duyệt" ||
    x.TrangThai == "DangChoDuyet" ||
    x.TrangThai == "Đang chờ duyệt" ||
    x.TrangThai == "Pending" ||
    x.TrangThai == "pending")
                .OrderByDescending(x => x.Id)
                .ToList();

            return View(list);
        }

        // ===== DUYỆT ĐƠN =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duyet(int id)
        {
            var don = _context.DonNghiPheps.FirstOrDefault(x => x.Id == id);
            if (don == null) return NotFound();

            don.TrangThai = "DaDuyet";
            _context.SaveChanges();

            TempData["Success"] = "Đã duyệt đơn nghỉ phép.";
            return RedirectToAction(nameof(Index));
        }

        // ===== TỪ CHỐI ĐƠN =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TuChoi(int id)
        {
            var don = _context.DonNghiPheps.FirstOrDefault(x => x.Id == id);
            if (don == null) return NotFound();

            don.TrangThai = "TuChoi";
            _context.SaveChanges();

            TempData["Success"] = "Đã từ chối đơn nghỉ phép.";
            return RedirectToAction(nameof(Index));
        }

        // ===== XÓA ĐƠN =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var don = _context.DonNghiPheps.FirstOrDefault(x => x.Id == id);
            if (don == null) return NotFound();

            _context.DonNghiPheps.Remove(don);
            _context.SaveChanges();

            TempData["Success"] = "Đã xóa đơn nghỉ phép.";
            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NhanVienController : Controller
    {
        private readonly AppDbContext _context;
        private readonly AttendanceService _attendanceService;

        public NhanVienController(
            AppDbContext context,
            AttendanceService attendanceService)
        {
            _context = context;
            _attendanceService = attendanceService;
        }

        // ===================== DANH SÁCH =====================
        public async Task<IActionResult> Index()
        {
            var list = await _context.NhanViens.ToListAsync();
            return View(list);
        }

        // ===================== DETAILS =====================
        public async Task<IActionResult> Details(int id)
        {
            var nv = await _context.NhanViens
                .Include(x => x.CaLamViec)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (nv == null)
                return NotFound();

            var lichSu = await _context.LichSuChamCongs
                .Where(x => x.NhanVienId == id)
                .OrderByDescending(x => x.Ngay)
                .ToListAsync();

            var vm = _attendanceService.BuildDetails(nv, lichSu);
            return View(vm);
        }

        // ===================== CREATE =====================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            NhanVien nv,
            IFormFile? avatar
        )
        {
            if (!ModelState.IsValid)
                return View(nv);

            if (avatar != null && avatar.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "employees"
                );

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(avatar.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await avatar.CopyToAsync(stream);

                nv.AnhNhanVien = "/uploads/employees/" + fileName;
            }

            _context.NhanViens.Add(nv);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT =====================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();
            return View(nv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NhanVien model)
        {
            if (id != model.Id) return NotFound();

            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            nv.HoTen = model.HoTen;
            nv.Email = model.Email;
            nv.SoDienThoai = model.SoDienThoai;
            nv.ChucVu = model.ChucVu;
            nv.NgaySinh = model.NgaySinh;
            nv.QueQuan = model.QueQuan;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ===================== DELETE =====================
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();
            return View(nv);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv != null)
            {
                _context.NhanViens.Remove(nv);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ===================== GÁN CA =====================
        [HttpGet]
        public async Task<IActionResult> GanCa(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            // 🔥 SỬA LỖI MẤT CA Ở ĐÂY
            ViewBag.CaLamViecs = await _context.CaLamViecs
                .OrderBy(x => x.TenCa)
                .ToListAsync();

            return View(nv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GanCa(
            int id,
            [FromForm] int? CaLamViecId
        )
        {
            if (CaLamViecId == null)
                return BadRequest("Chưa chọn ca làm");

            var ca = await _context.CaLamViecs
                .FirstOrDefaultAsync(x => x.Id == CaLamViecId);

            if (ca == null)
                return BadRequest("Ca làm không tồn tại");

            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            nv.CaLamViecId = ca.Id;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}

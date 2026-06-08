using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers
{
    [Route("api/mobile/admin")]
    [ApiController]
    public class MobileAdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MobileAdminController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // NHÂN VIÊN
        // =========================
        [HttpGet("employees")]
        public async Task<IActionResult> Employees()
        {
            var data = await _context.NhanViens
                .OrderBy(x => x.MaNV)
                .Select(x => new
                {
                    x.Id,
                    x.MaNV,
                    x.HoTen,
                    x.PhongBan,
                    x.CaLam
                })
                .ToListAsync();

            return Ok(new { success = true, data });
        }

        // =========================
        // THỐNG KÊ
        // =========================
        [HttpGet("statistics")]
        public async Task<IActionResult> Statistics()
        {
            var tongNhanVien = await _context.NhanViens.CountAsync();

            var list = await _context.LichSuChamCongs.ToListAsync();

            return Ok(new
            {
                success = true,
                tongNhanVien,
                dungGio = list.Count(x => !x.DiTre),
                diTre = list.Count(x => x.DiTre),
                caSang = list.Count(x => x.MaCa == "SANG"),
                caChieu = list.Count(x => x.MaCa == "CHIEU"),
                caToi = list.Count(x => x.MaCa == "TOI")
            });
        }

        // =========================
        // LỊCH SỬ CHẤM CÔNG
        // =========================
        [HttpGet("history")]
        public async Task<IActionResult> History()
        {
            var data = await _context.LichSuChamCongs
                .Include(x => x.NhanVien)
                .OrderByDescending(x => x.Id)
                .Take(100)
                .Select(x => new
                {
                    x.Id,
                    maNV = x.NhanVien != null ? x.NhanVien.MaNV : "",
                    hoTen = x.NhanVien != null ? x.NhanVien.HoTen : "",
                    ngay = x.Ngay.ToString("dd/MM/yyyy"),
                    gioVao = x.GioVao.ToString(),
                    trangThai = x.DiTre ? "Đi trễ" : "Đúng giờ"
                })
                .ToListAsync();

            return Ok(new { success = true, data });
        }
    }
}
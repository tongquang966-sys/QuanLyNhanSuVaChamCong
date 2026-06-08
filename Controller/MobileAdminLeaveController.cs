using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers
{
    [Route("api/mobile/admin/leave")]
    [ApiController]
    public class MobileAdminLeaveController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MobileAdminLeaveController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var data = await _context.DonNghiPheps
                .Include(x => x.NhanVien)
                .OrderByDescending(x => x.NgayTao)
                .Select(x => new
                {
                    x.Id,
                    hoTen = x.NhanVien != null ? x.NhanVien.HoTen : "",
                    maNV = x.NhanVien != null ? x.NhanVien.MaNV : "",
                    ngayBatDau = x.NgayBatDau.ToString("dd/MM/yyyy"),
                    ngayKetThuc = x.NgayKetThuc.ToString("dd/MM/yyyy"),
                    x.SoNgayNghi,
                    x.LyDo,
                    x.TrangThai,
                    x.NoiDungDon,
                    ngayTao = x.NgayTao.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            return Ok(new { success = true, data });
        }

        [HttpPost("approve/{id}")]
        public async Task<IActionResult> Approve(int id)
        {
            var don = await _context.DonNghiPheps.FindAsync(id);

            if (don == null)
                return Ok(new { success = false, message = "Không tìm thấy đơn" });

            don.TrangThai = "Đã duyệt";
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Đã duyệt đơn nghỉ phép" });
        }

        [HttpPost("hr-approve/{id}")]
        public async Task<IActionResult> HrApprove(int id)
        {
            var don = await _context.DonNghiPheps.FindAsync(id);

            if (don == null)
                return Ok(new { success = false, message = "Không tìm thấy đơn" });

            don.TrangThai = "HR phê duyệt";
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "HR đã phê duyệt đơn" });
        }

        [HttpPost("reject/{id}")]
        public async Task<IActionResult> Reject(int id)
        {
            var don = await _context.DonNghiPheps.FindAsync(id);

            if (don == null)
                return Ok(new { success = false, message = "Không tìm thấy đơn" });

            don.TrangThai = "Từ chối";
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Đã từ chối đơn nghỉ phép" });
        }
    }
}
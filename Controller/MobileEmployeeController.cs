using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers
{
    [Route("api/mobile")]
    [ApiController]
    public class MobileEmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MobileEmployeeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("profile/{maNV}")]
        public async Task<IActionResult> Profile(string maNV)
        {
            try
            {
                var nv = await _context.NhanViens
                    .Include(x => x.CaLamViec)
                    .FirstOrDefaultAsync(x => x.MaNV == maNV);

                if (nv == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Không tìm thấy nhân viên"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        id = nv.Id,
                        maNV = nv.MaNV,
                        hoTen = nv.HoTen,
                        email = nv.Email,
                        soDienThoai = nv.SoDienThoai,
                        queQuan = nv.QueQuan,
                        ngaySinh = nv.NgaySinh.HasValue ? nv.NgaySinh.Value.ToString("dd/MM/yyyy") : "",
                        phongBan = nv.ChucVu,
                        chucVu = nv.ChucVu,
                        quyen = "Employee",
                        caLam = nv.CaLamViec != null ? nv.CaLamViec.TenCa : "",
                        caLamViecId = nv.CaLamViecId,
                        anhNhanVien = nv.AnhNhanVien
                    }
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("statistics/{maNV}")]
        public async Task<IActionResult> Statistics(string maNV)
        {
            try
            {
                var data = await _context.LichSuChamCongs
                    .Include(x => x.NhanVien)
                    .Where(x => x.NhanVien != null && x.NhanVien.MaNV == maNV)
                    .ToListAsync();

                var ngayCong = data.Count(x => x.TrangThai == "DuCong");
                var diTre = data.Count(x => x.DiTre);
                var vang = data.Count(x => x.TrangThai == "Nghi");
                var veSom = data.Count(x => x.VeSom);

                return Ok(new { success = true, ngayCong, diTre, vang, veSom });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("history/{maNV}")]
        public async Task<IActionResult> History(string maNV)
        {
            try
            {
                var data = await _context.LichSuChamCongs
                    .Include(x => x.NhanVien)
                    .Where(x => x.NhanVien != null && x.NhanVien.MaNV == maNV)
                    .OrderByDescending(x => x.Ngay)
                    .Select(x => new
                    {
                        ngay = x.Ngay.ToString("dd/MM/yyyy"),
                        gioVao = x.GioVao != null ? x.GioVao.ToString() : "Chưa có",
                        gioRa = x.GioRa != null ? x.GioRa.ToString() : "Chưa có",
                        trangThai =
                            x.TrangThai == "DuCong" ? "Đủ công" :
                            x.TrangThai == "NuaCong" ? "Nửa công" :
                            x.TrangThai == "Nghi" ? "Vắng" :
                            "Chưa chấm công",
                        ghiChu = x.GhiChu
                    })
                    .ToListAsync();

                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("work-schedule/{maNV}")]
        public async Task<IActionResult> WorkSchedule(string maNV, int month, int year)
        {
            try
            {
                var start = new DateTime(year, month, 1);
                var end = start.AddMonths(1).AddDays(-1);

                var lichLamViec = await _context.LichSuChamCongs
                    .Include(x => x.NhanVien)
                    .Where(x =>
                        x.NhanVien != null &&
                        x.NhanVien.MaNV == maNV &&
                        x.Ngay.Date >= start.Date &&
                        x.Ngay.Date <= end.Date)
                    .ToListAsync();

                var donNghiDaDuyet = await _context.DonNghiPheps
                    .Include(x => x.NhanVien)
                    .Where(x =>
                        x.NhanVien != null &&
                        x.NhanVien.MaNV == maNV &&
                        (
                            x.TrangThai == "Đã duyệt" ||
                            x.TrangThai == "DaDuyet" ||
                            x.TrangThai == "Duyet" ||
                            x.TrangThai == "Approved"
                        ) &&
                        x.NgayBatDau.Date <= end.Date &&
                        x.NgayKetThuc.Date >= start.Date)
                    .ToListAsync();

                var result = new List<object>();

                for (var day = start; day <= end; day = day.AddDays(1))
                {
                    var lich = lichLamViec.FirstOrDefault(x => x.Ngay.Date == day.Date);

                    var nghiPhep = donNghiDaDuyet.Any(x =>
                        x.NgayBatDau.Date <= day.Date &&
                        x.NgayKetThuc.Date >= day.Date);

                    var isSunday = day.DayOfWeek == DayOfWeek.Sunday;

                    string loai = "empty";

                    if (nghiPhep)
                    {
                        loai = "leave";
                    }
                    else if (lich != null)
                    {
                        loai = "work";
                    }
                    else if (isSunday)
                    {
                        loai = "sunday";
                    }

                    result.Add(new
                    {
                        ngay = day.Day,
                        ngayText = day.ToString("dd/MM/yyyy"),
                        maCa = lich?.MaCa ?? "",
                        tenCa = lich?.TenCa ?? "",
                        loai,
                        isLeave = nghiPhep,
                        isSunday
                    });
                }

                return Ok(new
                {
                    success = true,
                    month,
                    year,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
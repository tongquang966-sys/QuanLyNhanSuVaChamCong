using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers
{
    [Route("api/mobile/auth")]
    [ApiController]
    public class MobileAuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MobileAuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (dto == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng nhập tài khoản"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng nhập mật khẩu"
                });
            }

            // ADMIN
            if (dto.Username == "admin")
            {
                if (dto.Password != "123")
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Sai mật khẩu Admin"
                    });
                }

                return Ok(new
                {
                    success = true,
                    role = "Admin",
                    maNV = "ADMIN",
                    hoTen = "Quản trị viên",
                    phongBan = "Quản trị hệ thống",
                    caLam = "",
                    anhNhanVien = "",
                    soDienThoai = "",
                    email = "",
                    queQuan = "",
                    ngaySinh = "",
                    batBuocDoiMatKhau = false
                });
            }

            // NHÂN VIÊN
            var nv = await _context.NhanViens
                .FirstOrDefaultAsync(x => x.MaNV == dto.Username);

            if (nv == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Không tìm thấy nhân viên"
                });
            }

            if (nv.KhoaDenLuc.HasValue && nv.KhoaDenLuc.Value > DateTime.Now)
            {
                return Ok(new
                {
                    success = false,
                    message = $"Tài khoản đang bị khóa đến {nv.KhoaDenLuc.Value:HH:mm dd/MM/yyyy}"
                });
            }

            var matKhauHienTai = string.IsNullOrWhiteSpace(nv.MatKhau)
                ? "123"
                : nv.MatKhau;

            if (dto.Password != matKhauHienTai)
            {
                nv.SoLanDangNhapSai++;

                if (nv.SoLanDangNhapSai >= 5)
                {
                    nv.KhoaDenLuc = DateTime.Now.AddMinutes(5);
                    nv.SoLanDangNhapSai = 0;
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = false,
                    message = nv.KhoaDenLuc.HasValue && nv.KhoaDenLuc.Value > DateTime.Now
                        ? "Bạn đã nhập sai quá 5 lần. Tài khoản bị khóa 5 phút."
                        : $"Sai mật khẩu. Còn {5 - nv.SoLanDangNhapSai} lần thử."
                });
            }

            nv.MatKhau = matKhauHienTai;
            nv.SoLanDangNhapSai = 0;
            nv.KhoaDenLuc = null;

            if (nv.MatKhau == "123")
            {
                nv.BatBuocDoiMatKhau = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                role = "Employee",
                maNV = nv.MaNV,
                hoTen = nv.HoTen,
                phongBan = nv.PhongBan,
                caLam = nv.CaLam,

                // Thông tin hiển thị trên mobile
                anhNhanVien = nv.AnhNhanVien,
                soDienThoai = nv.SoDienThoai,
                email = nv.Email,
                queQuan = nv.QueQuan,
                ngaySinh = nv.NgaySinh.HasValue
                    ? nv.NgaySinh.Value.ToString("dd/MM/yyyy")
                    : "",

                // Bắt buộc đổi mật khẩu nếu đang dùng mật khẩu mặc định
                batBuocDoiMatKhau = nv.BatBuocDoiMatKhau
            });
        }
    }

    public class LoginDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
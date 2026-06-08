using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers
{
    [Route("api/mobile/password")]
    [ApiController]
    public class MobilePasswordController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MobilePasswordController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("change")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (dto == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.MaNV))
            {
                return Ok(new
                {
                    success = false,
                    message = "Thiếu mã nhân viên"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.OldPassword))
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng nhập mật khẩu cũ"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng nhập mật khẩu mới"
                });
            }

            var nv = await _context.NhanViens
                .FirstOrDefaultAsync(x => x.MaNV == dto.MaNV);

            if (nv == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Không tìm thấy nhân viên"
                });
            }

            var matKhauHienTai = string.IsNullOrWhiteSpace(nv.MatKhau)
                ? "123"
                : nv.MatKhau;

            if (matKhauHienTai != dto.OldPassword)
            {
                return Ok(new
                {
                    success = false,
                    message = "Mật khẩu cũ không đúng"
                });
            }

            if (dto.NewPassword.Length < 6)
            {
                return Ok(new
                {
                    success = false,
                    message = "Mật khẩu mới phải có ít nhất 6 ký tự"
                });
            }

            if (dto.NewPassword == "123")
            {
                return Ok(new
                {
                    success = false,
                    message = "Không được đặt lại mật khẩu mặc định 123"
                });
            }

            if (dto.NewPassword == matKhauHienTai)
            {
                return Ok(new
                {
                    success = false,
                    message = "Mật khẩu mới không được trùng mật khẩu cũ"
                });
            }

            nv.MatKhau = dto.NewPassword;
            nv.BatBuocDoiMatKhau = false;
            nv.SoLanDangNhapSai = 0;
            nv.KhoaDenLuc = null;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Đổi mật khẩu thành công"
            });
        }

        [HttpPost("admin-reset")]
        public async Task<IActionResult> AdminResetPassword([FromBody] ResetPasswordDto dto)
        {
            if (dto == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.MaNV))
            {
                return Ok(new
                {
                    success = false,
                    message = "Thiếu mã nhân viên"
                });
            }

            var nv = await _context.NhanViens
                .FirstOrDefaultAsync(x => x.MaNV == dto.MaNV);

            if (nv == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Không tìm thấy nhân viên"
                });
            }

            nv.MatKhau = "123";
            nv.BatBuocDoiMatKhau = true;
            nv.SoLanDangNhapSai = 0;
            nv.KhoaDenLuc = null;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Đã reset mật khẩu về mặc định 123. Nhân viên sẽ phải đổi mật khẩu khi đăng nhập lại."
            });
        }

        [HttpPost("forgot-request")]
        public async Task<IActionResult> ForgotRequest([FromBody] ForgotPasswordRequestDto dto)
        {
            if (dto == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.MaNV) || string.IsNullOrWhiteSpace(dto.Email))
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng nhập mã nhân viên và email"
                });
            }

            var nv = await _context.NhanViens
                .FirstOrDefaultAsync(x =>
                    x.MaNV == dto.MaNV &&
                    x.Email == dto.Email);

            if (nv == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Mã nhân viên hoặc email không đúng"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Yêu cầu đã được gửi tới Admin"
            });
        }
    }

    public class ChangePasswordDto
    {
        public string MaNV { get; set; } = "";
        public string OldPassword { get; set; } = "";
        public string NewPassword { get; set; } = "";
    }

    public class ResetPasswordDto
    {
        public string MaNV { get; set; } = "";
    }

    public class ForgotPasswordRequestDto
    {
        public string MaNV { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
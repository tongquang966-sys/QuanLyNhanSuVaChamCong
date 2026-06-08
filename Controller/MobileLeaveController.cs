using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Route("api/mobile/leave")]
    [ApiController]
    public class MobileLeaveController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MobileLeaveController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateLeaveDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return Ok(new { success = false, message = "Dữ liệu gửi lên không hợp lệ" });
                }

                if (string.IsNullOrWhiteSpace(dto.MaNV))
                {
                    return Ok(new { success = false, message = "Thiếu mã nhân viên" });
                }

                if (!DateTime.TryParse(dto.NgayBatDau, out DateTime ngayBatDau))
                {
                    return Ok(new { success = false, message = "Ngày bắt đầu không hợp lệ. Nhập dạng 2026-05-24" });
                }

                if (!DateTime.TryParse(dto.NgayKetThuc, out DateTime ngayKetThuc))
                {
                    return Ok(new { success = false, message = "Ngày kết thúc không hợp lệ. Nhập dạng 2026-05-27" });
                }

                if (!DateTime.TryParse(dto.NgayQuayLai, out DateTime ngayQuayLai))
                {
                    return Ok(new { success = false, message = "Ngày quay lại không hợp lệ. Nhập dạng 2026-05-28" });
                }

                if (ngayKetThuc.Date < ngayBatDau.Date)
                {
                    return Ok(new { success = false, message = "Ngày kết thúc không được nhỏ hơn ngày bắt đầu" });
                }

                var nv = await _context.NhanViens
                    .FirstOrDefaultAsync(x => x.MaNV.Trim().ToLower() == dto.MaNV.Trim().ToLower());

                if (nv == null)
                {
                    return Ok(new { success = false, message = "Không tìm thấy nhân viên" });
                }

                var soNgay = (ngayKetThuc.Date - ngayBatDau.Date).Days + 1;

                var phongBan = string.IsNullOrWhiteSpace(dto.PhongBan) ? "Chưa có phòng ban" : dto.PhongBan;
                var chucVu = string.IsNullOrWhiteSpace(dto.ChucVu) ? "Nhân viên" : dto.ChucVu;
                var lyDo = string.IsNullOrWhiteSpace(dto.LyDo) ? "Không ghi rõ" : dto.LyDo;
                var nguoiBanGiao = string.IsNullOrWhiteSpace(dto.NguoiBanGiao) ? "Chưa cập nhật" : dto.NguoiBanGiao;
                var sdtNguoiBanGiao = string.IsNullOrWhiteSpace(dto.SdtNguoiBanGiao) ? "Chưa cập nhật" : dto.SdtNguoiBanGiao;
                var congViecCanXuLy = string.IsNullOrWhiteSpace(dto.CongViecCanXuLy) ? "Không có" : dto.CongViecCanXuLy;
                var sdtCaNhan = string.IsNullOrWhiteSpace(dto.SdtCaNhan) ? "Chưa cập nhật" : dto.SdtCaNhan;

                var noiDung = $@"Tiêu đề: {nv.HoTen} - Đơn xin nghỉ phép từ ngày {ngayBatDau:dd/MM/yyyy} đến ngày {ngayKetThuc:dd/MM/yyyy}

Kính gửi: Ban Giám đốc, Trưởng bộ phận {phongBan} cùng Bộ phận Nhân sự,

Tôi tên là: {nv.HoTen}
Chức vụ: {chucVu}
Bộ phận: {phongBan}

Tôi viết email này để kính xin nghỉ phép {soNgay} ngày, từ ngày {ngayBatDau:dd/MM/yyyy} đến hết ngày {ngayKetThuc:dd/MM/yyyy}.
Lưu ý: Tổng số ngày nghỉ tính theo ngày làm việc: {soNgay} ngày.

Lý do nghỉ phép: {lyDo}

Tôi sẽ quay lại làm việc bình thường vào ngày {ngayQuayLai:dd/MM/yyyy}.

Trong thời gian tôi vắng mặt, công việc của tôi sẽ được bàn giao và hỗ trợ bởi:
Đồng nghiệp phụ trách: {nguoiBanGiao}
Số điện thoại liên hệ của người hỗ trợ: {sdtNguoiBanGiao}
Các công việc cần theo dõi/xử lý gấp: {congViecCanXuLy}

Trong trường hợp có công việc thực sự cấp bách cần sự phê duyệt của tôi, anh/chị có thể liên hệ với tôi qua số điện thoại: {sdtCaNhan}.

Tôi xin cam kết sẽ hoàn thành đầy đủ các công việc khi quay trở lại công ty. Kính mong cấp trên xem xét và chấp thuận cho tôi được nghỉ phép.

Tôi xin chân thành cảm ơn!

Trân trọng,
{nv.HoTen}
{chucVu}
{sdtCaNhan}";

                var don = new DonNghiPhep
                {
                    NhanVienId = nv.Id,
                    NgayBatDau = ngayBatDau.Date,
                    NgayKetThuc = ngayKetThuc.Date,
                    SoNgayNghi = soNgay,
                    LyDo = lyDo,
                    NguoiBanGiao = nguoiBanGiao,
                    SdtNguoiBanGiao = sdtNguoiBanGiao,
                    CongViecCanXuLy = congViecCanXuLy,
                    SdtCaNhan = sdtCaNhan,
                    NoiDungDon = noiDung,
                    TrangThai = "Đã gửi",
                    NgayTao = DateTime.Now
                };

                _context.DonNghiPheps.Add(don);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Gửi đơn nghỉ phép thành công",
                    donId = don.Id,
                    trangThai = don.TrangThai,
                    noiDungDon = don.NoiDungDon
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    message = "Lỗi server khi gửi đơn nghỉ phép",
                    detail = ex.Message
                });
            }
        }

        [HttpGet("list/{maNV}")]
        public async Task<IActionResult> List(string maNV)
        {
            var data = await _context.DonNghiPheps
                .Include(x => x.NhanVien)
                .Where(x => x.NhanVien != null && x.NhanVien.MaNV.Trim().ToLower() == maNV.Trim().ToLower())
                .OrderByDescending(x => x.NgayTao)
                .Select(x => new
                {
                    x.Id,
                    ngayBatDau = x.NgayBatDau.ToString("dd/MM/yyyy"),
                    ngayKetThuc = x.NgayKetThuc.ToString("dd/MM/yyyy"),
                    x.SoNgayNghi,
                    x.LyDo,
                    x.TrangThai,
                    ngayTao = x.NgayTao.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            return Ok(new { success = true, data });
        }
    }

    public class CreateLeaveDto
    {
        public string MaNV { get; set; } = string.Empty;
        public string PhongBan { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;

        public string NgayBatDau { get; set; } = string.Empty;
        public string NgayKetThuc { get; set; } = string.Empty;
        public string NgayQuayLai { get; set; } = string.Empty;

        public string LyDo { get; set; } = string.Empty;
        public string NguoiBanGiao { get; set; } = string.Empty;
        public string SdtNguoiBanGiao { get; set; } = string.Empty;
        public string CongViecCanXuLy { get; set; } = string.Empty;
        public string SdtCaNhan { get; set; } = string.Empty;
    }
}
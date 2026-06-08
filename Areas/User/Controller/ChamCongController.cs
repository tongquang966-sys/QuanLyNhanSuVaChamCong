using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Areas.User.Controllers
{
    [Area("User")]
    [AllowAnonymous]
    public class ChamCongController : Controller
    {
        private readonly FaceRecognitionService _faceService;
        private readonly AppDbContext _context;

        public ChamCongController(
            FaceRecognitionService faceService,
            AppDbContext context)
        {
            _faceService = faceService;
            _context = context;
        }

        // ================== VIEW ==================
        [HttpGet]
        public IActionResult QuetMat()
        {
            return View();
        }

        // ================== API ==================
        [HttpPost]
        [RequestSizeLimit(10_000_000)]
        public async Task<IActionResult> QuetMatBase64([FromBody] ImageBase64Dto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ImageBase64))
                return Json(new { success = false, message = "❌ Không nhận được ảnh" });

            // ===== BASE64 → BYTE =====
            var parts = dto.ImageBase64.Split(',');

            if (parts.Length != 2)
                return Json(new { success = false, message = "❌ Ảnh không hợp lệ" });

            byte[] imageBytes;

            try
            {
                imageBytes = Convert.FromBase64String(parts[1]);
            }
            catch
            {
                return Json(new { success = false, message = "❌ Lỗi decode ảnh" });
            }

            // ===== GỌI AI =====
            var ai = await _faceService.RecognizeAsync(imageBytes);

            if (ai == null)
                return Json(new { success = false, message = "❌ Không kết nối được AI" });

            if (!ai.success || string.IsNullOrEmpty(ai.employeeId))
                return Json(new { success = false, message = "❌ Không nhận diện được" });

            string empId = ai.employeeId;

            // ===== NHÂN VIÊN =====
            var nv = await _context.NhanViens
                .Include(x => x.CaLamViec)
                .FirstOrDefaultAsync(x => x.MaNV == empId);

            if (nv == null)
                return Json(new { success = false, message = "❌ Không tìm thấy nhân viên trong hệ thống" });

            // 🔴 CHẶN NHÂN VIÊN MỚI TẠO
            if ((DateTime.Now - nv.CreatedAt).TotalSeconds < 60)
            {
                return Json(new
                {
                    success = false,
                    message = "⚠️ Nhân viên vừa được thêm, chưa chấm công"
                });
            }

            if (nv.CaLamViec == null)
                return Json(new
                {
                    success = false,
                    message = "⚠️ Nhân viên chưa được gán ca làm",
                    hoTen = nv.HoTen,
                    maNV = nv.MaNV
                });

            var now = DateTime.Now;
            var today = DateTime.Today;
            var ca = nv.CaLamViec;

            // ===== LỊCH SỬ CHẤM CÔNG =====
            var record = await _context.LichSuChamCongs
                .FirstOrDefaultAsync(x =>
                    x.NhanVienId == nv.Id &&
                    x.Ngay == today
                );

            string thongBao;

            // ===== CHẤM GIỜ VÀO =====
            if (record == null)
            {
                var gioChoPhep = ca.GioBatDau.Add(
                    TimeSpan.FromMinutes(ca.ChoPhepTrePhut)
                );

                var soPhutTre = now.TimeOfDay > gioChoPhep
                    ? (int)(now.TimeOfDay - gioChoPhep).TotalMinutes
                    : 0;

                record = new LichSuChamCong
                {
                    NhanVienId = nv.Id,
                    Ngay = today,
                    GioVao = now.TimeOfDay,
                    ThoiGianChamCong = now,
                    TenCa = ca.TenCa,
                    DiTre = soPhutTre > 0,
                    SoPhutTre = soPhutTre,
                    TrangThai = "Đang làm"
                };

                _context.LichSuChamCongs.Add(record);

                thongBao = "🟢 Đã chấm GIỜ VÀO";
            }

            // ===== CHẤM GIỜ RA =====
            else if (record.GioRa == null)
            {
                // ✅ CHỈ CHO CHẤM GIỜ RA SAU KHI CHẤM GIỜ VÀO ÍT NHẤT 5 PHÚT
                var soPhutSauKhiVao = (now.TimeOfDay - record.GioVao)?.TotalMinutes ?? 0;

                if (soPhutSauKhiVao < 5)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"⚠️ {nv.HoTen} vừa chấm GIỜ VÀO. Vui lòng đợi thêm {Math.Ceiling(5 - soPhutSauKhiVao)} phút nữa để chấm GIỜ RA.",
                        hoTen = nv.HoTen,
                        maNV = nv.MaNV,
                        confidence = ai.confidence
                    });
                }

                record.GioRa = now.TimeOfDay;
                record.ThoiGianChamCong = now;

                var gioChoVe = ca.GioKetThuc.Subtract(
                    TimeSpan.FromMinutes(ca.ChoPhepSomPhut)
                );

                var soPhutVeSom = now.TimeOfDay < gioChoVe
                    ? (int)(gioChoVe - now.TimeOfDay).TotalMinutes
                    : 0;

                record.VeSom = soPhutVeSom > 0;
                record.SoPhutVeSom = soPhutVeSom;

                var tongGioLam =
                    (record.GioRa - record.GioVao)?.TotalHours ?? 0;

                record.TrangThai =
                    tongGioLam >= ca.SoGioCong ? "Đủ công" :
                    tongGioLam >= ca.SoGioCong / 2 ? "Nửa công" :
                    "Thiếu công";

                thongBao = "🔵 Đã chấm GIỜ RA";
            }

            else
            {
                thongBao = "⚠️ Hôm nay đã chấm công xong";
            }

            await _context.SaveChangesAsync();

            // ===== RESPONSE =====
            return Json(new
            {
                success = true,
                message = $"✅ {nv.HoTen} – {thongBao}",
                hoTen = nv.HoTen,
                maNV = nv.MaNV,
                confidence = ai.confidence
            });
        }
    }

    // ================== DTO ==================
    public class ImageBase64Dto
    {
        public string ImageBase64 { get; set; } = string.Empty;
    }
}
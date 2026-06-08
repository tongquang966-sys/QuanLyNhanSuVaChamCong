namespace WebApp.Models
{
    public class NhanVien
    {
        // ================== THÔNG TIN CƠ BẢN ==================
        public int Id { get; set; }
        public string MaNV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;

        // ================== THÔNG TIN HỒ SƠ CÁ NHÂN ==================
        public string QueQuan { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }

        // ================== ẢNH ĐẠI DIỆN ==================
        // Dùng để hiển thị trên web/mobile
        public string? AnhNhanVien { get; set; }

        // ================== CA LÀM VIỆC ==================
        public int? CaLamViecId { get; set; }
        public CaLamViec? CaLamViec { get; set; }

        // ================== TRẠNG THÁI CHẤM CÔNG ==================
        public bool DaChamCongHienTai { get; set; } = false;
        public int SoLanDungGio { get; set; } = 0;
        public int SoLanDiTre { get; set; } = 0;

        // ================== BẢO MẬT TÀI KHOẢN MOBILE ==================
        public string MatKhau { get; set; } = "123";
        public bool BatBuocDoiMatKhau { get; set; } = true;
        public int SoLanDangNhapSai { get; set; } = 0;
        public DateTime? KhoaDenLuc { get; set; }

        // ================== ALIAS CHO VIEW / MOBILE ==================
        public string PhongBan => ChucVu;
        public string CaLam => CaLamViec?.TenCa ?? "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
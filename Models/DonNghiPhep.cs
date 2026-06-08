namespace WebApp.Models
{
    public class DonNghiPhep
    {
        public int Id { get; set; }

        public int NhanVienId { get; set; }
        public NhanVien? NhanVien { get; set; }

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public int SoNgayNghi { get; set; }

        public string LyDo { get; set; } = string.Empty;
        public string NguoiBanGiao { get; set; } = string.Empty;
        public string SdtNguoiBanGiao { get; set; } = string.Empty;
        public string CongViecCanXuLy { get; set; } = string.Empty;
        public string SdtCaNhan { get; set; } = string.Empty;

        public string NoiDungDon { get; set; } = string.Empty;

        // Đã gửi / HR phê duyệt / Đã duyệt / Từ chối
        public string TrangThai { get; set; } = "Đã gửi";

        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
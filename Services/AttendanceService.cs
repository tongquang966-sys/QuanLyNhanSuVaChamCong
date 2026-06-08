using WebApp.Models;
using WebApp.ViewModels;

namespace WebApp.Services
{
    public class AttendanceService
    {
        public NhanVienDetailsVM BuildDetails(
            NhanVien nv,
            List<LichSuChamCong> lichSu)
        {
            var vm = new NhanVienDetailsVM
            {
                NhanVien = nv,
                LichSuChamCong = lichSu
            };

            // ❌ CHƯA GÁN CA → KHÔNG TÍNH
            if (nv.CaLamViec == null)
                return vm;

            var ca = nv.CaLamViec;

            TimeSpan gioBatDau = ca.GioBatDau;
            TimeSpan gioKetThuc = ca.GioKetThuc;
            double gioCongChuan = ca.SoGioCong;

            foreach (var cc in lichSu)
            {
                if (!cc.GioVao.HasValue || !cc.GioRa.HasValue)
                    continue;

                var gioLam = (cc.GioRa.Value - cc.GioVao.Value).TotalHours;

                vm.TongGioLam += gioLam;
                vm.TongNgayLam++;

                // Đi trễ
                if (cc.GioVao.Value >
                    gioBatDau.Add(TimeSpan.FromMinutes(ca.ChoPhepTrePhut)))
                {
                    vm.SoNgayDiMuon++;
                }

                // Về sớm
                if (cc.GioRa.Value <
                    gioKetThuc.Subtract(TimeSpan.FromMinutes(ca.ChoPhepSomPhut)))
                {
                    vm.SoNgayVeSom++;
                }

                // Không đủ công
                if (gioLam < gioCongChuan)
                {
                    vm.SoNgayKhongDuCong++;
                }
            }

            // Giả định 22 ngày công / tháng
            vm.SoNgayNghi = Math.Max(0, 22 - vm.TongNgayLam);

            return vm;
        }
    }
}

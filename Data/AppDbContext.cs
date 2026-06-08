using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<LichSuChamCong> LichSuChamCongs { get; set; }
        public DbSet<CaLamViec> CaLamViecs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<SystemConfig> SystemConfigs { get; set; }
        public DbSet<DonNghiPhep> DonNghiPheps { get; set; }
    }
    
}

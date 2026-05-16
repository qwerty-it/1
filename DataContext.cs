using System.Data.Entity;

namespace CoffeeManager
{
    public class DataContext : DbContext
    {
        public DataContext() : base("name=CoffeeDB")
        {

        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }

        public DbSet<NhanVien> NhanViens { get; set; }

        public DbSet<Ban> Bans { get; set; }

        public DbSet<DanhMuc> DanhMucs { get; set; }

        public DbSet<Mon> Mons { get; set; }

        public DbSet<KhuyenMai> KhuyenMais { get; set; }

        public DbSet<HoaDon> HoaDons { get; set; }

        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }

        public DbSet<NguyenLieu> NguyenLieus { get; set; }

        public DbSet<PhieuNhap> PhieuNhaps { get; set; }

        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
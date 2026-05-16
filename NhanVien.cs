using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNV { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public string ChucVu { get; set; }
        public string TenDangNhap { get; set; }
        [ForeignKey("TenDangNhap")]
        public virtual TaiKhoan TaiKhoan { get; set; }
    }
}
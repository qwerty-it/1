using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public int MaQuyen { get; set; }
        public bool? TrangThai { get; set; }
        [ForeignKey("MaQuyen")]
        public virtual Quyen Quyen { get; set; }
    }
}
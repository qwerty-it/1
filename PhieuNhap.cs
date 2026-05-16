using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("PhieuNhap")]
    public class PhieuNhap
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public int MaNV { get; set; }
        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }
    }
}
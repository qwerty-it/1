using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("ChiTietPhieuNhap")]
    public class ChiTietPhieuNhap
    {
        [Key, Column(Order = 0)]
        public int MaPN { get; set; }
        [Key, Column(Order = 1)]
        public int MaNL { get; set; }
        public double SoLuong { get; set; }
        public double DonGia { get; set; }
        [ForeignKey("MaPN")]
        public virtual PhieuNhap PhieuNhap { get; set; }
        [ForeignKey("MaNL")]
        public virtual NguyenLieu NguyenLieu { get; set; }
    }
}
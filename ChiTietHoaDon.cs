using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("ChiTietHoaDon")]
    public class ChiTietHoaDon
    {
        [Key, Column(Order = 0)]
        public int MaHD { get; set; }
        [Key, Column(Order = 1)]
        public int MaMon { get; set; }
        public int SoLuong { get; set; }
        public double DonGia { get; set; }
        public double ThanhTien { get; set; }
        [ForeignKey("MaHD")]
        public virtual HoaDon HoaDon { get; set; }
        [ForeignKey("MaMon")]
        public virtual Mon Mon { get; set; }
    }
}
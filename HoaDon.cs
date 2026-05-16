using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public int MaNV { get; set; }
        public int? MaKM { get; set; }
        public DateTime NgayLap { get; set; }
        public double TongTien { get; set; }
        public double GiamGia { get; set; }
        public double ThanhTien { get; set; }
        public string TrangThai { get; set; }
        [ForeignKey("MaBan")]
        public virtual Ban Ban { get; set; }
        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }
        [ForeignKey("MaKM")]
        public virtual KhuyenMai KhuyenMai { get; set; }
    }
}
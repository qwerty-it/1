using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("KhuyenMai")]
    public class KhuyenMai
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaKM { get; set; }
        public string TenKhuyenMai { get; set; }
        public double PhanTramGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool? TrangThai { get; set; }
    }
}
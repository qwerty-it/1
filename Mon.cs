using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("Mon")]
    public class Mon
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaMon { get; set; }
        public string TenMon { get; set; }
        public double DonGia { get; set; }
        public int MaDM { get; set; }
        public bool? TrangThai { get; set; }
        [ForeignKey("MaDM")]
        public virtual DanhMuc DanhMuc { get; set; }
    }
}
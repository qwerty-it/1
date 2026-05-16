using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("NguyenLieu")]
    public class NguyenLieu
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNL { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public double SoLuongTon { get; set; }
    }
}
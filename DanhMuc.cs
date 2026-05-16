using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManager
{
    [Table("DanhMuc")]
    public class DanhMuc
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDM { get; set; }
        public string TenDanhMuc { get; set; }
    }
}
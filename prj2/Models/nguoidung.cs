using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace prj2.Models
{
    [Table("NguoiDung")]
    public class NguoiDung
    {
        [Key]
        public int MaND { get; set; }

        [Required, StringLength(50)]
        public string TenDangNhap { get; set; }

        [Required, StringLength(255)]
        public string MatKhau { get; set; }

        [StringLength(20)]
        public string VaiTro { get; set; }
    }
}

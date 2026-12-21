using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach_ASM5.Models
{
    [Table("Sach")]
    public class Sach
    {
        [Key]
        [Column(TypeName = "char(6)")]
        [MaxLength(6)]
        public string MaSach { get; set; } = "";

        [Required]
        [MaxLength(150)]
        public string TenSach { get; set; } = "";

        public int NamXB { get; set; }

        public int MaLoai { get; set; }

        [ForeignKey("MaLoai")]
        public LoaiSach LoaiSach { get; set; } = null!;
    }
}

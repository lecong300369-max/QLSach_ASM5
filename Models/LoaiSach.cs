using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach_ASM5.Models
{
    [Table("LoaiSach")]
    public class LoaiSach
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaLoai { get; set; }

        [Required]
        [MaxLength(50)]
        public string TenLoai { get; set; } = "";

        public ICollection<Sach> Sachs { get; set; } = new List<Sach>();

        public override string ToString()
        {
            return TenLoai;
        }
    }
}

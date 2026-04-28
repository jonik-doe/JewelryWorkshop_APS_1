using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Images")]
    public class Image
    {
        [Key]
        [Column("Id_Images")]
        public int Id { get; set; }

        [Column("Id_Товар")]
        [Required]
        public int ProductId { get; set; }

        [Column("Изображение")]
        [Required]
        [MaxLength(500)]
        public string Path { get; set; } = string.Empty;

        [Column("ОсновноеИзображение")]
        public bool IsMain { get; set; } = false;

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
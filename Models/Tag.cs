using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Теги")]
    public class Tag
    {
        [Key]
        [Column("Id_Теги")]
        public int Id { get; set; }

        [Column("Название")]
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
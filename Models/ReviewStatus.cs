using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СтатусыОтзывов")]
    public class ReviewStatus
    {
        [Key]
        [Column("Id_Статуса")]
        public int Id { get; set; }

        [Column("Название")]
        [Required]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;
    }
}
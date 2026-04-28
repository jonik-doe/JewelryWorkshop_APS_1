using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СтатусыПоставок")]
    public class SupplyStatus
    {
        [Key]
        [Column("Id_Статуса")]
        public int Id { get; set; }

        [Column("Название")]
        [Required]
        [MaxLength(30)]
        public string Name { get; set; } = string.Empty;
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("ЕдиницыИзмерения")]
    public class UnitOfMeasure
    {
        [Key]
        [Column("Id_ЕдиницыИзмерений")]
        public int Id { get; set; }

        [Column("Тип")]
        [Required]
        [MaxLength(20)]
        public string Type { get; set; } = string.Empty;
    }
}
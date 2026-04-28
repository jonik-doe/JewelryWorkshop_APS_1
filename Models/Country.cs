using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Страны")]
    public class Country
    {
        [Key]
        [Column("Id_Страны")]  // <-- В таблице Страны так и остаётся Id_Страны
        public int Id { get; set; }

        [Column("Название")]
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
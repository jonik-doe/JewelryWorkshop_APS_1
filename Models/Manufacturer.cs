using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Производители")]
    public class Manufacturer
    {
        [Key]
        [Column("Id_Производителей")]
        public int Id { get; set; }

        [Column("Название")]
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Column("Id_Страна")]  // <-- ИСПРАВЛЕНО: убрана буква "ы"
        public int? CountryId { get; set; }

        [ForeignKey("CountryId")]
        public virtual Country? Country { get; set; }
    }
}
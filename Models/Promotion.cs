using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Акции")]
    public class Promotion
    {
        [Key]
        [Column("Id_Акций")]
        public int Id { get; set; }

        [Column("Заголовок")]
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Column("Описание")]
        public string? Description { get; set; }

        [Column("РазмерСкидки")]
        public decimal? DiscountPercent { get; set; }

        [Column("ДатаНачала")]
        [Required]
        public DateTime StartDate { get; set; }

        [Column("ДатаОкончания")]
        [Required]
        public DateTime EndDate { get; set; }

        [Column("Активна")]
        public bool IsActive { get; set; } = true;
    }
}
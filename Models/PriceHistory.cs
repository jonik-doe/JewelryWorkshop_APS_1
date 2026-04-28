using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("ДинамикаЦен")]
    public class PriceHistory
    {
        [Key]
        [Column("Id_ДинамикиЦен")]
        public int Id { get; set; }

        [Column("Id_Товар")]
        [Required]
        public int ProductId { get; set; }

        [Column("СтараяЦена")]
        [Required]
        public decimal OldPrice { get; set; }

        [Column("НовыйЦена")]
        [Required]
        public decimal NewPrice { get; set; }

        [Column("ДатаИзменения")]
        public DateTime ChangeDate { get; set; } = DateTime.Now;

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Поставки")]
    public class Supply
    {
        [Key]
        [Column("Id_Поставки")]
        public int Id { get; set; }

        [Column("Id_Товар")]
        [Required]
        public int ProductId { get; set; }

        [Column("Количество")]
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
        public int Quantity { get; set; }

        [Column("ЦенаЗакупки")]
        [Required]
        public decimal PurchasePrice { get; set; }

        [Column("ДатаПоставки")]
        public DateTime SupplyDate { get; set; } = DateTime.Now;

        [Column("Id_Статус")]
        [Required]
        public int StatusId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [ForeignKey("StatusId")]
        public virtual SupplyStatus? Status { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СоставЗаказа")]
    public class Check
    {
        [Key]
        [Column("Id_СоставаЗаказа")]        // <-- исправлено
        public int Id { get; set; }

        [Column("Id_Заказа")]
        public int OrderId { get; set; }

        [Column("Id_Товара")]
        public int ProductId { get; set; }

        [Column("Количество")]
        public int Quantity { get; set; }

        [Column("ЦенаНаМоментЗаказа")]      // <-- исправлено
        public decimal PriceAtMoment { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
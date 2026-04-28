using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Заказы")]
    public class Order
    {
        [Key]
        [Column("Id_Заказов")]
        public int Id { get; set; }

        [Column("НомерЗаказа")]
        public string OrderNumber { get; set; } = string.Empty;

        [Column("Id_Статус")]
        public int StatusId { get; set; }

        [Column("Id_СпособДоставки")]
        public int DeliveryMethodId { get; set; }

        [Column("Id_СпособОплаты")]
        public int PaymentMethodId { get; set; }

        [Column("Id_Пользователя")]
        public int UserId { get; set; }

        [Column("ДатаСоздания")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Column("ДатаЗавершения")]
        public DateTime? CompletionDate { get; set; }

        [Column("ОбщаяСтоимость")]
        public decimal TotalAmount { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("StatusId")]
        public virtual OrderStatus? Status { get; set; }

        [ForeignKey("DeliveryMethodId")]
        public virtual DeliveryMethod? DeliveryMethod { get; set; }

        [ForeignKey("PaymentMethodId")]
        public virtual PaymentMethod? PaymentMethod { get; set; }

        public virtual ICollection<Check>? Checks { get; set; }
    }
}
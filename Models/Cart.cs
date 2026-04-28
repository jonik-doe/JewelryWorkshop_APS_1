using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Корзина")]
    public class Cart
    {
        [Key]
        [Column("Id_Корзины")]
        public int Id { get; set; }

        [Column("Id_Пользователей")]
        [Required]
        public int UserId { get; set; }

        [Column("Id_Товара")]
        [Required]
        public int ProductId { get; set; }

        [Column("Количество")]
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
        public int Quantity { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
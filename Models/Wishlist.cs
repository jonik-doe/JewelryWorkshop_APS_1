using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Избранное")]
    public class Wishlist
    {
        [Key]
        [Column("Id_Избранного")]
        public int Id { get; set; }

        [Column("Id_Пользователей")]
        public int UserId { get; set; }

        [Column("Id_Товар")]
        public int ProductId { get; set; }

        [Column("ДатаДобавления")]
        public DateTime AddedDate { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
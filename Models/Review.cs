using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Отзывы")]
    public class Review
    {
        [Key]
        [Column("Id_Отзывы")]
        public int Id { get; set; }

        [Column("Id_Товар")]
        public int ProductId { get; set; }

        [Column("Id_Пользователь")]
        public int UserId { get; set; }

        [Column("Оценка")]
        public int Rating { get; set; }

        [Column("Комментарий")]
        public string? Comment { get; set; }

        [Column("Id_Статус")]
        public int StatusId { get; set; }

        [Column("ДатаСоздания")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("StatusId")]
        public virtual ReviewStatus? Status { get; set; }
    }
}
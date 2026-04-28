using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Поддержка")]
    public class Support
    {
        [Key]
        [Column("Id_Поддержки")]
        public int Id { get; set; }

        [Column("Id_Пользователь")]
        public int? UserId { get; set; }

        [Column("Имя")]
        public string? Name { get; set; }

        [Column("Email")]
        public string? Email { get; set; }

        [Column("Тема")]
        public string Subject { get; set; } = string.Empty;

        [Column("Сообщение")]
        public string Message { get; set; } = string.Empty;

        [Column("Id_Статус")]
        public int StatusId { get; set; }

        [Column("ДатаСоздания")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("StatusId")]
        public virtual SupportStatus? Status { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}
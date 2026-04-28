using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Пользователи")]
    public class User
    {
        [Key]
        [Column("Id_Пользователей")]
        public int Id { get; set; }

        [Column("ФИО")]
        public string FullName { get; set; } = string.Empty;

        [Column("Телефон")]
        public string Phone { get; set; } = string.Empty;

        [Column("Email")]
        public string Email { get; set; } = string.Empty;

        [Column("ДатаРегистрации")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Column("Id_Статус")]
        public int StatusId { get; set; }

        [Column("Пароль")]
        public string Password { get; set; } = string.Empty;

        [Column("Id_Роли")]
        public int RoleId { get; set; }

        [Column("Скидка")]
        public decimal Discount { get; set; } = 0;

        [ForeignKey("RoleId")]
        public virtual Role? Role { get; set; }

        [ForeignKey("StatusId")]
        public virtual UserStatus? Status { get; set; }
    }
}
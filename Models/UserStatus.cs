using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СтатусыПользователей")]
    public class UserStatus
    {
        [Key]
        [Column("Id_Статуса")]
        public int Id { get; set; }

        [Column("Название")]
        public string Name { get; set; } = string.Empty;
    }
}
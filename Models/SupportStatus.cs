using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СтатусыСообщений")]
    public class SupportStatus
    {
        [Key]
        [Column("Id_СтатусыСообщений")]
        public int Id { get; set; }

        [Column("Статус")]
        public string Name { get; set; } = string.Empty;
    }
}
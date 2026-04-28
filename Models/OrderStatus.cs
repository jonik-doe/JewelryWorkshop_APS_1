using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СтатусыЗаказов")]
    public class OrderStatus
    {
        [Key]
        [Column("Id_СтатусыЗаказов")]
        public int Id { get; set; }

        [Column("Статус")]
        public string Name { get; set; } = string.Empty;
    }
}
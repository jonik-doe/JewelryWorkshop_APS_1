using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СпособДоставки")]
    public class DeliveryMethod
    {
        [Key]
        [Column("Id_СпособДоставки")]
        public int Id { get; set; }

        [Column("Вид")]
        public string Name { get; set; } = string.Empty;
    }
}
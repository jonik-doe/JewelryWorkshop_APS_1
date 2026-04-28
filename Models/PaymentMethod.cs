using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("СпособОплаты")]
    public class PaymentMethod
    {
        [Key]
        [Column("Id_СпособОплаты")]
        public int Id { get; set; }

        [Column("Вид")]
        public string Name { get; set; } = string.Empty;
    }
}
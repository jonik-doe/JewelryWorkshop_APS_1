using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("ТоварыКатегории")]
    public class ProductCategory
    {
        [Key]
        [Column("Id_ТоварыКатегории")]
        public int Id { get; set; }

        [Column("Id_Товары")]
        public int ProductId { get; set; }

        [Column("Id_Категории")]
        public int CategoryId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
    }
}
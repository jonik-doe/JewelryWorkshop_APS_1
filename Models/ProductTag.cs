using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("ТоварыТеги")]
    public class ProductTag
    {
        [Key]
        [Column("Id_ТоварыТеги")]
        public int Id { get; set; }

        [Column("Id_Теги")]
        [Required]
        public int TagId { get; set; }

        [Column("Id_Товары")]
        [Required]
        public int ProductId { get; set; }

        [ForeignKey("TagId")]
        public virtual Tag? Tag { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
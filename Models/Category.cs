using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Категории")]
    public class Category
    {
        [Key]
        [Column("Id_Категорий")]
        public int Id { get; set; }

        [Column("Название")]              // <-- исправлено (было Тип)
        public string Type { get; set; } = string.Empty;

        [Column("Id_Родитель")]
        public int? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public virtual Category? Parent { get; set; }
    }
}
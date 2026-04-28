using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Роли")]
    public class Role
    {
        [Key]
        [Column("Id_Роли")]
        public int Id { get; set; }

        [Column("Название")]
        public string Name { get; set; } = string.Empty;
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JewelryWorkshop_APS.Models
{
    [Table("Товары")]
    public class Product
    {
        [Key]
        [Column("Id_Товаров")]
        public int Id { get; set; }

        [Column("Название")]
        [Required(ErrorMessage = "Название товара обязательно")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Column("Артикул")]
        [Required(ErrorMessage = "Артикул обязателен")]
        [MaxLength(50)]
        public string Article { get; set; } = string.Empty;

        [Column("Id_ЕдиницаИзмерений")]
        [Required]
        public int UnitOfMeasureId { get; set; }

        [Column("СтараяЦена")]
        public decimal? OldPrice { get; set; }

        [Column("РазмерСкидки")]
        public decimal? DiscountPercent { get; set; }

        [Column("Стоимость")]
        [Required]
        public decimal Price { get; set; }

        [Column("Остаток")]
        [Required]
        public int StockQuantity { get; set; }

        [Column("Наличие")]
        [Required]
        [MaxLength(20)]
        public string Availability { get; set; } = "в наличии";

        [Column("Описание")]
        public string? Description { get; set; }

        [Column("Видимость")]
        public bool IsVisible { get; set; } = true;

        [Column("ДатаСоздания")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Column("Id_Производителей")]
        public int? ManufacturerId { get; set; }

        [Column("Комментарии")]
        public string? Comments { get; set; }

        // Navigation properties
        [ForeignKey("UnitOfMeasureId")]
        public virtual UnitOfMeasure? UnitOfMeasure { get; set; }

        [ForeignKey("ManufacturerId")]
        public virtual Manufacturer? Manufacturer { get; set; }

        // Добавленные коллекции для связей
        public virtual ICollection<Image>? Images { get; set; }
        public virtual ICollection<ProductTag>? ProductTags { get; set; }
        public virtual ICollection<ProductCategory>? ProductCategories { get; set; }
        public virtual ICollection<Review>? Reviews { get; set; }
        

    }
}
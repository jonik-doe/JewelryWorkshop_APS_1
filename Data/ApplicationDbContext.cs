using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Models;

namespace JewelryWorkshop_APS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserStatus> UserStatuses { get; set; }
        public DbSet<UserStatus> СтатусПользователя { get; set; }  // <-- ДОБАВИТЬ ЭТУ СТРОКУ
        public DbSet<UnitOfMeasure> UnitsOfMeasure { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Check> Checks { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ReviewStatus> ReviewStatuses { get; set; }
        public DbSet<Support> Supports { get; set; }
        public DbSet<SupportStatus> SupportStatuses { get; set; }
        public DbSet<Supply> Supplies { get; set; }
        public DbSet<SupplyStatus> SupplyStatuses { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<PriceHistory> PriceHistories { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<UserStatus> СтатусыПользователей { get; set; }
        public DbSet<OrderStatus> СтатусыЗаказов { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductTag>()
                .HasIndex(pt => new { pt.ProductId, pt.TagId })
                .IsUnique();

            modelBuilder.Entity<ProductCategory>()
                .HasIndex(pc => new { pc.ProductId, pc.CategoryId })
                .IsUnique();

            modelBuilder.Entity<Wishlist>()
                .HasIndex(w => new { w.UserId, w.ProductId })
                .IsUnique();

            modelBuilder.Entity<Cart>()
                .HasIndex(c => new { c.UserId, c.ProductId })
                .IsUnique();

            modelBuilder.Entity<Check>()
                .HasOne(c => c.Order)
                .WithMany(o => o.Checks)
                .HasForeignKey(c => c.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Check>()
                .HasOne(c => c.Product)
                .WithMany()
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
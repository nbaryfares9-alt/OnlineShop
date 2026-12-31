using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;

namespace OnlineShop.Data
{
    // The connection between the C# classes and the tables of the database (Entity Framework Core)
    public class ShopDbContext : DbContext
    {
        public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // The products a visitor of the shop may see: not hidden and not removed
        public IQueryable<Product> VisibleProducts
        {
            get { return Products.Where(p => !p.IsHidden && !p.IsRemoved); }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Two users cannot register with the same email
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            // A role name appears once, and a role that users have cannot be deleted
            modelBuilder.Entity<Role>().HasIndex(r => r.Name).IsUnique();
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .OnDelete(DeleteBehavior.Restrict);

            // One checkout page can create one order only
            modelBuilder.Entity<Order>().HasIndex(o => o.CheckoutId).IsUnique();

            // The stock can never be negative, whatever the code does
            modelBuilder.Entity<Product>().ToTable(t => t.HasCheckConstraint("CK_Product_Stock", "StockQuantity >= 0"));

            // A category that still has products cannot be deleted
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .OnDelete(DeleteBehavior.Restrict);

            // A product that appears in an order is never deleted from the database
            modelBuilder.Entity<OrderItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // SQLite has no decimal type. Prices are saved as numbers, so they can be sorted and compared.
            configurationBuilder.Properties<decimal>().HaveConversion<double>();
        }
    }
}

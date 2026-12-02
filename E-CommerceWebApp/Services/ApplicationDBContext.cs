using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceWebApp.Services
{
    public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
    {
        public const string Schema = "ecommerce";

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Prefecture> Prefectures { get; set; }
        public DbSet<Diet> Diets { get; set; }
        public DbSet<Allergen> Allergens { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(Schema);

            modelBuilder.Entity<Order>()
                .Property(e => e.OrderStatus)
                .HasConversion<int>();

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.ProductImage)
                .WithMany()
                .HasForeignKey(p => p.ProductImageID);

            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.ProductID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CartItem>()
                .Property(c => c.SinglePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(o => o.SinglePrice)
                .HasPrecision(18, 2);

            // lookup tables
            modelBuilder.Entity<Prefecture>(e =>
            {
                e.HasIndex(p => p.Name).IsUnique();
                e.HasData(ReferenceDataSeed.Prefectures);
            });
            modelBuilder.Entity<Diet>(e =>
            {
                e.HasIndex(d => d.Name).IsUnique();
                e.HasData(ReferenceDataSeed.Diets);
            });
            modelBuilder.Entity<Allergen>(e =>
            {
                e.HasIndex(a => a.Name).IsUnique();
                e.HasData(ReferenceDataSeed.Allergens);
            });

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Prefecture)
                .WithMany(p => p.Products)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Diets)
                .WithMany(d => d.Products)
                .UsingEntity(j => j.ToTable("ProductDiets"));
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Allergens)
                .WithMany(a => a.Products)
                .UsingEntity(j => j.ToTable("ProductAllergens"));

            modelBuilder.Entity<Category>()
                .Property(c => c.Color)
                .HasDefaultValue("ume");
        }
    }
}

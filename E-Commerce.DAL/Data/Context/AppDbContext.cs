using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace E_Commerce.DAL
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public AppDbContext() : base()
        {
        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public override int SaveChanges()
        {
            AuditLog();
            return base.SaveChanges();
        }
        private void AuditLog()
        {
            var dateTime = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<IAuditEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = dateTime;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = dateTime;
                }
            }
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(o => o.Price)
                .HasColumnType("decimal(18,2)");

            var createdAt = new DateTime(2026, 6, 1);

            // Data Seeding
            var categories = new List<Category>()
            {
                new Category { Id = 1, Name = "Electronics", CreatedAt =createdAt },
                new Category { Id = 2, Name = "Clothes", CreatedAt =createdAt },
                new Category { Id = 3, Name = "Books", CreatedAt =createdAt }
            };

            var products = new List<Product>()
            {
                new Product { Id = 1, Title = "Laptop", Description="Dell", Price = 15000, Count = 5, CategoryId = 1, CreatedAt =createdAt },
                new Product { Id = 2, Title = "Phone", Description = "iPhone 15", Price = 40000, Count = 10 , CategoryId = 1, CreatedAt =createdAt },
                new Product { Id = 3, Title = "Headphones", Description = "Sony WH-1000XM5", Price = 8000, Count = 7, CategoryId = 1, CreatedAt =createdAt },
                new Product { Id = 4, Title = "T-Shirt", Description="Cotton", Price = 200, Count = 20, CategoryId = 2, CreatedAt =createdAt },
                new Product { Id = 5, Title = "Jacket", Description="Jeans", Price = 500, Count = 10, CategoryId = 2, CreatedAt =createdAt },
                new Product { Id = 6, Title = "C# Book", Description="Programming", Price = 300, Count = 10, CategoryId = 3, CreatedAt =createdAt },
                new Product { Id = 7, Title = "PHP Book", Description="Programming", Price = 300, Count = 5, CategoryId = 3, CreatedAt =createdAt }

            };

            modelBuilder.Entity<Category>().HasData(categories);
            modelBuilder.Entity<Product>().HasData(products);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();


    }
}
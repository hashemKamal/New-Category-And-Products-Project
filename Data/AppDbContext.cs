using Microsoft.EntityFrameworkCore;
using Products.Data.Models;

namespace Products.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Description = "All electronic devices" },
                new Category { Id = 2, Name = "Clothes", Description = "Apparel and garments" }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "iPhone 15",
                    Description = "Latest phone",
                    Price = 20000,
                    StockQuantity = 5,
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "T-Shirt",
                    Description = "Cotton shirt",
                    Price = 500,
                    StockQuantity = 10,
                    CategoryId = 2
                }
            );
        }
    }
}

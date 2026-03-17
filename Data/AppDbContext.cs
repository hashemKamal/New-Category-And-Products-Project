//using Microsoft.EntityFrameworkCore;
//using Products.Data.Models;

//namespace Products.Data
//{
//    public class AppDbContext : DbContext
//    {
//        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
//        {
//        }

//        public DbSet<Product> Products { get; set; } = null!;
//        public DbSet<Category> Categories { get; set; } = null!;

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            modelBuilder.Entity<Category>().ToTable("Category");
//            modelBuilder.Entity<Product>().ToTable("Products");

//            modelBuilder.Entity<Product>()
//                .HasOne(p => p.Category)
//                .WithMany(c => c.Products)
//                .HasForeignKey(p => p.CategoryId)
//                .OnDelete(DeleteBehavior.Restrict);
//        }
//    }
//}
using Microsoft.EntityFrameworkCore;
using Products.Data.Models;

namespace Products.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // FK relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

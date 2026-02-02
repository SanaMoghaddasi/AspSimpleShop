using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace AspSimpleStore.shopUI.Models
{
    public class StoreDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }

        public DbSet<Category> Categories { get; set; }
        public StoreDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "mobile",
                },
                new Category
                {
                    Id = 2,
                    Name = "Laptop",
                }
                );
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    CategoryId = 1,
                    Name = "Realme Neo8",
                    Description = "perfect phone",
                    Price = 30_000_000
                },
                new Product
                {
                    Id = 2,
                    CategoryId = 1,
                    Name = "Honor Magic8 Pro Air",
                    Description = "not bad phone",
                    Price = 60_000_000
                },
                new Product
                {
                    Id = 3,
                    CategoryId = 1,
                    Name = "ZTE nubia RedMagic 11 Air",
                    Description = "no rival",
                    Price = 0
                },
                new Product
                {
                    Id = 4,
                    CategoryId = 2,
                    Name = "HP Chromebook 14a",
                    Description = "foldable",
                    Price = 399_000_000
                },
                new Product
                {
                    Id = 5,
                    CategoryId = 2,
                    Name = "HP Elite c640 14\" FHD",
                    Description = "custom cursor",
                    Price = 88_000_000
                },
                new Product
                {
                    Id = 6,
                    CategoryId = 2,
                    Name = "Lenovo Chrome 14M9610",
                    Description = "combination of windows and android",
                    Price = 70_000_000
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}

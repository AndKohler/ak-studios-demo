using Microsoft.EntityFrameworkCore;
using AKStudios.ProductsService.Models;

namespace AKStudios.ProductsService.Data
{
    public class ProductsDbContext : DbContext
    {
        public ProductsDbContext(DbContextOptions<ProductsDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
    }
}
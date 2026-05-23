using Microsoft.EntityFrameworkCore;
using AKStudios.CartService.Models;

namespace AKStudios.CartService.Data
{
    public class CartDbContext : DbContext
    {
        public CartDbContext(DbContextOptions<CartDbContext> options) : base(options)
        {
        }

        public DbSet<CartOrder> Orders { get; set; }
        public DbSet<CartOrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CartOrder>()
                .HasMany(o => o.OrderItems)
                .WithOne()
                .HasForeignKey(i => i.CartOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
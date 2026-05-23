using Microsoft.EntityFrameworkCore;
using AKStudios.GalleryService.Models;

namespace AKStudios.GalleryService.Data
{
    public class GalleryDbContext : DbContext
    {
        public GalleryDbContext(DbContextOptions<GalleryDbContext> options) : base(options) { }

        public DbSet<GalleryItem> GalleryItems { get; set; }
    }
}
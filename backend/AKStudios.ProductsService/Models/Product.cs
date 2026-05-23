using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AKStudios.ProductsService.Models
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CardImage { get; set; } = string.Empty;
        public int Stock { get; set; }
        public bool IsAvailable { get; set; }
        public List<ProductImage> GalleryImages { get; set; } = new();
    }

    public class ProductImage
    {
        [Key]
        public Guid Id { get; set; }
        public string Fit { get; set; } = string.Empty;
        public string Full { get; set; } = string.Empty;
        public Guid ProductId { get; set; }
    }
}
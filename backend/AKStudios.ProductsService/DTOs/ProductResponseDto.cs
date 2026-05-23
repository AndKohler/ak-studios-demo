namespace AKStudios.ProductsService.DTOs
{
    public class ProductResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CardImage { get; set; } = string.Empty;
        public int Stock { get; set; }
        public bool IsAvailable { get; set; }
        public List<ProductImageDto> GalleryImages { get; set; } = new();
    }

    public class ProductImageDto
    {
        public string Fit { get; set; } = string.Empty;
        public string Full { get; set; } = string.Empty;
    }
}
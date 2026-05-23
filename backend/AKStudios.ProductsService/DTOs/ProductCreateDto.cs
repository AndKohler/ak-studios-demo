namespace AKStudios.ProductsService.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CardImage { get; set; } = string.Empty;
        public int Stock { get; set; }
        public bool IsAvailable { get; set; }
        public List<ProductImageDto> GalleryImages { get; set; } = new();
    }
}
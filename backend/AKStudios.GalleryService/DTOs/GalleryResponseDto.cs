namespace AKStudios.GalleryService.DTOs
{
    public class GalleryResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
    }
}
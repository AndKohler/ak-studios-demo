using System.ComponentModel.DataAnnotations;

namespace AKStudios.GalleryService.Models
{
    public class GalleryItem
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
    }
}
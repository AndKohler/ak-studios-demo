using AKStudios.ProductsService.Data;
using AKStudios.ProductsService.DTOs;
using AKStudios.ProductsService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKStudios.ProductsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductsDbContext _context;

        public ProductsController(ProductsDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProducts([FromQuery] string? category = null, [FromQuery] string? search = null)
        {
            var query = _context.Products.Include(p => p.GalleryImages).AsQueryable();

            // Filter by category if provided
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.Category == category);
            }

            // Filter by name search if provided
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            var products = await query.ToListAsync();

            var response = products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                Description = p.Description,
                CardImage = p.CardImage,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable,
                GalleryImages = p.GalleryImages.Select(img => new ProductImageDto
                {
                    Fit = img.Fit,
                    Full = img.Full
                }).ToList()
            }).ToList();

            return Ok(response);
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetProduct(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.GalleryImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.Category,
                Price = product.Price,
                Description = product.Description,
                CardImage = product.CardImage,
                Stock = product.Stock,
                IsAvailable = product.IsAvailable,
                GalleryImages = product.GalleryImages.Select(img => new ProductImageDto
                {
                    Fit = img.Fit,
                    Full = img.Full
                }).ToList()
            };

            return Ok(response);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct(ProductCreateDto createDto)
        {
            var newProduct = new Product
            {
                Id = Guid.NewGuid(),
                Name = createDto.Name,
                Category = createDto.Category,
                Price = createDto.Price,
                Description = createDto.Description,
                CardImage = createDto.CardImage,
                Stock = createDto.Stock,
                IsAvailable = createDto.IsAvailable,
                GalleryImages = createDto.GalleryImages.Select(img => new ProductImage
                {
                    Id = Guid.NewGuid(),
                    Fit = img.Fit,
                    Full = img.Full
                }).ToList()
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            var response = new ProductResponseDto
            {
                Id = newProduct.Id,
                Name = newProduct.Name,
                Category = newProduct.Category,
                Price = newProduct.Price,
                Description = newProduct.Description,
                CardImage = newProduct.CardImage,
                Stock = newProduct.Stock,
                IsAvailable = newProduct.IsAvailable,
                GalleryImages = newProduct.GalleryImages.Select(img => new ProductImageDto
                {
                    Fit = img.Fit,
                    Full = img.Full
                }).ToList()
            };

            return CreatedAtAction(nameof(GetProducts), new { id = response.Id }, response);
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, ProductCreateDto updateDto)
        {
            var product = await _context.Products
                .Include(p => p.GalleryImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            product.Name = updateDto.Name;
            product.Category = updateDto.Category;
            product.Price = updateDto.Price;
            product.Description = updateDto.Description;
            product.CardImage = updateDto.CardImage;
            product.Stock = updateDto.Stock;
            product.IsAvailable = updateDto.IsAvailable;

            _context.ProductImages.RemoveRange(product.GalleryImages);

            product.GalleryImages = updateDto.GalleryImages.Select(img => new ProductImage
            {
                Id = Guid.NewGuid(),
                Fit = img.Fit,
                Full = img.Full,
                ProductId = product.Id
            }).ToList();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(p => p.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.GalleryImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
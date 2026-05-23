using AKStudios.GalleryService.Data;
using AKStudios.GalleryService.DTOs;
using AKStudios.GalleryService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKStudios.GalleryService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GalleryController : ControllerBase
    {
        private readonly GalleryDbContext _context;

        public GalleryController(GalleryDbContext context)
        {
            _context = context;
        }

        // GET: api/gallery
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GalleryResponseDto>>> GetAll()
        {
            var items = await _context.GalleryItems.ToListAsync();

            var response = items.Select(i => new GalleryResponseDto
            {
                Id = i.Id,
                Name = i.Name,
                Image = i.Image
            }).ToList();

            return Ok(response);
        }

        // GET: api/gallery/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<GalleryResponseDto>> GetById(Guid id)
        {
            var item = await _context.GalleryItems.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(new GalleryResponseDto
            {
                Id = item.Id,
                Name = item.Name,
                Image = item.Image
            });
        }

        // POST: api/gallery
        [HttpPost]
        public async Task<ActionResult<GalleryResponseDto>> Create(GalleryCreateDto createDto)
        {
            var newItem = new GalleryItem
            {
                Id = Guid.NewGuid(),
                Name = createDto.Name,
                Image = createDto.Image
            };

            _context.GalleryItems.Add(newItem);
            await _context.SaveChangesAsync();

            var response = new GalleryResponseDto
            {
                Id = newItem.Id,
                Name = newItem.Name,
                Image = newItem.Image
            };

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        // PUT: api/gallery/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, GalleryCreateDto updateDto)
        {
            var item = await _context.GalleryItems.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            item.Name = updateDto.Name;
            item.Image = updateDto.Image;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/gallery/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _context.GalleryItems.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            _context.GalleryItems.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
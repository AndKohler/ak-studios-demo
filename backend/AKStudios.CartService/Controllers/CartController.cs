using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKStudios.CartService.Data;
using AKStudios.CartService.Models;
using AKStudios.CartService.DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKStudios.CartService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly CartDbContext _context;

        public CartController(CartDbContext context)
        {
            _context = context;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] OrderRequestDto request)
        {
            if (request == null || !request.CartItems.Any())
            {
                return BadRequest("Invalid order request or empty cart.");
            }

            var order = new CartOrder
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Address = request.Address,
                City = request.City,
                PostalCode = request.PostalCode,
                Country = request.Country,
                PaymentMethod = request.PaymentMethod,
                TotalAmount = request.TotalCartPrice,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in request.CartItems)
            {
                order.OrderItems.Add(new CartOrderItem
                {
                    ProductId = item.ProductId,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity
                });
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var response = new OrderResponseDto
            {
                Id = order.Id,
                FirstName = order.FirstName,
                Email = order.Email,
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt
            };

            return Ok(response);
        }
    }
}
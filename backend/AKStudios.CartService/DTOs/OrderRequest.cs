using System;
using System.Collections.Generic;

namespace AKStudios.CartService.DTOs
{
    public class OrderRequestDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "card";
        public decimal TotalCartPrice { get; set; }
        public List<OrderItemDto> CartItems { get; set; } = new();
    }
}
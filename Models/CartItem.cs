using InventoryManagementSystem.Models;
using System.Diagnostics;

namespace InventoryManagementSystem.Models
{
    public class CartItem//عنصر داخل السلة 
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal => Product.Price * Quantity;
        public decimal TotalPrice => SubTotal;
    }
}

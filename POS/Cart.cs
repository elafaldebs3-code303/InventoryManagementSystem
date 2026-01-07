using InventoryManagementSystem.Exceptions;
using InventoryManagementSystem.Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace InventoryManagementSystem.POS
{
    public sealed class Cart   // ← فقط أضفنا sealed
    {
        private readonly List<CartItem> items = new List<CartItem>();
        public decimal Total => Items.Sum(i => i.SubTotal);
        public IReadOnlyList<CartItem> Items => items;

        //  إضافة  منتج للسلة
        public void AddProduct(Product product, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            if (product.Quantity < quantity)
                throw new OutOfStockException($"Product '{product.Name}' out of stock.");

            var existing = items.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existing != null)
            {
                if (product.Quantity < existing.Quantity + quantity)
                    throw new OutOfStockException($"Not enough stock for '{product.Name}'.");

                existing.Quantity += quantity;
            }
            else
            {
                items.Add(new CartItem
                {
                    Product = product,
                    Quantity = quantity
                });
            }
        }

        // ➖ إزالة منتج
        public void RemoveProduct(int productId)
        {
            var item = items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null)
                items.Remove(item);
        }

        // 💰 الإجمالي
        public decimal GetTotal()
        {
            return items.Sum(i => i.TotalPrice);
        }

        // 🧹 تفريغ السلة
        public void Clear()
        {
            items.Clear();
        }

        public void PrintCart()
        {
            Console.WriteLine("\n--- Cart ---");
            foreach (var item in Items)
            {
                Console.WriteLine($"{item.Product.Name} x {item.Quantity} = {item.SubTotal}");
            }
            Console.WriteLine($"TOTAL: {Total}");
        }
    }
}
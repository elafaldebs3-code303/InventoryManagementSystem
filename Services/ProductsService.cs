using System;
using System.Collections.Generic;
using System.IO;
using InventoryManagementSystem.Models;
using System.Linq;


namespace InventoryManagementSystem.Services
{
    public static class ProductService
    {
        public static List<Product> LoadProducts(string filePath)
        {
            var products = new List<Product>();

            if (!File.Exists(filePath))
                return products;

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',');

                products.Add(new Product
                {
                    Id = int.Parse(parts[0].Trim()),
                    Name = parts[1].Trim(),
                    CategoryId = int.Parse(parts[2].Trim()),
                    Price = decimal.Parse(parts[3].Trim()),
                    Quantity = int.Parse(parts[4].Trim())
                });
            }

            return products;
        }

        // 👑 النسخة الصحيحة للإضافة
        public static void AddProduct(string filePath,string name,int categoryId, decimal price,int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Product name cannot be empty.");

            if (price <= 0)
                throw new Exception("Price must be greater than zero.");

            if (quantity < 0)
                throw new Exception("Quantity cannot be negative.");

            var products = LoadProducts(filePath);
            int newId = products.Count == 0 ? 1 : products.Max(p => p.Id) + 1;

            var product = new Product
            {
                Id = newId,
                Name = name.Trim(),
                CategoryId = categoryId,
                Price = price,
                Quantity = quantity
            };

            File.AppendAllText(filePath, product + Environment.NewLine);
        }
       
        public static void EditProduct(string filePath,int productId, string newName, int newCategoryId,decimal newPrice,int newQuantity)
        {
            var products = LoadProducts(filePath);

            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
                throw new Exception("Product not found.");

            product.Name = newName.Trim();
            product.CategoryId = newCategoryId;
            product.Price = newPrice;
            product.Quantity = newQuantity;

            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                foreach (var p in products)
                {
                    writer.WriteLine(p.ToString());
                }
            }
        }
        public static void DeleteProduct(string filePath, int productId)
        {
            var products = LoadProducts(filePath);

            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
                throw new Exception("Product not found.");

            products.Remove(product);

            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                foreach (var p in products)
                {
                    writer.WriteLine(p.ToString());
                }
            }
        }

    }
}
using InventoryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace InventoryManagementSystem.Services
{
    public static class OrderService
    {
        private static string OrdersPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Orders", "Orders.txt");

        // ================= SAVE ORDER =================
        public static void SaveOrder(Order order)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(OrdersPath));

                var orders = LoadOrders();
                order.OrderID = orders.Count == 0 ? 1 : orders.Max(o => o.OrderID) + 1;

                File.AppendAllText(OrdersPath, order + Environment.NewLine);
            }
            catch (UnauthorizedAccessException)
            {
                throw new Exception("Access denied while saving orders.");
            }
            catch (IOException)
            {
                throw new Exception("File error while saving order.");
            }
        }

        // ================= LOAD ORDERS =================
        public static List<Order> LoadOrders()
        {
            var orders = new List<Order>();

            if (!File.Exists(OrdersPath))
                return orders;

            try
            {
                var lines = File.ReadAllLines(OrdersPath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split('|');

                    var order = new Order
                    {
                        OrderID = int.Parse(parts[0]),
                        CustomerName = parts[1],
                        OrderDate = DateTime.Parse(parts[2])
                    };

                    var items = parts[3].Split(';');
                    foreach (var item in items)
                    {
                        var data = item.Split(',');
                        order.Items.Add(new OrderItem
                        {
                            ProductId = int.Parse(data[0]),
                            ProductName = data[1],
                            Price = decimal.Parse(data[2]),
                            Quantity = int.Parse(data[3])
                        });
                    }

                    orders.Add(order);
                }
            }
            catch (IOException)
            {
                throw new Exception("Error reading orders file.");
            }

            return orders;
        }

        // ================= SEARCH BY CUSTOMER =================
        public static List<Order> SearchByCustomer(string customerName)
        {
            return LoadOrders()
                .Where(o => o.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ================= CUSTOMER INVOICES =================
        public static string CustomerInvoices(string customerName)
        {
            var orders = SearchByCustomer(customerName);

            if (!orders.Any())
                return "No orders found for this customer.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Invoices for {customerName}");
            sb.AppendLine("--------------------------------");

            foreach (var order in orders)
                sb.AppendLine(order.GenerateInvoice());

            return sb.ToString();
        }

        // ================= MONTHLY REPORT =================
        public static string MonthlyReport(int year, int month)
        {
            var orders = LoadOrders()
                .Where(o => o.OrderDate.Year == year && o.OrderDate.Month == month)
                .ToList();

            StringBuilder report = new StringBuilder();
            report.AppendLine("===== Monthly Report =====");
            report.AppendLine($"Month: {month}/{year}");
            report.AppendLine("--------------------------");

            decimal totalProfit = 0;

            foreach (var order in orders)
            {
                report.AppendLine(
                    $"Order #{order.OrderID} | {order.CustomerName} | {order.Total}");
                totalProfit += order.Total;
            }

            report.AppendLine("--------------------------");
            report.AppendLine($"TOTAL PROFIT: {totalProfit}");
            report.AppendLine("==========================");

            return report.ToString();
        }
        // ================= SAVE CUSTOMER INVOICES =================
        public static void SaveCustomerInvoices(string customerName)
        {
            string reportsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "Invoices");
            Directory.CreateDirectory(reportsPath); // انشاء المجلد لو مش موجود

            string content = CustomerInvoices(customerName); // جلب النص الموجود عندك
            if (content == "No orders found for this customer.")
            {
                Console.WriteLine(content);
                return;
            }

            string safeName = System.Text.RegularExpressions.Regex.Replace(customerName, @"[^a-zA-Z0-9]", "_");
            string filePath = Path.Combine(reportsPath, $"Invoices_{safeName}.txt");

            File.WriteAllText(filePath, content);

            Console.WriteLine($"Invoices for {customerName} saved successfully at {filePath}.");
        }
        // ================= SAVE PRODUCTS REPORT =================
        public static void SaveProductsReport()
        {
            string productsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Products", "Products.txt");
            string categoriesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Categories", "Categories.txt");

            var products = ProductService.LoadProducts(productsPath);
            var categories = CategoryService.LoadCategories(categoriesPath);

            StringBuilder report = new StringBuilder();
            report.AppendLine("====== PRODUCTS REPORT ======");
            report.AppendLine($"Total Products: {products.Count}");
            report.AppendLine("-----------------------------");

            foreach (var p in products)
            {
                string categoryName = categories.FirstOrDefault(c => c.Id == p.CategoryId)?.Name ?? "Unknown";
                report.AppendLine($"ID: {p.Id} | Name: {p.Name} | Category: {categoryName} | Price: {p.Price} | Qty: {p.Quantity}");
            }

            report.AppendLine("=============================");

            string reportsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "Products");
            Directory.CreateDirectory(reportsPath);

            string filePath = Path.Combine(reportsPath, $"ProductsReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            File.WriteAllText(filePath, report.ToString());

            Console.WriteLine($"Products report saved successfully at {filePath}.");
        }

        // ================= SAVE MONTHLY REPORT =================
        public static void SaveMonthlyReportToFile(int year, int month)
        {
            string reportsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "Monthly");
            Directory.CreateDirectory(reportsPath);

            string content = MonthlyReport(year, month);
            string filePath = Path.Combine(reportsPath, $"MonthlyReport_{year}_{month}.txt");

            File.WriteAllText(filePath, content);
            Console.WriteLine("Monthly report saved successfully.");
        }
        // ====== RETURN ORDER ======
        public static void ReturnOrder(int orderId)
        {
            var orders = LoadOrders();
            var order = orders.FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
            {
                Console.WriteLine("Order not found.");
                return;
            }

            // تحديث المخزون
            string productsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Products", "Products.txt");
            var products = ProductService.LoadProducts(productsPath);

            foreach (var item in order.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    product.Quantity += item.Quantity; // ارجاع الكمية للمخزون
                }
            }

            // حذف الطلب من Orders.txt
            orders.Remove(order);

            using (var writer = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Orders", "Orders.txt"), false))
            {
                foreach (var o in orders)
                    writer.WriteLine(o.ToString());
            }

            // حفظ المنتجات بعد تعديل الكميات
            using (var writer = new StreamWriter(productsPath, false))
            {
                foreach (var p in products)
                    writer.WriteLine(p.ToString());
            }

            Console.WriteLine($"Order #{orderId} has been returned and stock updated.");
        }

    }
}
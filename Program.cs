using InventoryManagementSystem.Exceptions;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.POS;
using InventoryManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace InventoryManagementSystem
{
    internal class Program
    {
        static void Main()
        {
            SystemInitializer.Initialize();

            // =================== LOGIN ===================
            Console.Write("Username: ");
            string username = Console.ReadLine()?.Trim();

            if (!Regex.IsMatch(username ?? "", @"^[a-zA-Z0-9]{3,20}$"))
            {
                Console.WriteLine("Invalid username format.");
                return;
            }

            Console.Write("Password: ");
            string password = Console.ReadLine()?.Trim();

            if (!Regex.IsMatch(password ?? "", @"^.{4,20}$"))
            {
                Console.WriteLine("Invalid password format.");
                return;
            }

            try
            {
                User loggedUser = AuthService.Login(username, password);

                Console.WriteLine($"Welcome {loggedUser.Username} ({loggedUser.Role})");

                switch (loggedUser.Role)
                {
                    case "Admin":
                        AdminMenu();
                        break;
                    case "Employee":
                        EmployeeMenu();
                        break;
                    default:
                        Console.WriteLine("Unknown role.");
                        break;
                }
            }
            catch (LoginException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // ================= ADMIN MENU =================
        static void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Admin Menu ---");
                Console.WriteLine("1. Manage Categories");
                Console.WriteLine("2. Manage Products");
                Console.WriteLine("3. Orders Reports");
                Console.WriteLine("4. Manage Users");
                Console.WriteLine("0. Logout");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ManageCategories(); break;
                    case "2": ManageProducts(); break;
                    case "3": OrdersReportsMenu(); break;
                    case "4": ManageUsers(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }
        // ================= CATEGORIES =================
        static void ManageCategories()
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Categories",
                "Categories.txt"
            );

            while (true)
            {
                Console.WriteLine("1. View Categories");
                Console.WriteLine("2. Add Category");
                Console.WriteLine("3. Edit Category");
                Console.WriteLine("4. Delete Category");
                Console.WriteLine("0. Back");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                if (choice == "0") return;

                try
                {
                    if (choice == "1")
                    {
                        var categories = CategoryService.LoadCategories(path);
                        Console.WriteLine($"Total: {categories.Count}");
                        foreach (var c in categories)
                            Console.WriteLine($"{c.Id} - {c.Name}");
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Enter category name: ");
                        string name = Console.ReadLine();

                        if (!Regex.IsMatch(name ?? "", @"^[a-zA-Z\s]{3,30}$"))
                        {
                            Console.WriteLine("Invalid category name.");
                            continue;
                        }

                        CategoryService.AddCategory(path, name);
                    }
                    else if (choice == "3")
                    {
                        Console.Write("Enter Category ID to edit: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Enter new name: ");
                        string newName = Console.ReadLine();

                        if (!Regex.IsMatch(newName ?? "", @"^[a-zA-Z\s]{3,30}$"))
                        {
                            Console.WriteLine("Invalid category name.");
                            return;
                        }

                        CategoryService.EditCategory(path, id, newName);
                        Console.WriteLine("Category updated successfully.");
                    }
                    else if (choice == "4")
                    {
                        Console.Write("Enter Category ID to delete: ");
                        int id = int.Parse(Console.ReadLine());

                        CategoryService.DeleteCategory(path, id);
                        Console.WriteLine("Category deleted successfully.");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error processing categories.");
                }
            }
        }

        // ================= PRODUCTS =================
        static void ManageProducts()
        {
            string productsPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Products",
                "Products.txt"
            );

            string categoriesPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Categories",
                "Categories.txt"
            );

            while (true)
            {
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Edit Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Products Report");
                Console.WriteLine("0. Back");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                if (choice == "0") return;

                try
                {
                    var categories = CategoryService.LoadCategories(categoriesPath);
                    if (choice == "1")
                    {
                        var products = ProductService.LoadProducts(productsPath);
                        Console.WriteLine($"Total: {products.Count}");

                        foreach (var p in products)
                        {
                            string categoryName =
                                categories.FirstOrDefault(c => c.Id == p.CategoryId)?.Name ?? "Unknown";

                            Console.WriteLine($"{p.Id} - {p.Name} | {categoryName} | {p.Price} | Qty:{p.Quantity}");
                        }
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Product name: ");
                        string name = Console.ReadLine();

                        if (!Regex.IsMatch(name ?? "", @"^[a-zA-Z\s]{3,30}$"))
                        {
                            Console.WriteLine("Invalid product name.");
                            continue;
                        }

                        Console.WriteLine("Select Category Id:");
                        foreach (var c in categories)
                            Console.WriteLine($"{c.Id} - {c.Name}");

                        int categoryId = int.Parse(Console.ReadLine());

                        Console.Write("Price: ");
                        decimal price = decimal.Parse(Console.ReadLine());

                        Console.Write("Quantity: ");
                        int qty = int.Parse(Console.ReadLine());

                        ProductService.AddProduct(
                            productsPath,
                            name,
                            categoryId,
                            price,
                            qty
                        );
                    }
                    else if (choice == "3")
                    {
                        Console.Write("Enter Product ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("New name: ");
                        string name = Console.ReadLine();

                        if (!Regex.IsMatch(name ?? "", @"^[a-zA-Z\s]{3,30}$"))
                        {
                            Console.WriteLine("Invalid product name.");
                            return;
                        }

                        Console.WriteLine("Select new Category ID:");
                        foreach (var c in categories)
                            Console.WriteLine($"{c.Id} - {c.Name}");

                        int categoryId = int.Parse(Console.ReadLine());

                        Console.Write("New price: ");
                        decimal price = decimal.Parse(Console.ReadLine());

                        Console.Write("New quantity: ");
                        int qty = int.Parse(Console.ReadLine());

                        ProductService.EditProduct(
                            productsPath,
                            id,
                            name,
                            categoryId,
                            price,
                            qty
                        );

                        Console.WriteLine("Product updated successfully.");
                    }
                    else if (choice == "4")
                    {
                        Console.Write("Enter Product ID: ");
                        int id = int.Parse(Console.ReadLine());

                        ProductService.DeleteProduct(productsPath, id);
                        Console.WriteLine("Product deleted successfully.");
                    }
                    else if (choice == "5")
                    {
                        ShowProductsReport();
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error processing products.");
                }
            }
        }
        // ================= PRODUCTS REPORT =================
        static void ShowProductsReport()
        {
            string productsPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Products",
                "Products.txt"
            );

            string categoriesPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Categories",
                "Categories.txt"
            );

            var products = ProductService.LoadProducts(productsPath);
            var categories = CategoryService.LoadCategories(categoriesPath);

            StringBuilder report = new StringBuilder();

            report.AppendLine("====== PRODUCTS REPORT ======");
            report.AppendLine($"Total Products: {products.Count}");
            report.AppendLine("-----------------------------");

            foreach (var p in products)
            {
                string categoryName =
                    categories.FirstOrDefault(c => c.Id == p.CategoryId)?.Name ?? "Unknown";

                report.AppendLine(
                    $"ID: {p.Id} | Name: {p.Name} | Category: {categoryName} | Price: {p.Price} | Qty: {p.Quantity}"
                );
            }

            report.AppendLine("=============================");

            Console.WriteLine(report.ToString());
        }

        // ================= ORDERS REPORTS =================
        static void OrdersReportsMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Orders Reports ---");
                Console.WriteLine("1. Search Orders by Customer");
                Console.WriteLine("2. Monthly Profit Report");
                Console.WriteLine("3. Customer Invoices");
                Console.WriteLine("4. Return Order");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter customer name: ");
                            string name = Console.ReadLine();
                            var orders = OrderService.SearchByCustomer(name);

                            if (orders.Count == 0)
                            {
                                Console.WriteLine("No orders found for this customer.");
                                break;
                            }

                            foreach (var order in orders)
                                Console.WriteLine(order.GenerateInvoice());
                            break;

                        case "2":
                            Console.Write("Enter year: ");
                            int year = int.Parse(Console.ReadLine());

                            Console.Write("Enter month (1-12): ");
                            int month = int.Parse(Console.ReadLine());

                            string report = OrderService.MonthlyReport(year, month);
                            Console.WriteLine(report);

                            OrderService.SaveMonthlyReportToFile(year, month);
                            Console.WriteLine("Monthly report saved successfully.");
                            break;

                        case "3":
                            Console.Write("Customer name: ");
                            string customer = Console.ReadLine();
                            Console.WriteLine(OrderService.CustomerInvoices(customer));
                            break;
                        case "4":
                            Console.Write("Enter Order ID to return: ");
                            if (int.TryParse(Console.ReadLine(), out int returnId))
                                OrderService.ReturnOrder(returnId);
                            else
                                Console.WriteLine("Invalid Order ID.");
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid number format.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        // ================= USERS =================
        static void ManageUsers()
        {
            while (true)
            {
                Console.WriteLine("\n--- Manage Users ---");
                Console.WriteLine("1. View Users");
                Console.WriteLine("2. Add User");
                Console.WriteLine("3. Edit User");
                Console.WriteLine("4. Delete User");
                Console.WriteLine("0. Back");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": UserService.ViewUsers(); break;
                    case "2": UserService.AddUser(); break;
                    case "3": UserService.EditUser(); break;
                    case "4": UserService.DeleteUser(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        // ================= EMPLOYEE MENU =================
        static void EmployeeMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Employee Menu ---");
                Console.WriteLine("1. Start POS");
                Console.WriteLine("2. Run POS");
                Console.WriteLine("0. Logout");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "0": return;
                    case "1": POSMenu(true); break;   // السماح بالإزالة قبل الدفع
                    case "2": POSMenu(false); break;  // عدم السماح بالإزالة قبل الدفع
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }
        

        
        // ================= POS MENU =================
        static void POSMenu(bool allowRemoveBeforeCheckout)
        {
            string productsPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Products",
                "Products.txt"
            );

            var products = ProductService.LoadProducts(productsPath);
            var cart = new Cart();

            Console.Write("Enter customer name: ");
            string customerName = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("\n--- POS ---");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add Product to Cart");
                Console.WriteLine("3. View Cart");
                if (allowRemoveBeforeCheckout)
                    Console.WriteLine("4. Remove Product from Cart");
                Console.WriteLine("5. Checkout");
                Console.WriteLine("0. Cancel");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            foreach (var p in products)
                                Console.WriteLine($"{p.Id} - {p.Name} | {p.Price} | Stock: {p.Quantity}");
                            break;

                        case "2":
                            Console.Write("Product ID: ");
                            int productId = int.Parse(Console.ReadLine());

                            Console.Write("Quantity: ");
                            int qty = int.Parse(Console.ReadLine());

                            var product = products.FirstOrDefault(p => p.Id == productId);
                            if (product == null)
                            {
                                Console.WriteLine("Product not found.");
                                break;
                            }

                            cart.AddProduct(product, qty);
                            Console.WriteLine("Added to cart.");
                            break;

                        case "3":
                            cart.PrintCart();
                            break;

                        case "4":
                            if (allowRemoveBeforeCheckout)
                            {
                                Console.Write("Product ID to remove: ");
                                int removeId = int.Parse(Console.ReadLine());
                                cart.RemoveProduct(removeId);
                                Console.WriteLine("Removed.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice.");
                            }
                            break;

                        case "5":
                            ICheckout checkoutService = new CartCheckoutService();
                            var order = checkoutService.Checkout(cart, customerName);
                            OrderService.SaveOrder(order);

                            Console.WriteLine(order.GenerateInvoice());
                            Console.WriteLine("Order completed successfully.");
                            cart.Clear();
                            return;

                        case "0":
                            Console.WriteLine("Order cancelled.");
                            return;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (OutOfStockException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        
    }
}
// string usersFilePath = @"C:\Users\DELL\source\repos\InventoryManagementSystem\InventoryManagementSystem\Users\Users.txt";
// تحميل المستخدمين
// Console.WriteLine(usersFilePath);
//هاد الملف مسؤول عن عرض القوائم وادخال المستخدم وطباعة النتائج واستدعاء الميثودات من Services 


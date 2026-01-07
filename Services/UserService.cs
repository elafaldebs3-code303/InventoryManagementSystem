using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Exceptions;

namespace InventoryManagementSystem.Services
{
    public static class UserService
    {
        private static string UsersPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Users", "Users.txt");

        // ====== Load Users ======
        public static List<User> LoadUsers()
        {
            var users = new List<User>();

            if (!File.Exists(UsersPath))
                return users;

            var lines = File.ReadAllLines(UsersPath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                var parts = line.Split(',');
                users.Add(new User
                {
                    Id = int.Parse(parts[0].Trim()),
                    Username = parts[1].Trim(),
                    Password = parts[2].Trim(),
                    Role = parts[3].Trim()
                });
            }

            return users;
        }

        // ====== Save Users ======
        private static void SaveUsers(List<User> users)
        {
            using (var writer = new StreamWriter(UsersPath, false))
            {
                foreach (var u in users)
                {
                    writer.WriteLine($"{u.Id},{u.Username},{u.Password},{u.Role}");
                }
            }
        }

        // ====== Add User ======
        public static void AddUser()
        {
            var users = LoadUsers();

            Console.Write("Enter Username: ");
            string username = Console.ReadLine()?.Trim();

            if (!Regex.IsMatch(username ?? "", @"^[a-zA-Z0-9]{3,20}$"))
            {
                Console.WriteLine("Invalid username format.");
                return;
            }

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Username already exists.");
                return;
            }

            Console.Write("Enter Password: ");
            string password = Console.ReadLine()?.Trim();

            if (!Regex.IsMatch(password ?? "", @"^.{4,20}$"))
            {
                Console.WriteLine("Invalid password format.");
                return;
            }

            Console.Write("Enter Role (Admin/Employee): ");
            string role = Console.ReadLine()?.Trim();

            if (role != "Admin" && role != "Employee")
            {
                Console.WriteLine("Invalid role.");
                return;
            }

            int newId = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;

            users.Add(new User
            {
                Id = newId,
                Username = username,
                Password = password,
                Role = role
            });

            SaveUsers(users);
            Console.WriteLine("User added successfully.");
        }

        // ====== Edit User ======
        public static void EditUser()
        {
            var users = LoadUsers();

            Console.Write("Enter User ID to edit: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            Console.Write($"New Username (current: {user.Username}): ");
            string username = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(username))
            {
                if (!Regex.IsMatch(username, @"^[a-zA-Z0-9]{3,20}$"))
                {
                    Console.WriteLine("Invalid username format.");
                    return;
                }
                user.Username = username;
            }

            Console.Write($"New Password (current: {user.Password}): ");
            string password = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(password))
            {
                if (!Regex.IsMatch(password, @"^.{4,20}$"))
                {
                    Console.WriteLine("Invalid password format.");
                    return;
                }
                user.Password = password;
            }

            Console.Write($"New Role (Admin/Employee) (current: {user.Role}): ");
            string role = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(role))
            {
                if (role != "Admin" && role != "Employee")
                {
                    Console.WriteLine("Invalid role.");
                    return;
                }
                user.Role = role;
            }

            SaveUsers(users);
            Console.WriteLine("User updated successfully.");
        }

        // ====== Delete User ======
        public static void DeleteUser()
        {
            var users = LoadUsers();

            Console.Write("Enter User ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            users.Remove(user);
            SaveUsers(users);
            Console.WriteLine("User deleted successfully.");
        }

        // ====== View Users ======
        public static void ViewUsers()
        {
            var users = LoadUsers();
            Console.WriteLine("=== Users List ===");
            foreach (var u in users)
            {
                Console.WriteLine($"ID: {u.Id} | Username: {u.Username} | Role: {u.Role}");
            }
        }
    }
}

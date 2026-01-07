using System;
using System.IO;

namespace InventoryManagementSystem.Services
{
    public static class SystemInitializer
    {
        public static void Initialize()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            // ======== Create Directories ========
            CreateDirectory(Path.Combine(baseDir, "Users"));
            CreateDirectory(Path.Combine(baseDir, "Categories"));
            CreateDirectory(Path.Combine(baseDir, "Products"));
            CreateDirectory(Path.Combine(baseDir, "Orders"));
            CreateDirectory(Path.Combine(baseDir, "Reports"));

            // ======== Create Files ========
            CreateFile(Path.Combine(baseDir, "Users", "Users.txt"));
            CreateFile(Path.Combine(baseDir, "Categories", "Categories.txt"));
            CreateFile(Path.Combine(baseDir, "Products", "Products.txt"));
            CreateFile(Path.Combine(baseDir, "Orders", "Orders.txt"));
            // بعد إنشاء مجلد Reports الرئيسي
            string reportsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");

            // إنشاء المجلدات الفرعية
            Directory.CreateDirectory(Path.Combine(reportsPath, "Monthly"));   // لتقارير الشهرية
            Directory.CreateDirectory(Path.Combine(reportsPath, "Invoices"));  // لتقارير فواتير الزبائن
            Directory.CreateDirectory(Path.Combine(reportsPath, "Products"));  // لتقارير المنتجات
            Directory.CreateDirectory(Path.Combine(reportsPath, "Returns"));   // لتقارير الإرجاع (اختياري)
        }

        private static void CreateDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        private static void CreateFile(string path)
        {
            if (!File.Exists(path))
            {
                File.Create(path).Close(); // Close مهم حتى ما يظل الملف مقفول
            }
        }
    }
}
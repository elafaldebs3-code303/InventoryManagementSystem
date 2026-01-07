using System;
using System.Collections.Generic;
using System.IO;
using InventoryManagementSystem.Models;
using System.Linq;
namespace InventoryManagementSystem.Services
{
    public static class CategoryService//مافيو خصائص ولا متغيرات يعني ما بيخزن بيانات يعني ماعندو الحالة لهيك ستاتيك
    {
        public static List<Category> LoadCategories(string filePath)
        {
            var categories = new List<Category>();

            if (!File.Exists(filePath))
                return categories;

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                var parts = line.Split(',');

                categories.Add(new Category
                {
                    Id = int.Parse(parts[0].Trim()),
                    Name = parts[1].Trim()
                });
            }

            return categories;
        }


        public static void AddCategory(string filePath, string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                Console.WriteLine("Category name cannot be empty.");
                return;
            }

            var categories = LoadCategories(filePath);

            int newId = categories.Count == 0 ? 1 : categories.Max(c => c.Id) + 1;

            var category = new Category
            {
                Id = newId,
                Name = categoryName.Trim()
            };

            File.AppendAllText(filePath, category + Environment.NewLine);

            Console.WriteLine("Category added successfully.");
        }
        public static void EditCategory(string filePath, int categoryId, string newName)
        {
            var categories = LoadCategories(filePath);

            var category = categories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null)
                throw new Exception("Category not found.");

            category.Name = newName.Trim();

            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                //كلاس ستريم رايتر لكتابة ع الملفات سطر سطر او تدريجيا 
                //ما تكتب الملف دفعة وحدة 
                //استخدمناه لان عدلنا عنصر داخل الليست 
                //فبددنا نكتب الملف سطر سطر
                //الطريقة التانية لكتابة ملف بتكتب الملف دفعة وحدة ومو مناسبة ومو مناسبة لللتعديل سطر سطر 
                //يعني نستخدم ستريم كمان عند وجود لوب
                //فولس يعني امسح محتوى الملف واكتب من جديد اما ترو يعني ضيف ع اخر الملف ولو كتبنا تلرو لح يصير في تكرار للبيانات وما تعدل السطر بل نضاف سطر
                //الملف فضيتوا ورديت عبيتوا من خلال المصفوفة يلي عدلت عليها 

                foreach (var c in categories)
                {
                    writer.WriteLine(c.ToString());
                }
            }
        }
        public static void DeleteCategory(string filePath, int categoryId)
        {
            var categories = LoadCategories(filePath);

            var category = categories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null)
                throw new Exception("Category not found.");

            categories.Remove(category);

            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                foreach (var c in categories)
                {
                    writer.WriteLine(c.ToString());
                }
            }
            //فرغت الملف ورديت كتبت كلشي فيو من خلال الليست يلي عدلت او حزفت منها والقلم هو الكائن المشتق من كلاس ستريم رايتر
        }
    }

}


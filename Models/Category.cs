namespace InventoryManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"{Id},{Name}";//حولتوا لهيك سطر للتخزين بالملف النصي
        }
    }
}

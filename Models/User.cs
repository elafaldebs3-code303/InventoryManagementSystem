namespace InventoryManagementSystem.Models
{
    public class User//منطق البرنامج اي كود
    {
        public int Id { get; set; } // معرف المستخدم
        public string Username { get; set; }
        public string Password { get; set; }//كلمة المرور
        public string Role { get; set; } // دور المستخدم هو Admine  ولا employee
    }
}


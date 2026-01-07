using System.Collections.Generic;
using System.Linq;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Exceptions;
using InventoryManagementSystem.Services;

public class AuthService // مسؤول فقط عن تسجيل الدخول (SRP ✔)
{
    public static User Login(string username, string password)
    {
        List<User> users = UserService.LoadUsers();

        foreach (User user in users)
        {
            if (user.Username == username && user.Password == password)
            {
                return user; // نجاح
            }
        }

        throw new LoginException("Invalid username or password"); // فشل
    }
}
//هذا الكلاس مسؤؤل بس عن تسجيل الدخول مبدا SRP

// منطق تسجيل الدخول اي كود تسجيل الدخول
// الكلاس سواء كان فيو خصائص او متغيرات داخلية او مافيو اذا الميثود ما استخدمتن بتكون ستاتيك
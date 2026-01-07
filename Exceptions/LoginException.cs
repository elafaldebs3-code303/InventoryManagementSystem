using System;

namespace InventoryManagementSystem.Exceptions
{
    //يستخدم اذا كلمة المرور خاطئة او اسم غير  موجود
    public class LoginException : Exception
    {
        public LoginException(string message) : base(message)
        {
        }
    }
}

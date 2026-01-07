using System;

namespace InventoryManagementSystem.Exceptions
{
    //يستخدم اذا ملف مفقود او فشل قراءة/كتابة
    public class FileOperationException : Exception
    {
        public FileOperationException(string message) : base(message)
        {
        }
    }
}

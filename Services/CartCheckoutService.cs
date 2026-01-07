using System;
using System.Linq;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.POS;

namespace InventoryManagementSystem.Services
{
    public  class CartCheckoutService : ICheckout
    {
        //مسؤول عن تحويل الكارت ل اوردير و خصم المخزون وتفريغ السلة واستدعاء الحفظ
        //لربط ال Cart مع Order
        public  Order Checkout(Cart cart, string customerName)
        {
            if (cart == null) throw new ArgumentNullException(nameof(cart));
            if (!cart.Items.Any())
                throw new Exception("Cart is empty.");

            // إنشاء أمر جديد
            var order = new Order
            {
                OrderID = (int)DateTime.Now.Ticks, // يمكنك تعديل طريقة توليد OrderID
                CustomerName = customerName,
                OrderDate = DateTime.Now
            };

            // تحويل كل عنصر من CartItem إلى OrderItem وإضافته إلى Order
            foreach (var item in cart.Items)
            {
                // خصم المخزون
                item.Product.Quantity -= item.Quantity;

                // إضافة العنصر إلى Order بعد تحويله
                order.Items.Add(new OrderItem
                {
                    ProductId = item.Product.Id,
                    ProductName = item.Product.Name,
                    Price = item.Product.Price,
                    Quantity = item.Quantity,
                    
                });
            }

            // مسح محتويات السلة بعد إتمام الشراء
            cart.Clear();
            //حفظ الطلب التخزين مو من مسؤولية الكلاس 
            OrderService.SaveOrder(order);
            return order;
            //مسؤول عن حفظ الطلبات في الملف وقراءة الطلبات من الملف وتوليد OrderID
            // حفظ تحميل توليد اي دي جاهز للربط مع بوس
        }
    }
}
namespace InventoryManagementSystem.Models
{
    //استخدمناه لان بيانات فقط عنصر داخل الطلب 
    public struct OrderItem
    {
        
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal SubTotal => Price * Quantity;

        public override string ToString()
        {
            return $"{ProductName} x{Quantity} = {SubTotal}";
        }
    }
}
//هون ماحطيت كائن كامل  لان ماعد بدي عدل على خواص المنتج انا هون بدي سجل ثابت لان هاد عنصر من الفاتور
//ستركت هو نسخ القيمة يعني لو عندي متغير قيمته 5 وجبت متغير تاني اسندتلوا المتغير الاول لح ياخد نسخ من القيمة يلي هي 5 ولو اجيت عدلت قيمة المتغير التاني مالح تنعكس ع  قيمة المتغير الاول
//OrderItem m = new OrderItem() ; m.ProductName=elaf ;
//OrderItem b = m ; co.wl(b.ProductName)=> elaf ,, co.wl(m.ProductName)=> elaf
//b.ProductName= heba ; co.wl(b.ProductName)=> heba ,, co.wl(m.ProductName)=> elaf
// لو كان OrderItem من نوع كلاس النتيجة بعد التعديل لح تكون هيك : 
//co.wl(b.ProductName)=> heba ,, co.wl(m.ProductName)=> heba
// وانا ما بدي تتغير سجل الفاتورة بعد انتهاء الشراء لهيك بعمل ستراكت مشان ما تتغير البيانت بالغلط
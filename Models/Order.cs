using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace InventoryManagementSystem.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        //هي تساوي نيو منشان تكون عم تشير لشي وهن بما انو لسا ما حطيت فيها عناصر فهي هلق عم تشير ل نل ووقت ابعتلها عنصر بتصير بتشرلو 
        //ولو ما حطيت نيو كان بس مانشئا متغير بدون ما يشي لكائن فاضي

        // المجموع الكلي محسوب تلقائيًا
        public decimal Total => Items.Sum(i => i.SubTotal);

        // تقرير الفاتورة باستخدام StringBuilder
        public string GenerateInvoice()
        {
            StringBuilder invoice = new StringBuilder();

            invoice.AppendLine("=========== INVOICE ===========");
            invoice.AppendLine($"Order ID: {OrderID}");
            invoice.AppendLine($"Customer: {CustomerName}");
            invoice.AppendLine($"Date: {OrderDate}");
            invoice.AppendLine("--------------------------------");

            foreach (var item in Items)
            {
                invoice.AppendLine(item.ToString());
            }

            invoice.AppendLine("--------------------------------");
            invoice.AppendLine($"TOTAL: {Total}");
            invoice.AppendLine("================================");

            return invoice.ToString();//هي عدة اسطر
        }

        // صيغة التخزين في Orders.txt
        public override string ToString()//هي بترجعلي سطر واحد
        {
            // OrderID|Customer|Date|ProductId,Name,Price,Qty;ProductId,Name,Price,Qty|Total
            var itemsData = string.Join(";", Items.Select(i =>
                $"{i.ProductId},{i.ProductName},{i.Price},{i.Quantity}"
            ));

            return $"{OrderID}|{CustomerName}|{OrderDate}|{itemsData}|{Total}";
        }
    }
}

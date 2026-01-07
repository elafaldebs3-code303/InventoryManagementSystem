using InventoryManagementSystem.Models;
using InventoryManagementSystem.POS;

namespace InventoryManagementSystem.Services
{
    public interface ICheckout
    {
        Order Checkout(Cart cart, string customerName);
    }
}
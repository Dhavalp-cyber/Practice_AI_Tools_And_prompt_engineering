using PatelFashionHub.Models;

namespace PatelFashionHub.Services
{
    public interface ICartService
    {
        Cart GetCart();
        void AddToCart(int productId, string productName, string imageUrl, decimal price, int quantity, string? size, string? color);
        void RemoveFromCart(int productId);
        void UpdateQuantity(int productId, int quantity);
        void ClearCart();
    }
}

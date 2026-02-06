using PatelFashionHub.Models;
using System.Text.Json;

namespace PatelFashionHub.Services
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "ShoppingCart";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Cart GetCart()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return new Cart();

            var cartJson = session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
                return new Cart();

            return JsonSerializer.Deserialize<Cart>(cartJson) ?? new Cart();
        }

        public void AddToCart(int productId, string productName, string imageUrl, decimal price, int quantity, string? size, string? color)
        {
            var cart = GetCart();
            
            var existingItem = cart.Items.FirstOrDefault(i => 
                i.ProductId == productId && 
                i.SelectedSize == size && 
                i.SelectedColor == color);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = productName,
                    ImageUrl = imageUrl,
                    Price = price,
                    Quantity = quantity,
                    SelectedSize = size,
                    SelectedColor = color
                });
            }

            SaveCart(cart);
        }

        public void RemoveFromCart(int productId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            
            if (item != null)
            {
                cart.Items.Remove(item);
                SaveCart(cart);
            }
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            
            if (item != null)
            {
                if (quantity > 0)
                {
                    item.Quantity = quantity;
                }
                else
                {
                    cart.Items.Remove(item);
                }
                SaveCart(cart);
            }
        }

        public void ClearCart()
        {
            SaveCart(new Cart());
        }

        private void SaveCart(Cart cart)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            var cartJson = JsonSerializer.Serialize(cart);
            session.SetString(CartSessionKey, cartJson);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using PatelFashionHub.Services;

namespace PatelFashionHub.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;

        public CartController(ICartService cartService, IProductService productService)
        {
            _cartService = cartService;
            _productService = productService;
        }

        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1, string? size = null, string? color = null)
        {
            var product = _productService.GetProductById(productId);
            
            if (product == null)
            {
                return NotFound();
            }

            var price = product.DiscountPrice ?? product.Price;
            _cartService.AddToCart(productId, product.Name, product.ImageUrl, price, quantity, size, color);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            _cartService.RemoveFromCart(productId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            _cartService.UpdateQuantity(productId, quantity);
            return RedirectToAction("Index");
        }

        public int GetCartCount()
        {
            var cart = _cartService.GetCart();
            return cart.TotalItems;
        }
    }
}

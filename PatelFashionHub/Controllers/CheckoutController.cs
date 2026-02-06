using Microsoft.AspNetCore.Mvc;
using PatelFashionHub.Services;

namespace PatelFashionHub.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;

        public CheckoutController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            
            if (!cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            return View(cart);
        }

        [HttpPost]
        public IActionResult PlaceOrder(string name, string email, string address, string city, string state, string zip, string phone, string paymentMethod)
        {
            var cart = _cartService.GetCart();
            
            if (!cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // Here you would normally:
            // 1. Save order to database
            // 2. Process payment
            // 3. Send confirmation email
            // For now, we'll just clear the cart and show success

            _cartService.ClearCart();

            TempData["OrderSuccess"] = "Your order has been placed successfully!";
            return RedirectToAction("OrderConfirmation");
        }

        public IActionResult OrderConfirmation()
        {
            if (TempData["OrderSuccess"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }
    }
}

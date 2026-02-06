using Microsoft.AspNetCore.Mvc;
using PatelFashionHub.Models.ViewModels;
using PatelFashionHub.Services;

namespace PatelFashionHub.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Details(int id)
        {
            var product = _productService.GetProductById(id);
            
            if (product == null)
            {
                return NotFound();
            }

            var viewModel = new ProductDetailsViewModel
            {
                Product = product,
                RelatedProducts = _productService.GetRelatedProducts(id, 4)
            };

            return View(viewModel);
        }
    }
}

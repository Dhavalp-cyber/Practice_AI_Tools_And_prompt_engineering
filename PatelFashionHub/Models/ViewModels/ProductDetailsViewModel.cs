using PatelFashionHub.Models;

namespace PatelFashionHub.Models.ViewModels
{
    public class ProductDetailsViewModel
    {
        public Product Product { get; set; } = new Product();
        public List<Product> RelatedProducts { get; set; } = new List<Product>();
    }
}

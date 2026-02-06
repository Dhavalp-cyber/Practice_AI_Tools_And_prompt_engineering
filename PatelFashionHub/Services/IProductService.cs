using PatelFashionHub.Models;

namespace PatelFashionHub.Services
{
    public interface IProductService
    {
        List<Category> GetAllCategories();
        List<Product> GetAllProducts();
        Product? GetProductById(int id);
        List<Product> GetProductsByCategory(string categorySlug);
        List<Product> GetTrendingProducts(int count = 8);
        List<Product> GetFeaturedProducts(int count = 4);
        List<Product> GetRelatedProducts(int productId, int count = 4);
        List<Product> FilterAndSortProducts(
            List<Product> products,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            List<string>? sizes = null,
            List<string>? colors = null,
            List<string>? brands = null,
            string sortBy = "newest"
        );
        List<string> GetAvailableSizes();
        List<string> GetAvailableColors();
        List<string> GetAvailableBrands();
    }
}

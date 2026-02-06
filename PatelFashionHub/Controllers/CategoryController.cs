using Microsoft.AspNetCore.Mvc;
using PatelFashionHub.Models.ViewModels;
using PatelFashionHub.Services;

namespace PatelFashionHub.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IProductService _productService;
        private const int PageSize = 12;

        public CategoryController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index(
            string slug,
            decimal? minPrice,
            decimal? maxPrice,
            string? sizes,
            string? colors,
            string? brands,
            string sortBy = "newest",
            int page = 1)
        {
            // Get products for category
            var products = _productService.GetProductsByCategory(slug);
            
            if (!products.Any())
            {
                return NotFound();
            }

            // Parse filter parameters
            var selectedSizes = string.IsNullOrEmpty(sizes) ? new List<string>() : sizes.Split(',').ToList();
            var selectedColors = string.IsNullOrEmpty(colors) ? new List<string>() : colors.Split(',').ToList();
            var selectedBrands = string.IsNullOrEmpty(brands) ? new List<string>() : brands.Split(',').ToList();

            // Apply filters and sorting
            var filteredProducts = _productService.FilterAndSortProducts(
                products,
                minPrice,
                maxPrice,
                selectedSizes.Any() ? selectedSizes : null,
                selectedColors.Any() ? selectedColors : null,
                selectedBrands.Any() ? selectedBrands : null,
                sortBy
            );

            // Pagination
            var totalProducts = filteredProducts.Count;
            var totalPages = (int)Math.Ceiling(totalProducts / (double)PageSize);
            var paginatedProducts = filteredProducts.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            // Get category info
            var category = _productService.GetAllCategories().FirstOrDefault(c => c.Slug == slug);

            var viewModel = new CategoryViewModel
            {
                CategoryName = category?.Name ?? slug,
                CategorySlug = slug,
                Products = paginatedProducts,
                TotalProducts = totalProducts,
                CurrentPage = page,
                TotalPages = totalPages,
                SortBy = sortBy,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SelectedSizes = selectedSizes,
                SelectedColors = selectedColors,
                SelectedBrands = selectedBrands,
                AvailableSizes = products.SelectMany(p => p.Sizes).Distinct().OrderBy(s => s).ToList(),
                AvailableColors = products.SelectMany(p => p.Colors).Distinct().OrderBy(c => c).ToList(),
                AvailableBrands = products.Select(p => p.Brand).Distinct().OrderBy(b => b).ToList()
            };

            return View(viewModel);
        }
    }
}

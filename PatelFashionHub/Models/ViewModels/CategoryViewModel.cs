using PatelFashionHub.Models;

namespace PatelFashionHub.Models.ViewModels
{
    public class CategoryViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public List<Product> Products { get; set; } = new List<Product>();
        public int TotalProducts { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string SortBy { get; set; } = string.Empty;
        
        // Filters
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<string> SelectedSizes { get; set; } = new List<string>();
        public List<string> SelectedColors { get; set; } = new List<string>();
        public List<string> SelectedBrands { get; set; } = new List<string>();
        
        // Available filter options
        public List<string> AvailableSizes { get; set; } = new List<string>();
        public List<string> AvailableColors { get; set; } = new List<string>();
        public List<string> AvailableBrands { get; set; } = new List<string>();
    }
}

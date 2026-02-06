using PatelFashionHub.Models;

namespace PatelFashionHub.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Category> _categories;
        private readonly List<Product> _products;

        public ProductService()
        {
            _categories = InitializeCategories();
            _products = InitializeProducts();
        }

        private List<Category> InitializeCategories()
        {
            return new List<Category>
            {
                new Category { Id = 1, Name = "Women", Slug = "women", Description = "Women's Fashion Collection", ImageUrl = "https://images.unsplash.com/photo-1483985988355-763728e1935b?w=800&q=80" },
                new Category { Id = 2, Name = "Men", Slug = "men", Description = "Men's Fashion Collection", ImageUrl = "https://images.unsplash.com/photo-1490114538077-0a7f8cb49891?w=800&q=80" },
                new Category { Id = 3, Name = "Kids", Slug = "kids", Description = "Kids Fashion Collection", ImageUrl = "https://images.unsplash.com/photo-1503944583220-79d8926ad5e2?w=800&q=80" },
                new Category { Id = 4, Name = "Sports", Slug = "sports", Description = "Sports & Athleisure", ImageUrl = "https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=800&q=80" }
            };
        }

        private List<Product> InitializeProducts()
        {
            return new List<Product>
            {
                // Women's Products
                new Product
                {
                    Id = 1,
                    Name = "Elegant Floral Maxi Dress",
                    Description = "Beautiful flowing maxi dress with floral patterns",
                    Price = 2499,
                    DiscountPrice = 1999,
                    ImageUrl = "https://images.unsplash.com/photo-1595777457583-95e059d581b8?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1496747611176-843222e1e57c?w=800&q=80", "https://images.unsplash.com/photo-1572804013309-59a88b7e92f1?w=800&q=80" },
                    CategorySlug = "women",
                    CategoryName = "Women",
                    Sizes = new List<string> { "XS", "S", "M", "L", "XL" },
                    Colors = new List<string> { "Floral Blue", "Floral Pink", "Black" },
                    Brand = "Patel Premium",
                    Rating = 4.5,
                    ReviewCount = 124,
                    IsNew = true,
                    IsTrending = true,
                    IsFeatured = true,
                    DetailedDescription = "This elegant maxi dress features a beautiful floral pattern perfect for summer occasions. Made from premium breathable fabric with a comfortable fit."
                },
                new Product
                {
                    Id = 2,
                    Name = "Women's Silk Blend Top",
                    Description = "Premium silk blend top with modern design",
                    Price = 1299,
                    DiscountPrice = 999,
                    ImageUrl = "https://images.unsplash.com/photo-1564257631407-2dbd6d656b5c?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1583496661160-fb5886a0aaaa?w=800&q=80" },
                    CategorySlug = "women",
                    CategoryName = "Women",
                    Sizes = new List<string> { "S", "M", "L", "XL" },
                    Colors = new List<string> { "White", "Beige", "Navy Blue" },
                    Brand = "Zara Style",
                    Rating = 4.3,
                    ReviewCount = 89,
                    IsNew = false,
                    IsTrending = true,
                    IsFeatured = false,
                    DetailedDescription = "Luxurious silk blend top perfect for office and casual wear. Easy to maintain and comfortable all day."
                },
                new Product
                {
                    Id = 3,
                    Name = "High-Rise Skinny Jeans",
                    Description = "Comfortable stretch denim jeans",
                    Price = 1999,
                    DiscountPrice = null,
                    ImageUrl = "https://images.unsplash.com/photo-1541099649105-f69ad21f3246?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1582418702059-97ebafb35d09?w=800&q=80" },
                    CategorySlug = "women",
                    CategoryName = "Women",
                    Sizes = new List<string> { "26", "28", "30", "32", "34" },
                    Colors = new List<string> { "Dark Blue", "Light Blue", "Black" },
                    Brand = "H&M Classic",
                    Rating = 4.7,
                    ReviewCount = 203,
                    IsNew = false,
                    IsTrending = true,
                    IsFeatured = true,
                    DetailedDescription = "Classic high-rise skinny jeans with superior stretch and comfort. Perfect fit that flatters your figure."
                },
                new Product
                {
                    Id = 4,
                    Name = "Designer Handbag",
                    Description = "Elegant leather handbag with gold accents",
                    Price = 3499,
                    DiscountPrice = 2799,
                    ImageUrl = "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1590874103328-eac38a683ce7?w=800&q=80", "https://images.unsplash.com/photo-1584917865442-de89df76afd3?w=800&q=80" },
                    CategorySlug = "women",
                    CategoryName = "Women",
                    Sizes = new List<string> { "One Size" },
                    Colors = new List<string> { "Black", "Brown", "Burgundy", "Beige" },
                    Brand = "Patel Luxury",
                    Rating = 4.8,
                    ReviewCount = 156,
                    IsNew = true,
                    IsTrending = true,
                    IsFeatured = true,
                    DetailedDescription = "Premium leather handbag with multiple compartments and elegant gold hardware. Perfect for everyday luxury."
                },
                
                // Men's Products
                new Product
                {
                    Id = 5,
                    Name = "Premium Formal Shirt",
                    Description = "Classic white formal shirt for business",
                    Price = 1499,
                    DiscountPrice = null,
                    ImageUrl = "https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1621976360623-004223992275?w=800&q=80", "https://images.unsplash.com/photo-1603252109612-f4a705aea8f3?w=800&q=80" },
                    CategorySlug = "men",
                    CategoryName = "Men",
                    Sizes = new List<string> { "S", "M", "L", "XL", "XXL" },
                    Colors = new List<string> { "White", "Light Blue", "Pink" },
                    Brand = "Arrow Classic",
                    Rating = 4.4,
                    ReviewCount = 167,
                    IsNew = false,
                    IsTrending = true,
                    IsFeatured = false,
                    DetailedDescription = "Premium cotton formal shirt with wrinkle-free fabric. Perfect for office and formal occasions."
                },
                new Product
                {
                    Id = 6,
                    Name = "Slim Fit Chinos",
                    Description = "Comfortable stretch chinos for casual wear",
                    Price = 1799,
                    DiscountPrice = 1399,
                    ImageUrl = "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?w=800&q=80" },
                    CategorySlug = "men",
                    CategoryName = "Men",
                    Sizes = new List<string> { "30", "32", "34", "36", "38" },
                    Colors = new List<string> { "Khaki", "Navy", "Olive Green", "Black" },
                    Brand = "H&M Classic",
                    Rating = 4.6,
                    ReviewCount = 234,
                    IsNew = false,
                    IsTrending = true,
                    IsFeatured = true,
                    DetailedDescription = "Modern slim-fit chinos with stretch comfort. Versatile for both office and weekend wear."
                },
                new Product
                {
                    Id = 7,
                    Name = "Leather Biker Jacket",
                    Description = "Genuine leather jacket with premium finish",
                    Price = 5999,
                    DiscountPrice = 4999,
                    ImageUrl = "https://images.unsplash.com/photo-1521223890158-f9f7c3d5d504?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-155102871900167b16eac5?w=800&q=80", "https://images.unsplash.com/photo-1520975954732-35dd22299614?w=800&q=80" },
                    CategorySlug = "men",
                    CategoryName = "Men",
                    Sizes = new List<string> { "M", "L", "XL", "XXL" },
                    Colors = new List<string> { "Black", "Brown" },
                    Brand = "Patel Premium",
                    Rating = 4.9,
                    ReviewCount = 89,
                    IsNew = true,
                    IsTrending = true,
                    IsFeatured = true,
                    DetailedDescription = "Premium genuine leather biker jacket with superior craftsmanship. A timeless style statement."
                },
                new Product
                {
                    Id = 8,
                    Name = "Casual Polo T-Shirt",
                    Description = "Comfortable cotton polo for everyday wear",
                    Price = 899,
                    DiscountPrice = 699,
                    ImageUrl = "https://images.unsplash.com/photo-1586790170083-2f9ceadc732d?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=800&q=80" },
                    CategorySlug = "men",
                    CategoryName = "Men",
                    Sizes = new List<string> { "S", "M", "L", "XL", "XXL" },
                    Colors = new List<string> { "Navy", "White", "Maroon", "Olive" },
                    Brand = "Zara Style",
                    Rating = 4.2,
                    ReviewCount = 312,
                    IsNew = false,
                    IsTrending = false,
                    IsFeatured = false,
                    DetailedDescription = "Classic fit polo t-shirt in soft cotton pique fabric. Perfect for casual outings and weekend wear."
                },
                
                // Kids Products
                new Product
                {
                    Id = 9,
                    Name = "Kids Graphic T-Shirt Set",
                    Description = "Fun graphic tees for kids (Pack of 3)",
                    Price = 999,
                    DiscountPrice = 799,
                    ImageUrl = "https://images.unsplash.com/photo-1519238263530-99bdd11df2ea?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1622290291468-a28f7a7dc6a8?w=800&q=80" },
                    CategorySlug = "kids",
                    CategoryName = "Kids",
                    Sizes = new List<string> { "2-3Y", "4-5Y", "6-7Y", "8-9Y", "10-11Y" },
                    Colors = new List<string> { "Multi Color Pack" },
                    Brand = "H&M Kids",
                    Rating = 4.5,
                    ReviewCount = 198,
                    IsNew = false,
                    IsTrending = true,
                    IsFeatured = false,
                    DetailedDescription = "Soft cotton t-shirts with fun graphics. Perfect for everyday play and casual outings."
                },
                new Product
                {
                    Id = 10,
                    Name = "Kids Denim Jacket",
                    Description = "Stylish denim jacket for kids",
                    Price = 1299,
                    DiscountPrice = null,
                    ImageUrl = "https://images.unsplash.com/photo-1596870230751-ebdfce98ec42?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1519457431-44ccd64a579b?w=800&q=80" },
                    CategorySlug = "kids",
                    CategoryName = "Kids",
                    Sizes = new List<string> { "4-5Y", "6-7Y", "8-9Y", "10-11Y" },
                    Colors = new List<string> { "Light Blue", "Dark Blue" },
                    Brand = "Zara Kids",
                    Rating = 4.7,
                    ReviewCount = 145,
                    IsNew = true,
                    IsTrending = true,
                    IsFeatured = false,
                    DetailedDescription = "Classic denim jacket perfect for layering. Durable and stylish for active kids."
                },
                // Sports Products
                new Product
                {
                    Id = 11,
                    Name = "Performance Running Shoes",
                    Description = "Lightweight running shoes with cushioned sole",
                    Price = 2999,
                    DiscountPrice = 2499,
                    ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1460353581641-37baddab0fa2?w=800&q=80", "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=800&q=80" },
                    CategorySlug = "sports",
                    CategoryName = "Sports",
                    Sizes = new List<string> { "7", "8", "9", "10", "11", "12" },
                    Colors = new List<string> { "Black/White", "Navy/Orange", "Grey/Red" },
                    Brand = "Nike Style",
                    Rating = 4.8,
                    ReviewCount = 456,
                    IsNew = true,
                    IsTrending = true,
                    IsFeatured = true,
                    DetailedDescription = "High-performance running shoes with advanced cushioning technology. Perfect for marathon training and daily runs."
                },
                new Product
                {
                    Id = 12,
                    Name = "Athletic Gym T-Shirt",
                    Description = "Moisture-wicking sports tee",
                    Price = 799,
                    DiscountPrice = 599,
                    ImageUrl = "https://images.unsplash.com/photo-1614251055353-370d7e6a4c4f?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=800&q=80" },
                    CategorySlug = "sports",
                    CategoryName = "Sports",
                    Sizes = new List<string> { "S", "M", "L", "XL", "XXL" },
                    Colors = new List<string> { "Black", "Navy", "Grey", "Red" },
                    Brand = "Adidas Style",
                    Rating = 4.4,
                    ReviewCount = 289,
                    IsNew = false,
                    IsTrending = true,
                    IsFeatured = false,
                    DetailedDescription = "Quick-dry gym t-shirt with advanced moisture management. Lightweight and breathable for intense workouts."
                },
                new Product
                {
                    Id = 13,
                    Name = "High-Waist Yoga Pants",
                    Description = "Premium yoga leggings with compression",
                    Price = 1499,
                    DiscountPrice = null,
                    ImageUrl = "https://images.unsplash.com/photo-1506629082955-511b1aa562c8?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1518310952931-b1de897abd40?w=800&q=80" },
                    CategorySlug = "sports",
                    CategoryName = "Sports",
                    Sizes = new List<string> { "XS", "S", "M", "L", "XL" },
                    Colors = new List<string> { "Black", "Navy", "Purple", "Teal" },
                    Brand = "Lululemon Style",
                    Rating = 4.9,
                    ReviewCount = 567,
                    IsNew = false,
                    IsTrending = true,
                    IsFeatured = true,
                    DetailedDescription = "Premium compression yoga pants with four-way stretch. Perfect for yoga, pilates, and fitness training."
                },
                new Product
                {
                    Id = 14,
                    Name = "Sports Backpack",
                    Description = "Durable gym backpack with laptop compartment",
                    Price = 1999,
                    DiscountPrice = 1599,
                    ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=800&q=80",
                    AdditionalImages = new List<string> { "https://images.unsplash.com/photo-1577733966973-d680bffd2e80?w=800&q=80" },
                    CategorySlug = "sports",
                    CategoryName = "Sports",
                    Sizes = new List<string> { "One Size" },
                    Colors = new List<string> { "Black", "Navy", "Grey", "Olive" },
                    Brand = "Nike Style",
                    Rating = 4.6,
                    ReviewCount = 234,
                    IsNew = true,
                    IsTrending = false,
                    IsFeatured = false,
                    DetailedDescription = "Versatile sports backpack with multiple compartments. Water-resistant and perfect for gym and travel."
                }
            };
        }

        public List<Category> GetAllCategories() => _categories;
        
        public List<Product> GetAllProducts() => _products;
        
        public Product? GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id);
        
        public List<Product> GetProductsByCategory(string categorySlug) =>
            _products.Where(p => p.CategorySlug.Equals(categorySlug, StringComparison.OrdinalIgnoreCase)).ToList();
        
        public List<Product> GetTrendingProducts(int count = 8) =>
            _products.Where(p => p.IsTrending).Take(count).ToList();
        
        public List<Product> GetFeaturedProducts(int count = 4) =>
            _products.Where(p => p.IsFeatured).Take(count).ToList();
        
        public List<Product> GetRelatedProducts(int productId, int count = 4)
        {
            var product = GetProductById(productId);
            if (product == null) return new List<Product>();
            
            return _products
                .Where(p => p.Id != productId && p.CategorySlug == product.CategorySlug)
                .Take(count)
                .ToList();
        }

        public List<Product> FilterAndSortProducts(
            List<Product> products,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            List<string>? sizes = null,
            List<string>? colors = null,
            List<string>? brands = null,
            string sortBy = "newest")
        {
            var filtered = products.AsEnumerable();

            // Apply filters
            if (minPrice.HasValue)
                filtered = filtered.Where(p => (p.DiscountPrice ?? p.Price) >= minPrice.Value);
            
            if (maxPrice.HasValue)
                filtered = filtered.Where(p => (p.DiscountPrice ?? p.Price) <= maxPrice.Value);
            
            if (sizes != null && sizes.Any())
                filtered = filtered.Where(p => p.Sizes.Any(s => sizes.Contains(s)));
            
            if (colors != null && colors.Any())
                filtered = filtered.Where(p => p.Colors.Any(c => colors.Contains(c)));
            
            if (brands != null && brands.Any())
                filtered = filtered.Where(p => brands.Contains(p.Brand));

            // Apply sorting
            filtered = sortBy.ToLower() switch
            {
                "price-low" => filtered.OrderBy(p => p.DiscountPrice ?? p.Price),
                "price-high" => filtered.OrderByDescending(p => p.DiscountPrice ?? p.Price),
                "popular" => filtered.OrderByDescending(p => p.ReviewCount),
                "rating" => filtered.OrderByDescending(p => p.Rating),
                _ => filtered.OrderByDescending(p => p.IsNew).ThenByDescending(p => p.Id)
            };

            return filtered.ToList();
        }

        public List<string> GetAvailableSizes() =>
            _products.SelectMany(p => p.Sizes).Distinct().OrderBy(s => s).ToList();
        
        public List<string> GetAvailableColors() =>
            _products.SelectMany(p => p.Colors).Distinct().OrderBy(c => c).ToList();
        
        public List<string> GetAvailableBrands() =>
            _products.Select(p => p.Brand).Distinct().OrderBy(b => b).ToList();
    }
}

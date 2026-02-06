using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PatelFashionHub.Models;
using PatelFashionHub.Models.ViewModels;
using PatelFashionHub.Services;

namespace PatelFashionHub.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IProductService _productService;

    public HomeController(ILogger<HomeController> logger, IProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }

    public IActionResult Index()
    {
        var viewModel = new HomeViewModel
        {
            Categories = _productService.GetAllCategories(),
            TrendingProducts = _productService.GetTrendingProducts(8),
            FeaturedProducts = _productService.GetFeaturedProducts(4)
        };
        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

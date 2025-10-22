using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiTiendaMVC.Models; // <-- ¡Asegúrate de que esto coincida!

namespace MiTiendaMVC; // <-- Este es el namespace de tu proyecto

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var products = new List<Product>
        {
            new Product 
            { 
                Id = 1, 
                Name = "SSD 1TB (El que compraste)", 
                Price = 37000m, 
                ImageUrl = "https://i.imgur.com/example.png"
            },
            new Product 
            { 
                Id = 2, 
                Name = "Fuente BeQuiet! 850W", 
                Price = 85000m, 
                ImageUrl = "https://i.imgur.com/example.png" 
            },
            new Product 
            { 
                Id = 3, 
                Name = "Cable Cat 7 - 15m", 
                Price = 8000m, 
                ImageUrl = "https://i.imgur.com/example.png" 
            }
        };

        return View(products);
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
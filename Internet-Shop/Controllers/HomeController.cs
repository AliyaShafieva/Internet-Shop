using Internet_Shop.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Internet_Shop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<Product> products = new List<Product>()
            {
                new Product(1, "Valve", "Steam Deck", 69999, "Описание", "Игровая консоль", "Изображение" ),
                new Product(2, "Sony", "PlayStation 5 Slim", 58299, "Описание", "Игровая консоль", "Изображение" ),
                new Product(3, "Nintendo", "Nintendo Switch OLED", 31999, "Описание", "Игровая консоль", "Изображение" ),
                new Product(4, "Microsoft", "Xbox Series X Digital Edition", 63999, "Описание", "Игровая консоль", "Изображение" ),
                new Product(5, "Nintendo", "Nintendo Switch Lite", 19899, "Описание", "Игровая консоль", "Изображение" ),
                new Product(6, "Sony", "Sony PlayStation DualSense", 7499, "Описание", "Контроллеры и геймпады", "Изображение" ),
                new Product(7, "Microsoft", "Microsoft Xbox Wireless Controller", 5299, "Описание", "Контроллеры и геймпады", "Изображение" ),
                new Product(8, "ARDOR GAMING", "ARDOR GAMING Wrath", 2750, "Описание", "Контроллеры и геймпады", "Изображение" ),
                new Product(9, "8BitDo", "8BitDo Ultimate 2C", 2499, "Описание", "Контроллеры и геймпады", "Изображение" ),
                new Product(10, "Sony", "Sony PlayStation DualSense Edge", 21999, "Описание", "Контроллеры и геймпады", "Изображение" ),
                new Product(11, "Meta", "Meta Quest 3", 58999, "Описание", "Виртуальная реальность", "Изображение" ),
                new Product(12, "TFN", "TFN VR SONIC", 2899, "Описание", "Виртуальная реальность", "Изображение" ),
                new Product(13, "Sony", "PlayStation VR 2", 49999, "Описание", "Виртуальная реальность", "Изображение" ),
                new Product(14, "Pico", "VR Pico 4 Ultra KOR", 59999, "Описание", "Виртуальная реальность", "Изображение" ),
                new Product(15, "HIPER", "HIPER VR MAX", 6099, "Описание", "Виртуальная реальность", "Изображение" )

        };


            return View(products);
        }

        public IActionResult Details(int id)
        {
            return View(model: id);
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

        public IActionResult Test()
        {
            //return "h1>Шафиева";
            return Content("<h1>Шафиева</h1>", "text/html");

        }

    }
}

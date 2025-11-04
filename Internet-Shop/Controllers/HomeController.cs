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
                new Product(1, "Valve", "Steam Deck", 69999, "Портативная игровая консоль Steam Deck 512 ГБ [7.4, OLED, 1280 х 800, Touchscreen, Bluetooth, Wi-Fi, черный]", "Игровая консоль", "/images/1.jpg.webp" ),
                new Product(2, "Sony", "PlayStation 5 Slim", 58299, "Игровая консоль PlayStation 5 Slim [1000 ГБ, с дисководом, Bluetooth 5.1, Wi-Fi 6 (802.11ax), HDMI 2.1, до 3840х2160]", "Игровая консоль", "/images/2.jpg.webp" ),
                new Product(3, "Nintendo", "Switch OLED", 31999, "Игровая консоль Nintendo Switch OLED белый [64 ГБ, экран 7, OLED, 1280x720, Bluetooth 4.1, Wi-Fi 5 (802.11ac)]", "Игровая консоль", "/images/3.jpg.webp" ),
                new Product(4, "Microsoft", "Xbox Series X Digital Edition", 63999, "Игровая консоль Xbox Series X Digital Edition [1000 ГБ, Wi-Fi 5 (802.11ac), HDMI 2.1, до 4K UltraHD, 3840x2160]", "Игровая консоль", "/images/4.jpg.webp" ),
                new Product(5, "Nintendo", "Switch Lite", 19899, "Портативная игровая консоль Nintendo Switch Lite бирюзовый [32 ГБ, экран 5.5, IPS, 1280x720, Bluetooth 4.1, Wi-Fi 802.11 a/b/g/n/ac]", "Игровая консоль", "/images/5.jpg.webp" ),
                new Product(6, "Sony", "PlayStation DualSense", 7499, "Описание", "Контроллеры и геймпады", "/images/6.jpg.webp" ),
                new Product(7, "Microsoft", "Xbox Wireless Controller", 5299, "Описание", "Контроллеры и геймпады", "/images/7.jpg.webp" ),
                new Product(8, "ARDOR GAMING", "Wrath", 2750, "Описание", "Контроллеры и геймпады", "/images/8.jpg.webp" ),
                new Product(9, "8BitDo", "Ultimate 2C", 2499, "Описание", "Контроллеры и геймпады", "/images/9.jpg.webp" ),
                new Product(10, "Sony", "PlayStation DualSense Edge", 21999, "Описание", "Контроллеры и геймпады", "/images/10.jpg.webp" ),
                new Product(11, "Meta", "Quest 3", 58999, "Описание", "Виртуальная реальность", "/images/11.jpg.webp" ),
                new Product(12, "TFN", "VR SONIC", 2899, "Описание", "Виртуальная реальность", "/images/12.jpg.webp" ),
                new Product(13, "Sony", "PlayStation VR 2", 49999, "Описание", "Виртуальная реальность", "/images/13.jpg.webp" ),
                new Product(14, "Pico", "VR 4 Ultra KOR", 59999, "Описание", "Виртуальная реальность", "/images/14.jpg.webp" ),
                new Product(15, "HIPER", "VR MAX", 6099, "Описание", "Виртуальная реальность", "/images/15.jpg.webp" )

            };


            return View(products);
        }

        public IActionResult Details(int id)
        {
            List<Product> products = new List<Product>()
            {
                new Product(1, "Valve", "Steam Deck", 69999, "Портативная игровая консоль Steam Deck 512 ГБ [7.4, OLED, 1280 х 800, Touchscreen, Bluetooth, Wi-Fi, черный]", "Игровая консоль", "/images/1.jpg.webp" ),
                new Product(2, "Sony", "PlayStation 5 Slim", 58299, "Игровая консоль PlayStation 5 Slim [1000 ГБ, с дисководом, Bluetooth 5.1, Wi-Fi 6 (802.11ax), HDMI 2.1, до 3840х2160]", "Игровая консоль", "/images/2.jpg.webp" ),
                new Product(3, "Nintendo", "Switch OLED", 31999, "Игровая консоль Nintendo Switch OLED белый [64 ГБ, экран 7, OLED, 1280x720, Bluetooth 4.1, Wi-Fi 5 (802.11ac)]", "Игровая консоль", "/images/3.jpg.webp" ),
                new Product(4, "Microsoft", "Xbox Series X Digital Edition", 63999, "Игровая консоль Xbox Series X Digital Edition [1000 ГБ, Wi-Fi 5 (802.11ac), HDMI 2.1, до 4K UltraHD, 3840x2160]", "Игровая консоль", "/images/4.jpg.webp" ),
                new Product(5, "Nintendo", "Switch Lite", 19899, "Портативная игровая консоль Nintendo Switch Lite бирюзовый [32 ГБ, экран 5.5, IPS, 1280x720, Bluetooth 4.1, Wi-Fi 802.11 a/b/g/n/ac]", "Игровая консоль", "/images/5.jpg.webp" ),
                new Product(6, "Sony", "PlayStation DualSense", 7499, "Описание", "Контроллеры и геймпады", "/images/6.jpg.webp" ),
                new Product(7, "Microsoft", "Xbox Wireless Controller", 5299, "Описание", "Контроллеры и геймпады", "/images/7.jpg.webp" ),
                new Product(8, "ARDOR GAMING", "Wrath", 2750, "Описание", "Контроллеры и геймпады", "/images/8.jpg.webp" ),
                new Product(9, "8BitDo", "Ultimate 2C", 2499, "Описание", "Контроллеры и геймпады", "/images/9.jpg.webp" ),
                new Product(10, "Sony", "PlayStation DualSense Edge", 21999, "Описание", "Контроллеры и геймпады", "/images/10.jpg.webp" ),
                new Product(11, "Meta", "Quest 3", 58999, "Описание", "Виртуальная реальность", "/images/11.jpg.webp" ),
                new Product(12, "TFN", "VR SONIC", 2899, "Описание", "Виртуальная реальность", "/images/12.jpg.webp" ),
                new Product(13, "Sony", "PlayStation VR 2", 49999, "Описание", "Виртуальная реальность", "/images/13.jpg.webp" ),
                new Product(14, "Pico", "VR 4 Ultra KOR", 59999, "Описание", "Виртуальная реальность", "/images/14.jpg.webp" ),
                new Product(15, "HIPER", "VR MAX", 6099, "Описание", "Виртуальная реальность", "/images/15.jpg.webp" )

            };

            // Находим продукт по идентификатору.
            var product = products.SingleOrDefault(p => p.Id == id);

            // Если продукт не найден
            if (product == null)
            {
                return NotFound(); // Возвращаем 404
            }

            return View(product); // Возвращаем найденный продукт для отображения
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

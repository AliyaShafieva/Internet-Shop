using Internet_Shop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Shop.Controllers
{
    public class CartController : Controller
    {
        private readonly ProductRepository _repository;

        public CartController(InternetShopContext context)
        {
            _repository = new ProductRepository(context);
        }

        public IActionResult Index()
        {
            var e = HttpContext.Session.Get<Cart>("cart")?? new();
            
            return View(e);
        }

        public IActionResult Add(int id)
        {
            // Получаем текущую корзину из сессии или создаем новую, если её нет
            Cart cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();

            var product = _repository.GetById(id);
            if (product != null) // Проверяем, что продукт существует
            {
                cart.Add(product);
                // Обновляем корзину в сессии
                HttpContext.Session.Set<Cart>("cart", cart);
            }
            // Можно перенаправить на ту же страницу или на страницу корзины
            return RedirectToAction("Index", "Cart");

        }
    }
}

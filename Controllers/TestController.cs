using Microsoft.AspNetCore.Mvc;

namespace JewelryWorkshop_APS.Controllers
{
    public class TestController : Controller
    {
        // GET: /Test/Index
        [HttpGet]
        public IActionResult Index()
        {
            // Возвращаем представление, а не текст
            return View();
        }

        // GET: /Test/Checkout
        [HttpGet]
        public IActionResult Checkout()
        {
            return Content("Страница оформления заказа (GET). Если вы видите это сообщение - GET работает!", "text/plain");
        }

        // POST: /Test/Checkout
        [HttpPost]
        public IActionResult Checkout(string deliveryMethod, string paymentMethod)
        {
            return Content($"POST работает! Способ доставки: {deliveryMethod}, Способ оплаты: {paymentMethod}", "text/plain");
        }
    }
}
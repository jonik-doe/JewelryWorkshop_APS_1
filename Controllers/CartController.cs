using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Data;
using JewelryWorkshop_APS.Models;
using Microsoft.AspNetCore.Http;

namespace JewelryWorkshop_APS.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Cart/Index
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.Carts
                .Include(c => c.Product)
                    .ThenInclude(p => p.Images)
                .Where(c => c.UserId == userId.Value)
                .ToListAsync();

            decimal total = cartItems.Sum(c => c.Product.Price * c.Quantity);

            ViewBag.Total = total;
            return View(cartItems);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Для добавления в корзину необходимо войти в систему";
                return RedirectToAction("Login", "Account");
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                TempData["Error"] = "Товар не найден";
                return RedirectToAction("Catalog", "Products");
            }

            if (quantity > product.StockQuantity)
            {
                TempData["Error"] = $"Недостаточно товара на складе. Доступно: {product.StockQuantity} шт.";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId.Value && c.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new Cart
                {
                    UserId = userId.Value,
                    ProductId = productId,
                    Quantity = quantity
                };
                _context.Carts.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Товар добавлен в корзину";
            return RedirectToAction("Index");
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, int quantity)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItem = await _context.Carts
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId.Value);

            if (cartItem == null)
            {
                return NotFound();
            }

            if (quantity <= 0)
            {
                _context.Carts.Remove(cartItem);
            }
            else if (quantity > cartItem.Product.StockQuantity)
            {
                TempData["Error"] = $"Недостаточно товара на складе. Доступно: {cartItem.Product.StockQuantity} шт.";
                return RedirectToAction("Index");
            }
            else
            {
                cartItem.Quantity = quantity;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId.Value);

            if (cartItem != null)
            {
                _context.Carts.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // GET: /Cart/Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId.Value)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Корзина пуста";
                return RedirectToAction("Index");
            }

            ViewBag.Total = cartItems.Sum(c => c.Product.Price * c.Quantity);
            return View();
        }

        // POST: /Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string deliveryMethod, string paymentMethod)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Получаем ID способа доставки
            var delivery = await _context.DeliveryMethods
                .FirstOrDefaultAsync(d => d.Name == deliveryMethod);
            if (delivery == null)
            {
                TempData["Error"] = $"Способ доставки \"{deliveryMethod}\" не найден";
                return RedirectToAction("Index");
            }

            // Получаем ID способа оплаты
            var payment = await _context.PaymentMethods
                .FirstOrDefaultAsync(p => p.Name == paymentMethod);
            if (payment == null)
            {
                TempData["Error"] = $"Способ оплаты \"{paymentMethod}\" не найден";
                return RedirectToAction("Index");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var cartItems = await _context.Carts
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId.Value)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["Error"] = "Корзина пуста";
                    return RedirectToAction("Index");
                }

                // Проверка остатков
                foreach (var item in cartItems)
                {
                    if (item.Quantity > item.Product.StockQuantity)
                    {
                        TempData["Error"] = $"Товар \"{item.Product.Name}\" доступен в количестве {item.Product.StockQuantity} шт.";
                        return RedirectToAction("Index");
                    }
                }

                // Генерация номера заказа
                var orderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{userId.Value}";

                // Создание заказа
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    StatusId = 1,
                    DeliveryMethodId = delivery.Id,
                    PaymentMethodId = payment.Id,
                    UserId = userId.Value,
                    CreatedDate = DateTime.Now,
                    TotalAmount = cartItems.Sum(c => c.Product.Price * c.Quantity)
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Создание записей в СоставЗаказа
                foreach (var item in cartItems)
                {
                    var check = new Check
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        PriceAtMoment = item.Product.Price
                    };
                    _context.Checks.Add(check);

                    // Обновляем остаток товара
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                        if (product.StockQuantity == 0)
                        {
                            product.Availability = "нет в наличии";
                        }
                        _context.Products.Update(product);
                    }
                }

                // Очищаем корзину
                _context.Carts.RemoveRange(cartItems);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = $"Заказ #{orderNumber} успешно оформлен!";
                return RedirectToAction("MyOrders", "Account");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                TempData["Error"] = $"Ошибка при оформлении заказа: {innerMessage}";
                return RedirectToAction("Index");
            }
        }
    }
}
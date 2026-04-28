using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Data;
using JewelryWorkshop_APS.Models;
using Microsoft.AspNetCore.Http;

namespace JewelryWorkshop_APS.Controllers
{
    public class WishlistController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WishlistController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Wishlist/Index
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var wishlistItems = await _context.Wishlists
                .Include(w => w.Product)
                    .ThenInclude(p => p.Images)
                .Where(w => w.UserId == userId.Value)
                .ToListAsync();

            return View(wishlistItems);
        }

        // POST: /Wishlist/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Для добавления в избранное необходимо войти в систему";
                return RedirectToAction("Login", "Account");
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                TempData["Error"] = "Товар не найден";
                return RedirectToAction("Catalog", "Products");
            }

            var existing = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId.Value && w.ProductId == productId);

            if (existing != null)
            {
                TempData["Error"] = "Товар уже в избранном";
                return RedirectToAction("Index");
            }

            var wishlistItem = new Wishlist
            {
                UserId = userId.Value,
                ProductId = productId,
                AddedDate = DateTime.Now
            };

            _context.Wishlists.Add(wishlistItem);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Товар добавлен в избранное";
            return RedirectToAction("Index");
        }

        // POST: /Wishlist/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var wishlistItem = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId.Value);

            if (wishlistItem != null)
            {
                _context.Wishlists.Remove(wishlistItem);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Товар удален из избранного";
            }

            return RedirectToAction("Index");
        }

        // POST: /Wishlist/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int wishlistId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                TempData["Error"] = "Товар не найден";
                return RedirectToAction("Index");
            }

            if (product.StockQuantity <= 0)
            {
                TempData["Error"] = "Товара нет в наличии";
                return RedirectToAction("Index");
            }

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId.Value && c.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += 1;
            }
            else
            {
                cartItem = new Cart
                {
                    UserId = userId.Value,
                    ProductId = productId,
                    Quantity = 1
                };
                _context.Carts.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Товар добавлен в корзину";
            return RedirectToAction("Index");
        }
    }
}
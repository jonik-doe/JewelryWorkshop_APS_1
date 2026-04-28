using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Data;
using JewelryWorkshop_APS.Models;
using Microsoft.AspNetCore.Http;

namespace JewelryWorkshop_APS.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Products/Catalog
        public async Task<IActionResult> Catalog(string? search, int? categoryId, int? manufacturerId, string? sort, int? tagId)
        {
            var query = _context.Products
                .Include(p => p.UnitOfMeasure)
                .Include(p => p.Manufacturer)
                .Include(p => p.Images)
                .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                .Where(p => p.IsVisible == true)
                .AsQueryable();

            // Поиск по названию или артикулу
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Article.Contains(search));
            }

            // Фильтрация по производителю
            if (manufacturerId.HasValue)
            {
                query = query.Where(p => p.ManufacturerId == manufacturerId.Value);
            }

            // Фильтрация по тегу
            if (tagId.HasValue)
            {
                query = query.Where(p => p.ProductTags.Any(pt => pt.TagId == tagId.Value));
            }

            // Сортировка
            sort = sort ?? "new";
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                "stock_asc" => query.OrderBy(p => p.StockQuantity),
                _ => query.OrderByDescending(p => p.CreatedDate)
            };

            var products = await query.ToListAsync();

            // Данные для фильтров
            ViewBag.Manufacturers = await _context.Manufacturers.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();

            ViewBag.CurrentSearch = search;
            ViewBag.CurrentManufacturer = manufacturerId;
            ViewBag.CurrentTag = tagId;
            ViewBag.CurrentSort = sort;

            return View(products);
        }

        // GET: /Products/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.UnitOfMeasure)
                .Include(p => p.Manufacturer)
                .Include(p => p.Images)
                .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                .Include(p => p.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // Только одобренные отзывы
            var approvedReviews = product.Reviews?.Where(r => r.Status?.Name == "одобрен").ToList();
            ViewBag.Reviews = approvedReviews;

            // Проверка, находится ли товар в избранном у текущего пользователя
            var userId = HttpContext.Session.GetInt32("UserId");
            bool isInWishlist = false;
            if (userId.HasValue)
            {
                isInWishlist = await _context.Wishlists.AnyAsync(w => w.UserId == userId.Value && w.ProductId == id);
            }
            ViewBag.IsInWishlist = isInWishlist;

            return View(product);
        }

        // POST: /Products/AddReview
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int productId, int rating, string? comment)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Для добавления отзыва необходимо войти в систему";
                return RedirectToAction("Login", "Account");
            }

            // Получаем статус "на модерации"
            var reviewStatus = await _context.ReviewStatuses.FirstOrDefaultAsync(s => s.Name == "на модерации");

            var review = new Review
            {
                ProductId = productId,
                UserId = userId.Value,
                Rating = rating,
                Comment = comment,
                StatusId = reviewStatus?.Id ?? 1,
                CreatedDate = DateTime.Now
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ваш отзыв отправлен на модерацию";
            return RedirectToAction("Details", new { id = productId });
        }
    }
}
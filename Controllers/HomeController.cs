using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Data;
using JewelryWorkshop_APS.Models;

namespace JewelryWorkshop_APS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Home/Index
        public async Task<IActionResult> Index()
        {
            var popularProducts = await _context.Products
                .Include(p => p.UnitOfMeasure)
                .Include(p => p.Manufacturer)
                .Include(p => p.Images)  // <-- ДОБАВЬ ЭТУ СТРОКУ
                .Where(p => p.IsVisible == true && p.StockQuantity > 0)
                .OrderByDescending(p => p.Id)
                .Take(8)
                .ToListAsync();

            return View(popularProducts);
        }

        // GET: /Home/About
        public IActionResult About()
        {
            return View();
        }

        // GET: /Home/Contacts
        public IActionResult Contacts()
        {
            return View();
        }

        // GET: /Home/Error
        public IActionResult Error()
        {
            return View();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Data;
using JewelryWorkshop_APS.Models;

namespace JewelryWorkshop_APS.Controllers
{
    public class PromotionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PromotionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Promotions/Index
        public async Task<IActionResult> Index()
        {
            var activePromotions = await _context.Promotions
                .Where(p => p.IsActive == true && p.StartDate <= DateTime.Now && p.EndDate >= DateTime.Now)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();

            var upcomingPromotions = await _context.Promotions
                .Where(p => p.IsActive == true && p.StartDate > DateTime.Now)
                .OrderBy(p => p.StartDate)
                .ToListAsync();

            ViewBag.Upcoming = upcomingPromotions;
            return View(activePromotions);
        }
    }
}
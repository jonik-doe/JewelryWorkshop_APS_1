using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Data;
using JewelryWorkshop_APS.Models;
using Microsoft.AspNetCore.Http;

namespace JewelryWorkshop_APS.Controllers
{
    public class SupportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SupportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Support/Index
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Support/Send
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string name, string email, string subject, string message)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            var supportMessage = new Support
            {
                Subject = subject,
                Message = message,
                CreatedDate = DateTime.Now,
                StatusId = 1 // "новая"
            };

            if (userId.HasValue)
            {
                // Авторизованный пользователь
                supportMessage.UserId = userId.Value;
                supportMessage.Name = null;
                supportMessage.Email = null;
            }
            else
            {
                // Гость
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
                {
                    TempData["Error"] = "Для отправки сообщения как гость укажите имя и email";
                    return RedirectToAction("Index");
                }
                supportMessage.Name = name;
                supportMessage.Email = email;
            }

            _context.Supports.Add(supportMessage);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ваше сообщение отправлено! Мы свяжемся с вами в ближайшее время.";
            return RedirectToAction("Index");
        }
    }
}
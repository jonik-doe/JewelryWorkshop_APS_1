using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryWorkshop_APS.Data;
using JewelryWorkshop_APS.Models;
using JewelryWorkshop_APS.Models.ViewModels;
using Microsoft.AspNetCore.Http;

namespace JewelryWorkshop_APS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =============================================
        // АВТОРИЗАЦИЯ И РЕГИСТРАЦИЯ
        // =============================================

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .Include(u => u.Status)
                    .FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);

                if (user != null && user.Status?.Name == "активен")
                {
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("UserName", user.FullName);
                    HttpContext.Session.SetString("UserEmail", user.Email);
                    HttpContext.Session.SetInt32("UserRoleId", user.RoleId);
                    HttpContext.Session.SetString("UserRole", user.Role?.Name ?? "guest");

                    TempData["Success"] = $"Добро пожаловать, {user.FullName}!";
                    return RedirectToLocal(returnUrl);
                }
                else if (user != null && user.Status?.Name != "активен")
                {
                    ModelState.AddModelError("", "Ваш аккаунт заблокирован. Обратитесь к администратору.");
                }
                else
                {
                    ModelState.AddModelError("", "Неверный email или пароль.");
                }
            }
            return View(model);
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Пользователь с таким email уже существует.");
                    return View(model);
                }

                var activeStatus = await _context.UserStatuses.FirstOrDefaultAsync(s => s.Name == "активен");
                if (activeStatus == null)
                {
                    _context.UserStatuses.Add(new UserStatus { Name = "активен" });
                    _context.UserStatuses.Add(new UserStatus { Name = "заблокирован" });
                    await _context.SaveChangesAsync();
                    activeStatus = await _context.UserStatuses.FirstOrDefaultAsync(s => s.Name == "активен");
                }

                var clientRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "клиент");
                if (clientRole == null)
                {
                    _context.Roles.Add(new Role { Name = "клиент" });
                    await _context.SaveChangesAsync();
                    clientRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "клиент");
                }

                var user = new User
                {
                    FullName = model.FullName,
                    Phone = model.Phone,
                    Email = model.Email,
                    Password = model.Password,
                    RegistrationDate = DateTime.Now,
                    StatusId = activeStatus?.Id ?? 1,
                    RoleId = clientRole?.Id ?? 2,
                    Discount = 0
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetInt32("UserRoleId", user.RoleId);

                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == user.RoleId);
                HttpContext.Session.SetString("UserRole", role?.Name ?? "клиент");

                TempData["Success"] = "Регистрация прошла успешно!";
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        // GET: /Account/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Вы вышли из аккаунта.";
            return RedirectToAction("Index", "Home");
        }

        // =============================================
        // ЛИЧНЫЙ КАБИНЕТ
        // =============================================

        // GET: /Account/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user);
        }

        // POST: /Account/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(User model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            user.FullName = model.FullName;
            user.Phone = model.Phone;
            user.Email = model.Email;

            if (!string.IsNullOrEmpty(model.Password))
            {
                user.Password = model.Password;
            }

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserEmail", user.Email);

            TempData["Success"] = "Данные успешно обновлены";
            return RedirectToAction("Profile");
        }

        // GET: /Account/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // POST: /Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                var user = await _context.Users.FindAsync(userId.Value);
                if (user != null && user.Password == model.CurrentPassword)
                {
                    user.Password = model.NewPassword;
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Пароль успешно изменен!";
                    return RedirectToAction("Profile");
                }
                else
                {
                    ModelState.AddModelError("CurrentPassword", "Текущий пароль введен неверно");
                }
            }
            return View(model);
        }

        // =============================================
        // МОИ ЗАКАЗЫ
        // =============================================

        // GET: /Account/MyOrders
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = await _context.Orders
                .Include(o => o.Status)
                .Where(o => o.UserId == userId.Value)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: /Account/OrderDetails/{id}
        [HttpGet]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _context.Orders
                .Include(o => o.Status)
                .Include(o => o.DeliveryMethod)
                .Include(o => o.PaymentMethod)
                .Include(o => o.User)                    // <-- ДОБАВИТЬ
                .Include(o => o.Checks)
                    .ThenInclude(c => c.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId.Value);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // =============================================
        // МОИ ОБРАЩЕНИЯ
        // =============================================

        // GET: /Account/MySupports
        [HttpGet]
        public async Task<IActionResult> MySupports()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var supports = await _context.Supports
                .Include(s => s.Status)
                .Where(s => s.UserId == userId.Value)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();

            return View(supports);
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/CancelOrder/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId.Value);

            if (order == null)
            {
                TempData["Error"] = "Заказ не найден";
                return RedirectToAction("MyOrders");
            }

            // Проверяем, можно ли отменить заказ (только если статус "новый" или "обрабатывается")
            if (order.StatusId != 1 && order.StatusId != 2)
            {
                TempData["Error"] = "Этот заказ нельзя отменить. Только заказы со статусом 'новый' или 'обрабатывается' можно отменить.";
                return RedirectToAction("OrderDetails", new { id = id });
            }

            // Находим ID статуса "отменен"
            var cancelledStatus = await _context.OrderStatuses.FirstOrDefaultAsync(s => s.Name == "отменен");
            if (cancelledStatus != null)
            {
                order.StatusId = cancelledStatus.Id;
                order.CompletionDate = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Заказ успешно отменен";
            }
            else
            {
                TempData["Error"] = "Не удалось найти статус 'отменен'";
            }

            return RedirectToAction("OrderDetails", new { id = id });
        }
    }
}
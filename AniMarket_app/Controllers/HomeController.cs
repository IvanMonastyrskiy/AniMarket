using AniMarket_app.Data;
using AniMarket_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using FuzzySharp;
using System.Security.Claims;
using System.Xml.Linq;
using Microsoft.AspNetCore.Authorization;

namespace AniMarket_app.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index(int? minPrice, int? maxPrice, bool sort)
        {
            var products = _context.Products.AsQueryable();
            var info = products.ToList();
            return View(info);
        }
        [HttpPost]
        public IActionResult actionResult(string sortOrder)
        {
            var products = _context.Products.AsQueryable();

            products = sortOrder switch
            {
                "price_asc" => products.OrderBy(p => p.Price),
                "price_desc" => products.OrderByDescending(p => p.Price),
                _ => products.OrderBy(p => p.Id)
            };

            return View("Index", products.ToList());
        }
        [HttpPost]
        public IActionResult orderByAnime(string anime) 
        {
            var products = _context.Products.AsQueryable();
            products = products.Include(p => p.Category).Where(c => c.Category.Name == anime);
            return View("Index", products.ToList());
        }
        [HttpPost]
        public IActionResult orderByCharacterName()
        {
            var products = _context.Products.AsQueryable();
            products = products.OrderBy(p => p.Name);
            return View("Index", products.ToList());
        }

        [HttpPost]
        public IActionResult Search(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                var allProductss = _context.Products.Include(p => p.Category).ToList();
                return View("Index", allProductss);
            }
            var searchTerm = s.ToLower();
            var allProducts = _context.Products.Include(p => p.Category).ToList();

            var matchedProducts = allProducts
                .Where(p =>
                    Fuzz.PartialRatio(p.Name.ToLower(), searchTerm) > 80 ||
                    Fuzz.PartialRatio(p.Articul?.ToLower() ?? "", searchTerm) > 80 ||
                    Fuzz.PartialRatio(p.Category?.Name.ToLower() ?? "", searchTerm) > 80
                )
                .ToList();

            return View("Index", matchedProducts);
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var userIdString = User.Claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userIdString == null || !int.TryParse(userIdString, out int userId)) return RedirectToAction("Index");

            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return NotFound();

            var existingItem = _context.CartItems
                .FirstOrDefault(c => c.ProductId == productId && c.UserId == userId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = productId,
                    UserId = userId,
                    Quantity = 1
                };
                _context.CartItems.Add(cartItem);
            }

            _context.SaveChanges();
            TempData["ShowToast"] = "true";
            return RedirectToAction("Index");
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
    }
}

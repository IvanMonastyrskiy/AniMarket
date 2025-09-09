using AniMarket_app.Data;
using AniMarket_app.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AniMarket_app.Controllers
{
    public class Product_info : Controller
    {
        private readonly ApplicationDbContext _context;

        public Product_info(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Product()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            var reviews = _context.Reviews
                .Where(r => r.ProductId == id)
                .OrderByDescending(r => r.Id)
                .Include(r => r.Users)
                .ToList();

            var related = _context.Products
                .Where(p => p.CategoryId == product.CategoryId && p.Id != id)
                .Take(4)
                .ToList();

            ViewBag.Reviews = reviews;
            ViewBag.RelatedProducts = related;

            return View("Product", product);
        }

        [HttpPost]
        public IActionResult DetailsPost(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            var reviews = _context.Reviews
                .Where(r => r.ProductId == id)
                .OrderByDescending(r => r.Id)
                .Include(r => r.Users)
                .ToList();

            var related = _context.Products
                .Where(p => p.CategoryId == product.CategoryId && p.Id != id)
                .Take(4)
                .ToList();

            ViewBag.Reviews = reviews;
            ViewBag.RelatedProducts = related;
            return Details(id);
        }
        [Authorize]
        [HttpPost]
        public IActionResult AddReview(int productId, string reviewText)
        {
            if (string.IsNullOrWhiteSpace(reviewText))
                return RedirectToAction("Details", new { id = productId });

            var userIdString = User.Claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
                return RedirectToAction("Details", new { id = productId });

            var review = new Review
            {
                ProductId = productId,
                Text = reviewText,
                UsersId = userId
            };

            _context.Reviews.Add(review);
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = productId });
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            var userIdString = User.Claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
                return RedirectToAction("Details", new { id });

            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            var existingItem = _context.CartItems.FirstOrDefault(c => c.ProductId == id && c.UserId == userId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = id,
                    UserId = userId,
                    Quantity = 1
                };
                _context.CartItems.Add(cartItem);
            }

            _context.SaveChanges();
            TempData["ShowToast"] = "true";
            return RedirectToAction("Details", new { id });
        }

        [Authorize]
        [HttpGet]
        public IActionResult EditForm(int id)
        {
            var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            if (userRole != "Админ")
                return Forbid();
            var products = _context.Products.FirstOrDefault(p => p.Id == id);
            return View(products);
        }

        [Authorize]
        [HttpPost]
        public IActionResult EditForm(int id, Product updatedProduct)
        {
            var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            if (userRole != "Админ")
                return Forbid();
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;
            product.Stock = updatedProduct.Stock;
            product.Articul = updatedProduct.Articul;
            try
            {
                _context.SaveChanges();
                return RedirectToAction("Details", new { id = product.Id });
            }
            catch (DbUpdateException ex)
            {
                ViewBag.ErrorMessage = ex.InnerException?.Message ?? ex.Message;
                return View(product);
            }
        }

    }
}

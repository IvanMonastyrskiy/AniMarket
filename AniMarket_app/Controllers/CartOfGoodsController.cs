using AniMarket_app.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Xml.Linq;

namespace AniMarket_app.Controllers
{
    public class CartOfGoodsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartOfGoodsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult CartOfGoods()
        {
            var userIdString = User.Claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userIdString == null) return RedirectToAction("Index", "Home");

            if (!int.TryParse(userIdString, out int userId))
            {
                return RedirectToAction("Index", "Home");
            }

            var cartItems = _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .ToList();

            return View(cartItems);
        }
        public IActionResult Delete_Product(int id)
        {
            var userIdString = User.Claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
            {
                return RedirectToAction("Index", "Home");
            }

            var cartItem = _context.CartItems.FirstOrDefault(c => c.Id == id && c.UserId == userId);
            if (cartItem != null && cartItem.Quantity > 0)
            {
                cartItem.Quantity--;
                _context.SaveChanges();
            }

            return RedirectToAction("CartOfGoods");
        }
        public IActionResult Add_Product(int id)
        {
            var userIdString = User.Claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
            {
                return RedirectToAction("Index", "Home");
            }
            var cartItem = _context.CartItems.FirstOrDefault(c => c.Id == id && c.UserId == userId);
            if (cartItem != null && cartItem.Quantity > 0)
            {
                cartItem.Quantity++;
                _context.SaveChanges();
            }

            return RedirectToAction("CartOfGoods");
        }

    }
}

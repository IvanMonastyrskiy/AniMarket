using AniMarket_app.Data;
using AniMarket_app.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace AniMarket_app.Controllers
{
    public class StoreReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StoreReviewController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var reviews = _context.StoreReviews
                .OrderByDescending(r => r.Id)
                .Select(r => new StoreReview
                {
                    Id = r.Id,
                    Text = r.Text,
                    Users = r.Users
                })
                .ToList();
            return View(reviews);
        }
        [Authorize]
        [HttpPost]
        public IActionResult AddStoreReview(string reviewText)
        {
            if (string.IsNullOrWhiteSpace(reviewText))
                return RedirectToAction("Index");
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
                return RedirectToAction("Index");
            var review = new StoreReview
            {
                Text = reviewText,
                Users = _context.Users.FirstOrDefault(u => u.Id == userId)
            };
            _context.StoreReviews.Add(review);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

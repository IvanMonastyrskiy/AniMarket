using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniMarket_app.Models
{
    [Table("users")]
    public class Users
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("username")]
        public string Username { get; set; }
        [Column("email")]
        public string Email { get; set; }
        [Column("password")]
        public string Password { get; set; }
        [Column("role")]
        public string Role { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<StoreReview> StoreReviews { get; set; } = new List<StoreReview>();

    }
}

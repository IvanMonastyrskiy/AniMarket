using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniMarket_app.Models
{
    [Table("wishlist")]
    public class Wishlist
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("addeddate")]
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        // Внешние ключи
        [Column("userid")]
        public int UserId { get; set; }
        [Column("productid")]
        public int ProductId { get; set; }

        // Навигационные свойства
        public Users User { get; set; }
        public Product? Product { get; set; }
    }
}

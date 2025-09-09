using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AniMarket_app.Models
{
    [Table("products")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; }
        [Column("price")]
        public decimal Price { get; set; }
        [Column("description")]
        public string Description { get; set; }
        [Column("stock")]
        public int Stock { get; set; }
        [Column("imageurl")]
        public string ImageUrl { get; set; }

        // Внешний ключ для категории
        [Column("categoryid")]
        public int CategoryId { get; set; }
        [Column("articul")]
        public string Articul {  get; set; }

        // Навигационное свойство
        public Category Category { get; set; }

        // Связи с другими таблицами
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public List<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
    }
}

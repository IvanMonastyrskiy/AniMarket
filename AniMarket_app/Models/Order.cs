using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniMarket_app.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("orderdate")]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        [Column("status")]
        public string Status { get; set; } = "В обработке";

        // Внешний ключ для пользователя (может быть nullable, если гости могут заказывать)
        [Column("userid")]
        public int? UserId { get; set; }

        // Навигационные свойства
        public Users User { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}

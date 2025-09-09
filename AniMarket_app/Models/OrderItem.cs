using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniMarket_app.Models
{
    [Table("orderitems")]
    public class OrderItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("quantity")]
        public int Quantity { get; set; } = 1;
        [Column("unitprice")]
        public decimal UnitPrice { get; set; }

        [Column("orderid")]
        public int OrderId { get; set; }
        [Column("productid")]
        public int ProductId { get; set; }

        public Order? Order { get; set; }
        public Product? Product { get; set; }
    }
}

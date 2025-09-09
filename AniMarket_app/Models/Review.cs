using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniMarket_app.Models
{
    [Table("reviews")]
    public class Review
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("productId")]
        public int ProductId { get; set; }

        [Column("text")]
        public string Text { get; set; }

        [Column("usersId")]
        public int UsersId { get; set; }

        public Product Product { get; set; }

        [ForeignKey("UsersId")]
        public Users Users { get; set; }
    }
}

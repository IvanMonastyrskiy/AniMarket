using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniMarket_app.Models
{
    [Table("store_reviews")]
    public class StoreReview
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("text")]
        public string Text { get; set; }

        [ForeignKey("usersId")]
        public Users Users { get; set; }
    }
}

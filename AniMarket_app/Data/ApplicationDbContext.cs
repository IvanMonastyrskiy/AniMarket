using AniMarket_app.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace AniMarket_app.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Таблицы
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<StoreReview> StoreReviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Уникальный индекс для пары UserId + ProductId в Wishlist
            modelBuilder.Entity<Wishlist>()
                .HasIndex(w => new { w.UserId, w.ProductId })
                .IsUnique();

            // Дополнительные настройки, если нужны
            base.OnModelCreating(modelBuilder);
        }
    }
}

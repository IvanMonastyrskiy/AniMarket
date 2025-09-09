using AniMarket_app.Controllers;
using AniMarket_app.Data;
using AniMarket_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Telegram.Bot.Types;

namespace AniMarket_app_test
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            using var context = new ApplicationDbContext(options);
            var category = new Category { Id = 1, Name = "Аниме" };
            context.Categories.Add(category);
            context.Products.Add(new Product
            {
                Name = "Наруто",
                Articul = "NRT123",
                Description = "Фигурка главного героя из аниме Наруто",
                ImageUrl = "/images/naruto.jpg",
                Price = 1999.99m,
                Stock = 10,
                CategoryId = category.Id,
                Category = category
            });
            context.SaveChanges();
            var mockLogger = new Mock<ILogger<HomeController>>();
            var controller = new HomeController(mockLogger.Object, context);
            var result = controller.Search("Наруто") as ViewResult;
            Assert.NotNull(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Product>>(result.Model);
            Assert.Single(model);
        }
        [Fact]
        public void Search_ReturnsEmpty_WhenProductNotFound()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb2")
                .Options;
            using var context = new ApplicationDbContext(options);
            var mockLogger = new Mock<ILogger<HomeController>>();
            var controller = new HomeController(mockLogger.Object, context);
            var result = controller.Search("Саске") as ViewResult;
            Assert.NotNull(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Product>>(result.Model);
            Assert.Empty(model);
        }
        [Fact]
        public void ProductController_ReturnsProductDetails()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb3")
                .Options;
            using var context = new ApplicationDbContext(options);
            var category = new Category { Id = 1, Name = "Аниме" };
            var product = new Product
            {
                Id = 1,
                Name = "Ичиго",
                Articul = "ICH456",
                Description = "Фигурка Ичиго из Bleach",
                ImageUrl = "/images/ichigo.jpg",
                Price = 2499.99m,
                Stock = 5,
                CategoryId = category.Id,
                Category = category
            };
            context.Categories.Add(category);
            context.Products.Add(product);
            context.SaveChanges();
            var controller = new Product_info(context);
            var result = controller.Details(1) as ViewResult;
            Assert.NotNull(result);
            var model = Assert.IsType<Product>(result.Model);
            Assert.Equal("Ичиго", model.Name);
        }
        [Fact]
        public void CartOfGoodsController_ReturnsUserCartItems()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_Cart")
                .Options;
            using var context = new ApplicationDbContext(options);
            var product = new Product
            {
                Id = 1,
                Name = "Луффи",
                Price = 3000m,
                Stock = 5,
                CategoryId = 1,
                Articul = "LUFFY123",
                Description = "Фигура Луффи из One Piece",
                ImageUrl = "/images/luffy.jpg"
            };

            context.Products.Add(product);
            context.SaveChanges();
            context.CartItems.Add(new CartItem
            {
                Id = 1,
                ProductId = product.Id,
                Product = product,
                Quantity = 2,
                UserId = 42
            });
            context.SaveChanges();
            var controller = new CartOfGoodsController(context);
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
        new Claim(ClaimTypes.NameIdentifier, "42")
            }, "mock"));
            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext() { User = user }
            };
            var result = controller.CartOfGoods() as ViewResult;
            Assert.NotNull(result);
            var model = Assert.IsAssignableFrom<List<CartItem>>(result.Model);
            Assert.Single(model);
            Assert.Equal("Луффи", model[0].Product.Name);
            Assert.Equal(2, model[0].Quantity);
        }
        [Fact]
        public void Index_ReturnsAllStoreReviews()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_StoreReview")
                .Options;
            using var context = new ApplicationDbContext(options);
            var user = new Users
            {
                Id = 1,
                Username = "testuser",
                Email = "test@example.com",
                Password = "hashedpassword",
                Role = "User"
            };
            context.Users.Add(user);
            context.StoreReviews.Add(new StoreReview
            {
                Id = 1,
                Text = "Хороший магазин!",
                Users = user
            });
            context.SaveChanges();

            var controller = new StoreReviewController(context);
            var result = controller.Index() as ViewResult;
            Assert.NotNull(result);
            var model = Assert.IsAssignableFrom<IEnumerable<StoreReview>>(result.Model);
            var review = Assert.Single(model);
            Assert.Equal("Хороший магазин!", review.Text);
            Assert.NotNull(review.Users);
            Assert.Equal("testuser", review.Users.Username);
        }
    }
}

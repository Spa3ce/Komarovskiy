using Komarovskiy.API.Controllers;
using Komarovskiy.API.Data;
using Komarovskiy.Domain.Entities;
using Komarovskiy.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using System.Data.Common;
using Xunit;

namespace Komarovskiy.Tests
{
    public class DishesControllerTests : IDisposable
    {
        private readonly DbConnection _connection;
        private readonly DbContextOptions<AppDbContext> _contextOptions;
        private readonly IWebHostEnvironment _environment;

        public DishesControllerTests()
        {
            _environment = Substitute.For<IWebHostEnvironment>();

            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _contextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            using var context = new AppDbContext(_contextOptions);
            context.Database.EnsureCreated();

            var categories = new Category[]
            {
                new Category {Name="", NormalizedName="soups"},
                new Category {Name="", NormalizedName="main-dishes"}
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            var dishes = new List<Dish>
            {
                new Dish {Name="", Description="", Calories=0,
                    Category=categories.FirstOrDefault(c=>c.NormalizedName.Equals("soups"))},
                new Dish {Name="", Description="", Calories=0,
                    Category=categories.FirstOrDefault(c=>c.NormalizedName.Equals("soups"))},
                new Dish {Name="", Description="", Calories=0,
                    Category=categories.FirstOrDefault(c=>c.NormalizedName.Equals("main-dishes"))},
                new Dish {Name="", Description="", Calories=0,
                    Category=categories.FirstOrDefault(c=>c.NormalizedName.Equals("main-dishes"))},
                new Dish {Name="", Description="", Calories=0,
                    Category=categories.FirstOrDefault(c=>c.NormalizedName.Equals("main-dishes"))}
            };
            context.AddRange(dishes);
            context.SaveChanges();
        }

        public void Dispose() => _connection?.Dispose();

        AppDbContext CreateContext() => new AppDbContext(_contextOptions);

        // 1) Фильтр по категории
        [Fact]
        public async Task ControllerFiltersCategory()
        {
            using var context = CreateContext();
            var category = context.Categories.First();
            var controller = new DishesController(context, _environment);

            var response = await controller.GetDishes(category.NormalizedName);
            var responseData = response.Value!;
            var dishesList = responseData.Data.Items;

            Assert.True(dishesList.All(d => d.CategoryId == category.Id));
        }

        // 2) Правильный подсчёт количества страниц
        [Theory]
        [InlineData(2, 3)]
        [InlineData(3, 2)]
        public async Task ControllerReturnsCorrectPagesCount(int size, int qty)
        {
            using var context = CreateContext();
            var controller = new DishesController(context, _environment);

            var response = await controller.GetDishes(null, 1, size);
            var responseData = response.Value!;
            var totalPages = responseData.Data.TotalPages;

            Assert.Equal(qty, totalPages);
        }

        // 3) Нужная страница
        [Fact]
        public async Task ControllerReturnsCorrectPage()
        {
            using var context = CreateContext();
            var controller = new DishesController(context, _environment);

            Dish firstItem = context.Dishes.ToArray()[3];

            var response = await controller.GetDishes(null, 2);
            var responseData = response.Value!;
            var dishesList = responseData.Data.Items;
            var currentPage = responseData.Data.CurrentPage;

            Assert.Equal(2, currentPage);
            Assert.Equal(2, dishesList.Count);
            Assert.Equal(firstItem.Id, dishesList[0].Id);
        }
    }
}

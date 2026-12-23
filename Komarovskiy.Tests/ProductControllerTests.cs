using Komarovskiy.Domain.Entities;
using Komarovskiy.Domain.Models;
using Komarovskiy.UI.Controllers;
using Komarovskiy.UI.Services;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace Komarovskiy.Tests
{
    public class ProductControllerTests
    {
        IProductService _productService = default!;
        ICategoryService _categoryService = default!;

        public ProductControllerTests()
        {
            SetupData();
        }

        // 1) Список категорий сохраняется во ViewData
        [Fact]
        public async Task IndexPutsCategoriesToViewData()
        {
            // arrange
            var controller = new ProductController(_productService, _categoryService);

            // act
            var response = await controller.Index(null, 1);

            // assert
            var view = Assert.IsType<ViewResult>(response);
            var categories = Assert.IsType<List<Category>>(view.ViewData["categories"]);
            Assert.Equal(6, categories.Count);
            Assert.Equal("Все", view.ViewData["currentCategory"]);
        }

        // 2) Имя текущей категории сохраняется во ViewData
        [Fact]
        public async Task IndexSetsCorrectCurrentCategory()
        {
            // arrange
            var categories = await _categoryService.GetCategoryListAsync();
            var currentCategory = categories.Data[0];
            var controller = new ProductController(_productService, _categoryService);

            // act
            var response = await controller.Index(currentCategory.NormalizedName, 1);

            // assert
            var view = Assert.IsType<ViewResult>(response);
            Assert.Equal(currentCategory.Name, view.ViewData["currentCategory"]);
        }

        // 3) В случае ошибки возвращает NotFoundObjectResult
        [Fact]
        public async Task IndexReturnsNotFound()
        {
            // arrange
            string errorMessage = "Test error";
            var categoriesResponse = new ResponseData<List<Category>>();
            categoriesResponse.Success = false;
            categoriesResponse.ErrorMessage = errorMessage;

            _categoryService.GetCategoryListAsync()
                .Returns(Task.FromResult(categoriesResponse));

            var controller = new ProductController(_productService, _categoryService);

            // act
            var response = await controller.Index(null, 1);

            // assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            Assert.Equal(errorMessage, result.Value!.ToString());
        }

        void SetupData()
        {
            _categoryService = Substitute.For<ICategoryService>();
            var categoriesResponse = new ResponseData<List<Category>>();
            categoriesResponse.Data = new List<Category>
            {
                new Category {Id=1, Name="Стартеры", NormalizedName="starters"},
                new Category {Id=2, Name="Салаты", NormalizedName="salads"},
                new Category {Id=3, Name="Супы", NormalizedName="soups"},
                new Category {Id=4, Name="Основные блюда", NormalizedName="main-dishes"},
                new Category {Id=5, Name="Напитки", NormalizedName="drinks"},
                new Category {Id=6, Name="Десерты", NormalizedName="desserts"}
            };
            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(categoriesResponse));

            _productService = Substitute.For<IProductService>();
            var dishes = new List<Dish>
            {
                new Dish {Id = 1 },
                new Dish {Id = 2 },
                new Dish {Id = 3 },
                new Dish {Id = 4 },
                new Dish {Id = 5 }
            };
            var productResponse = new ResponseData<ProductListModel<Dish>>();
            productResponse.Data = new ProductListModel<Dish> { Items = dishes };
            _productService.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>())
                .Returns(Task.FromResult(productResponse));
        }
    }
}

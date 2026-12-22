using Komarovskiy.Domain.Entities;
using Komarovskiy.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Komarovskiy.UI.Services
{
    public class MemoryProductService : IProductService
    {
        private List<Dish> _dishes = new();
        private readonly List<Category> _categories;
        private readonly IConfiguration _config;

        public MemoryProductService(
            [FromServices] IConfiguration config,
            ICategoryService categoryService)
        {
            _config = config;
            _categories = categoryService.GetCategoryListAsync().Result.Data;
            SetupData();
        }

        private void SetupData()
        {
            _dishes = new List<Dish>
            {
                new Dish { Id = 1, Name = "Суп-харчо", Description = "Очень острый, невкусный", Calories = 200, Image = "Images/soup.jpg", CategoryId = _categories.Find(c => c.NormalizedName == "soups")!.Id },
                new Dish { Id = 2, Name = "Борщ", Description = "Много сала, без сметаны", Calories = 330, Image = "Images/borsch.jpg", CategoryId = _categories.Find(c => c.NormalizedName == "soups")!.Id },
                new Dish { Id = 3, Name = "Котлета пожарская", Description = "Хлеб - 80%, Морковь - 20%", Calories = 635, Image = "Images/cutlet.jpg", CategoryId = _categories.Find(c => c.NormalizedName == "mains")!.Id },
                new Dish { Id = 4, Name = "Макароны по-флотски", Description = "С охотничьей колбаской", Calories = 500, Image = "Images/pasta.jpg", CategoryId = _categories.Find(c => c.NormalizedName == "mains")!.Id },
                new Dish { Id = 5, Name = "Компот", Description = "Быстро растворимый, 2 литра", Calories = 180, Image = "Images/compote.jpg", CategoryId = _categories.Find(c => c.NormalizedName == "drinks")!.Id }
            };
        }

        public Task<ResponseData<ProductListModel<Dish>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            var data = string.IsNullOrEmpty(categoryNormalizedName)
                ? _dishes
                : _dishes.Where(d => _categories
                    .FirstOrDefault(c => c.Id == d.CategoryId)
                    ?.NormalizedName == categoryNormalizedName).ToList();

            var result = new ResponseData<ProductListModel<Dish>>();

            // получить размер страницы из конфигурации
            int pageSize = _config.GetSection("ItemsPerPage").Get<int>();

            // получить общее количество страниц
            int totalPages = (int)Math.Ceiling(data.Count / (double)pageSize);
            if (totalPages == 0) totalPages = 1;

            // получить данные страницы
            var listData = new ProductListModel<Dish>()
            {
                Items = data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            // поместить данные в объект результата
            result.Data = listData;

            // Если список пустой
            if (data.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбранной категории";
            }

            return Task.FromResult(result);
        }

        public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var dish = _dishes.FirstOrDefault(d => d.Id == id);
            if (dish == null)
                return Task.FromResult(new ResponseData<Dish> { Success = false, ErrorMessage = "Not found" });
            return Task.FromResult(new ResponseData<Dish> { Data = dish });
        }

        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile) => Task.CompletedTask;
        public Task DeleteProductAsync(int id) => Task.CompletedTask;
        public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
            => Task.FromResult(new ResponseData<Dish> { Data = product });
    }
}
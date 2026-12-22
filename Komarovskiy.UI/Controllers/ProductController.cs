using Komarovskiy.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Komarovskiy.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [Route("Catalog")]
        [Route("Catalog/{category}")]
        public async Task<IActionResult> Index(string? category, int pageNo = 1)
        {
            var productResponse = await _productService.GetProductListAsync(category, pageNo);
            if (!productResponse.Success)
                return NotFound(productResponse.ErrorMessage);

            var categoryResponse = await _categoryService.GetCategoryListAsync();
            if (!categoryResponse.Success)
                return NotFound(categoryResponse.ErrorMessage);

            var categories = categoryResponse.Data;
            ViewData["categories"] = categories;
            ViewData["currentCategory"] = categories
                .FirstOrDefault(c => c.NormalizedName == category)?.Name ?? "Все";

            return View(productResponse.Data);
        }
    }
}
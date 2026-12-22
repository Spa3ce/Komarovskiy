using Komarovskiy.API.Data;
using Komarovskiy.Domain.Entities;
using Komarovskiy.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Komarovskiy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<ResponseData<IEnumerable<Category>>>> GetCategories()
        {
            var response = new ResponseData<IEnumerable<Category>>
            {
                Data = await _context.Categories.ToListAsync()
            };
            return response;
        }
    }
}
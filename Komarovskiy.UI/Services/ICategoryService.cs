using Komarovskiy.Domain.Entities;
using Komarovskiy.Domain.Models;

namespace Komarovskiy.UI.Services
{
    public interface ICategoryService
    {
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
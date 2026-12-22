using Komarovskiy.Domain.Entities;
using Komarovskiy.Domain.Models;
using System.Net.Http.Json;

namespace Komarovskiy.UI.Services
{
    public class ApiCategoryService(HttpClient httpClient) : ICategoryService
    {
        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                var data = await result.Content
                    .ReadFromJsonAsync<ResponseData<List<Category>>>();
                return data!;
            }

            return new ResponseData<List<Category>>
            {
                Success = false,
                ErrorMessage = "Ошибка чтения API"
            };
        }
    }
}
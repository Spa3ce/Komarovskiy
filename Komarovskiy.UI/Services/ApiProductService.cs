using Komarovskiy.Domain.Entities;
using Komarovskiy.Domain.Models;
using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;

namespace Komarovskiy.UI.Services
{
    public class ApiProductService(HttpClient httpClient) : IProductService
    {
        public async Task<ResponseData<ProductListModel<Dish>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            var queryData = new Dictionary<string, string>
            {
                { "pageNo", pageNo.ToString() }
            };
            if (!string.IsNullOrEmpty(categoryNormalizedName))
                queryData.Add("category", categoryNormalizedName);

            var query = QueryString.Create(queryData);
            var result = await httpClient.GetAsync(httpClient.BaseAddress + query.Value);

            if (result.IsSuccessStatusCode)
                return (await result.Content.ReadFromJsonAsync<ResponseData<ProductListModel<Dish>>>())!;

            return new ResponseData<ProductListModel<Dish>>
            { Success = false, ErrorMessage = "Ошибка чтения API" };
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var responseData = new ResponseData<Dish>();
            var response = await httpClient.GetAsync($"{httpClient.BaseAddress}{id}");
            if (response.IsSuccessStatusCode)
            {
                responseData.Data = (await response.Content.ReadFromJsonAsync<Dish>())!;
            }
            else
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Ошибка чтения API: {response.StatusCode}";
            }
            return responseData;
        }

        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            var responseData = new ResponseData<Dish>();

            var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress, product);
            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось создать объект: {response.StatusCode}";
                return responseData;
            }

            if (formFile != null)
            {
                var dish = await response.Content.ReadFromJsonAsync<Dish>();
                var baseUri = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/');
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{baseUri}/{dish!.Id}")
                };

                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "image", formFile.FileName);
                request.Content = content;

                response = await httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    responseData.Success = false;
                    responseData.ErrorMessage = $"Не удалось сохранить изображение: {response.StatusCode}";
                    return responseData;
                }

                responseData.Data = dish;
            }

            return responseData;
        }

        public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            product.Id = id;
            await httpClient.PutAsJsonAsync($"{httpClient.BaseAddress}{id}", product);

            if (formFile != null)
            {
                var baseUri = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/');
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{baseUri}/{id}")
                };

                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "image", formFile.FileName);
                request.Content = content;

                await httpClient.SendAsync(request);
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            await httpClient.DeleteAsync($"{httpClient.BaseAddress}{id}");
        }
    }
}
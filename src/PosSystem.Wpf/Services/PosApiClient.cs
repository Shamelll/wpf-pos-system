using PosSystem.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PosSystem.Wpf.Services
{
    public class PosApiClient
    {
        private readonly HttpClient http;
        public PosApiClient(string baseAddress)
        {
            http = new HttpClient { BaseAddress = new Uri(baseAddress) };
        }

        // ---------- Categories ----------
        public Task<List<CategoryDto>> GetCategoriesAsync()
        {
            return GetAsync<List<CategoryDto>>("api/categories");
        }


        public Task<CategoryDto> CreateCategoryAsync(string name)
        {
            return PostAsync<CategoryDto>("api/categories", new CreateCategoryRequest(name));
        }

        // ---------- Products ----------

        public Task<List<ProductDto>> GetProductsAsync()
        {
            return GetAsync<List<ProductDto>>("api/products");
        }

        public Task<ProductDto> CreateProductAsync(CreateProductRequest request)
        {
            return PostAsync<ProductDto>("api/products", request);
        }

        public Task<ProductDto> UpdateProductAsync(int productId, UpdateProductRequest request)
        {
            return PutAsync<ProductDto>($"api/products/{productId}", request);
        }

        public Task<ProductDto> AddStockAsync(int productId, int amount) 
        {
            return PostAsync<ProductDto>($"api/products/{productId}/stock", new AddStockRequest(amount));
        }

        public async Task DeleteProductAsync(int productId)
        {
            var response = await SendAsync(() => http.DeleteAsync($"api/products/{productId}"));
            await EnsureSuccessAsync(response);
        }

        // ---------- Sales ----------
        public Task<List<SaleDto>> GetSalesAsync()
        {
            return GetAsync<List<SaleDto>>("api/sales");
        }

        public Task<SaleDto> CheckoutAsync(CreateSaleRequest request)
        {
            return PostAsync<SaleDto>("api/sales", request);
        }

        // ---------- Helpers shared by all methods ----------
        private async Task<T> GetAsync<T>(string url)
        {
            var response = await SendAsync(() => http.GetAsync(url));
            await EnsureSuccessAsync(response);
            return (await response.Content.ReadFromJsonAsync<T>())!;
        }

        private async Task<T> PostAsync<T>(string url, object body)
        {
            var response = await SendAsync(() => http.PostAsJsonAsync(url, body));
            await EnsureSuccessAsync(response);
            return (await response.Content.ReadFromJsonAsync<T>())!;
        }

        private async Task<T> PutAsync<T>(string url, object body)
        {
            var response = await SendAsync(() => http.PutAsJsonAsync(url, body));
            await EnsureSuccessAsync(response);
            return (await response.Content.ReadFromJsonAsync<T>())!;
        }

        // Sends the request, turning "server not running" into a friendly ApiException.
        private static async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> send)
        {
            try
            {
                return await send();
            }
            catch (HttpRequestException)
            {
                throw new ApiException("Could not reach the server. Is PosSystem.Api running?");
            }
        }

        // If the API answered with an error status, throw with the API's own message.
        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string message = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(message))
            {
                message = $"The server answered {(int)response.StatusCode} {response.ReasonPhrase}.";
            }

            throw new ApiException(message, (int)response.StatusCode);
        }

    }
}

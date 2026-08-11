using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate_Dapper_UI.Services
{
    public class ApiService : IApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ApiService> _logger;
        private readonly string _clientName = "ApiClient";

        public ApiService(IHttpClientFactory httpClientFactory, ILogger<ApiService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<T> GetAsync<T>(string endpoint)
        {
            var client = _httpClientFactory.CreateClient(_clientName);
            var response = await client.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(jsonData);
            }
            _logger.LogWarning("API GET istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
            return default;
        }

        public async Task<bool> PostAsync<T>(string endpoint, T data)
        {
            var client = _httpClientFactory.CreateClient(_clientName);
            var jsonData = JsonConvert.SerializeObject(data);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(endpoint, stringContent);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API POST istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
            }
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> PutAsync<T>(string endpoint, T data)
        {
            var client = _httpClientFactory.CreateClient(_clientName);
            var jsonData = JsonConvert.SerializeObject(data);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(endpoint, stringContent);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API PUT istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
            }
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            var client = _httpClientFactory.CreateClient(_clientName);
            var response = await client.DeleteAsync(endpoint);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API DELETE istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
            }
            return response.IsSuccessStatusCode;
        }
    }
}


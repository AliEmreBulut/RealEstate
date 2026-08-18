using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace RealEstate_Dapper_UI.Services
{
    public class ApiService : IApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ApiService> _logger;
        private readonly string _clientName = "ApiClient";
        private readonly string _resilientClientName = "ApiClientResilient";

        public ApiService(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor,
            ILogger<ApiService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private HttpClient CreateAuthorizedClient(string? clientName = null)
        {
            var client = _httpClientFactory.CreateClient(clientName ?? _clientName);
            var token = _httpContextAccessor.HttpContext?.User?.FindFirst("realestatetoken")?.Value;
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        public async Task<T> GetAsync<T>(string endpoint)
        {
            try
            {
                var client = CreateAuthorizedClient(_resilientClientName);
                using var response = await client.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    if (typeof(T) == typeof(string))
                        return (T)(object)ParseStringResponse(jsonData);

                    return JsonConvert.DeserializeObject<T>(jsonData)!;
                }

                _logger.LogWarning("API GET istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
                return default!;
            }
            catch (HttpRequestException exception)
            {
                _logger.LogWarning(exception, "API GET isteginde baglanti hatasi: {Endpoint}", endpoint);
                return default!;
            }
            catch (TaskCanceledException exception)
            {
                _logger.LogWarning(exception, "API GET istegi zaman asimina ugradi: {Endpoint}", endpoint);
                return default!;
            }
            catch (TimeoutRejectedException exception)
            {
                _logger.LogWarning(exception, "API GET dayanıklılık zaman aşımına uğradı: {Endpoint}", endpoint);
                return default!;
            }
            catch (BrokenCircuitException exception)
            {
                _logger.LogWarning(exception, "API GET devre kesici açık olduğu için atlandı: {Endpoint}", endpoint);
                return default!;
            }
            catch (JsonException exception)
            {
                _logger.LogWarning(exception, "API GET yaniti okunamadi: {Endpoint}", endpoint);
                return default!;
            }
        }

        private static string ParseStringResponse(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;

            raw = raw.Trim();
            if (raw.StartsWith("\""))
            {
                try
                {
                    return JsonConvert.DeserializeObject<string>(raw) ?? raw.Trim('"');
                }
                catch (JsonException)
                {
                    return raw.Trim('"');
                }
            }

            return raw;
        }

        public async Task<bool> PostAsync<T>(string endpoint, T data)
        {
            var client = CreateAuthorizedClient();
            var jsonData = JsonConvert.SerializeObject(data);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(endpoint, stringContent);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API POST istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
            }
            return response.IsSuccessStatusCode;
        }

        public async Task<(TResponse? Data, string? ErrorMessage)> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            var client = CreateAuthorizedClient();
            var jsonData = JsonConvert.SerializeObject(data);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(endpoint, stringContent);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("API POST istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
                return (default, ParseApiError(error));
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            if (typeof(TResponse) == typeof(string))
            {
                return ((TResponse)(object)ParseStringResponse(responseJson), null);
            }

            var result = JsonConvert.DeserializeObject<TResponse>(responseJson);
            return (result, null);
        }

        private static string? ParseApiError(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            raw = raw.Trim();
            if (!raw.StartsWith("{"))
                return raw.Trim('"');

            try
            {
                var json = JObject.Parse(raw);
                var detail = json["detail"]?.ToString();
                if (!string.IsNullOrWhiteSpace(detail))
                    return detail;

                var title = json["title"]?.ToString();
                if (!string.IsNullOrWhiteSpace(title) && title != "One or more validation errors occurred.")
                    return title;

                var errors = json["errors"] as JObject;
                if (errors != null)
                {
                    foreach (var property in errors.Properties())
                    {
                        if (property.Value is JArray messages && messages.Count > 0)
                            return messages[0]?.ToString();
                    }
                }
            }
            catch (JsonException)
            {
                return raw;
            }

            return raw;
        }

        public async Task<bool> PutAsync<T>(string endpoint, T data)
        {
            var client = CreateAuthorizedClient();
            var jsonData = JsonConvert.SerializeObject(data);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(endpoint, stringContent);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API PUT istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
            }
            return response.IsSuccessStatusCode;
        }

        public async Task<(TResponse? Data, string? ErrorMessage)> PutAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            var client = CreateAuthorizedClient();
            var jsonData = JsonConvert.SerializeObject(data);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(endpoint, stringContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API PUT istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
                return (default, ParseApiError(responseBody));
            }

            if (typeof(TResponse) == typeof(string))
                return ((TResponse)(object)ParseStringResponse(responseBody), null);

            return (JsonConvert.DeserializeObject<TResponse>(responseBody), null);
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            var client = CreateAuthorizedClient();
            var response = await client.DeleteAsync(endpoint);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API DELETE istegi basarisiz: {Endpoint} - StatusCode: {StatusCode}", endpoint, (int)response.StatusCode);
            }
            return response.IsSuccessStatusCode;
        }
    }
}

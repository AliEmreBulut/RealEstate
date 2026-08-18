using System.Threading.Tasks;

namespace RealEstate_Dapper_UI.Services
{
    public interface IApiService
    {
        Task<T> GetAsync<T>(string endpoint);
        Task<bool> PostAsync<T>(string endpoint, T data);
        Task<(TResponse? Data, string? ErrorMessage)> PostAsync<TRequest, TResponse>(string endpoint, TRequest data);
        Task<bool> PutAsync<T>(string endpoint, T data);
        Task<(TResponse? Data, string? ErrorMessage)> PutAsync<TRequest, TResponse>(string endpoint, TRequest data);
        Task<bool> DeleteAsync(string endpoint);
    }
}

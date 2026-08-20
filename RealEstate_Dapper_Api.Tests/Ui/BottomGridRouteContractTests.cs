using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using RealEstate_Dapper_UI.Controllers;
using RealEstate_Dapper_UI.Dtos.BottomGridDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_Api.Tests.Ui;

public sealed class BottomGridRouteContractTests
{
    [Fact]
    public async Task AllBottomGridActions_UsePluralApiRoute()
    {
        var api = new RecordingApiService();
        var controller = new BottomGridController(api, NullLogger<BottomGridController>.Instance)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new InMemoryTempDataProvider())
        };

        var createResult = await controller.CreateBottomGrid(new CreateBottomGridDto
        {
            Icon = "icon",
            Title = "title",
            Description = "description"
        });
        Assert.IsType<RedirectToActionResult>(createResult);

        await controller.UpdateBottomGrid(42);
        var updateResult = await controller.UpdateBottomGrid(new UpdateBottomGridDto
        {
            BottomGridID = 42,
            Icon = "icon",
            Title = "title",
            Description = "description"
        });
        Assert.IsType<RedirectToActionResult>(updateResult);

        await controller.DeleteBottomGrid(42);

        Assert.Equal(
            new[] { "POST BottomGrids", "GET BottomGrids/42", "PUT BottomGrids", "DELETE BottomGrids/42" },
            api.Calls);
    }

    private sealed class RecordingApiService : IApiService
    {
        public List<string> Calls { get; } = [];

        public Task<T> GetAsync<T>(string endpoint)
        {
            Calls.Add($"GET {endpoint}");
            object result = new UpdateBottomGridDto();
            return Task.FromResult((T)result);
        }

        public Task<bool> PostAsync<T>(string endpoint, T data)
        {
            Calls.Add($"POST {endpoint}");
            return Task.FromResult(true);
        }

        public Task<(TResponse? Data, string? ErrorMessage)> PostAsync<TRequest, TResponse>(string endpoint, TRequest data) =>
            Task.FromResult<(TResponse?, string?)>((default, null));

        public Task<bool> PutAsync<T>(string endpoint, T data)
        {
            Calls.Add($"PUT {endpoint}");
            return Task.FromResult(true);
        }

        public Task<(TResponse? Data, string? ErrorMessage)> PutAsync<TRequest, TResponse>(string endpoint, TRequest data) =>
            Task.FromResult<(TResponse?, string?)>((default, null));

        public Task<bool> DeleteAsync(string endpoint)
        {
            Calls.Add($"DELETE {endpoint}");
            return Task.FromResult(true);
        }
    }

    private sealed class InMemoryTempDataProvider : ITempDataProvider
    {
        private readonly Dictionary<string, object> _values = [];

        public IDictionary<string, object> LoadTempData(HttpContext context) => _values;

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
            _values.Clear();
            foreach (var pair in values) _values[pair.Key] = pair.Value;
        }
    }
}

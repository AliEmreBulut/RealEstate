using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using RealEstate_Dapper_Api.Tests.Infrastructure;

namespace RealEstate_Dapper_Api.Tests.Api;

public sealed class EndpointSecurityTests : IClassFixture<ApiApplicationFactory>
{
    private readonly ApiApplicationFactory _factory;

    public EndpointSecurityTests(ApiApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void ContentManagementRoutes_HaveExpectedAdminWriteAndPublicReadContract()
    {
        _factory.CreateClient();
        var endpoints = _factory.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints)
            .OfType<RouteEndpoint>()
            .ToArray();

        foreach (var route in new[]
                 {
                     "api/BottomGrids", "api/PopularLocation", "api/Services",
                     "api/WhoWeAreDetail", "api/Testimonial"
                 })
        {
            AssertEndpoint(endpoints, route, "GET", allowAnonymous: true, requiredRole: null);
            AssertEndpoint(endpoints, route, "POST", allowAnonymous: false, requiredRole: "Admin");
            AssertEndpoint(endpoints, route, "PUT", allowAnonymous: false, requiredRole: "Admin");
            AssertEndpoint(endpoints, $"{route}/{{id}}", "DELETE", allowAnonymous: false, requiredRole: "Admin");
        }
    }

    [Theory]
    [InlineData("/api/BottomGrids")]
    [InlineData("/api/PopularLocation")]
    [InlineData("/api/Services")]
    [InlineData("/api/WhoWeAreDetail")]
    [InlineData("/api/Testimonial")]
    public async Task ContentManagementWrites_RejectAnonymous(string path)
    {
        using var client = _factory.CreateClient();
        using var response = await client.PostAsJsonAsync(path, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ContactDelete_RejectsAnonymous()
    {
        using var client = _factory.CreateClient();
        using var response = await client.DeleteAsync("/api/Contact/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static void AssertEndpoint(
        IEnumerable<RouteEndpoint> endpoints,
        string route,
        string method,
        bool allowAnonymous,
        string? requiredRole)
    {
        var endpoint = Assert.Single(endpoints, candidate =>
            string.Equals(candidate.RoutePattern.RawText, route, StringComparison.OrdinalIgnoreCase)
            && candidate.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods.Contains(method) == true);

        Assert.Equal(allowAnonymous, endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null);
        if (requiredRole is not null)
        {
            var roles = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>()
                .SelectMany(data => (data.Roles ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            Assert.Contains(requiredRole, roles);
        }
    }
}

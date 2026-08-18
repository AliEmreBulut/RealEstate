using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using RealEstate_Dapper_Api.Tests.Infrastructure;

namespace RealEstate_Dapper_Api.Tests.Api;

public sealed class RateLimitingTests : IClassFixture<ApiApplicationFactory>
{
    private readonly ApiApplicationFactory _factory;

    public RateLimitingTests(ApiApplicationFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("api/Login", "Login")]
    [InlineData("api/Register", "Register")]
    [InlineData("api/Contact", "Contact")]
    public void PublicWriteRoutes_HaveNamedRateLimitPolicy(string route, string policyName)
    {
        _factory.CreateClient();
        var endpoints = _factory.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints)
            .OfType<RouteEndpoint>()
            .ToArray();
        var endpoint = Assert.Single(endpoints, candidate =>
            string.Equals(candidate.RoutePattern.RawText, route, StringComparison.OrdinalIgnoreCase)
            && candidate.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods.Contains("POST") == true);

        var limiter = endpoint.Metadata.GetMetadata<EnableRateLimitingAttribute>();
        Assert.NotNull(limiter);
        Assert.Equal(policyName, limiter.PolicyName);
    }

    [Fact]
    public async Task LoginRateLimit_Returns429AndRetryAfter_WithoutReachingDatabase()
    {
        using var client = _factory.CreateClient();
        for (var attempt = 0; attempt < 10; attempt++)
        {
            using var validationResponse = await client.PostAsJsonAsync(
                "/api/Login",
                new { Username = "", Password = "" });
            Assert.Equal(HttpStatusCode.BadRequest, validationResponse.StatusCode);
        }

        using var limitedResponse = await client.PostAsJsonAsync(
            "/api/Login",
            new { Username = "", Password = "" });
        Assert.Equal(HttpStatusCode.TooManyRequests, limitedResponse.StatusCode);
        Assert.True(limitedResponse.Headers.TryGetValues("Retry-After", out var values));
        Assert.True(int.TryParse(values.Single(), out var seconds) && seconds > 0);
    }
}

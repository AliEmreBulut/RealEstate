using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RealEstate_Dapper_Api.Tests.Infrastructure;

namespace RealEstate_Dapper_Api.Tests.Api;

public sealed class AuthorizationInventoryTests : IClassFixture<ApiApplicationFactory>
{
    private static readonly HashSet<string> AnonymousWriteAllowlist =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "POST api/Login",
            "POST api/Register",
            "POST api/Contact",
            "POST api/Employee/accept-invitation"
        };

    private readonly ApiApplicationFactory _factory;

    public AuthorizationInventoryTests(ApiApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void EveryApiEndpoint_IsExplicitlyPublicOrAuthorized()
    {
        var endpoints = ApiEndpoints();
        var unclassified = endpoints
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is null)
            .Where(endpoint => !endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Any())
            .Select(Describe)
            .OrderBy(value => value, StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            unclassified.Length == 0,
            "Yetki sınıfı belirtilmeyen API endpointleri: " + string.Join(", ", unclassified));
    }

    [Fact]
    public void AuthorizationFallbackPolicy_IsDefaultDeny()
    {
        _factory.CreateClient();
        var options = _factory.Services.GetRequiredService<IOptions<AuthorizationOptions>>().Value;

        Assert.NotNull(options.FallbackPolicy);
        Assert.Contains(
            options.FallbackPolicy.Requirements,
            requirement => requirement is DenyAnonymousAuthorizationRequirement);
    }

    [Fact]
    public void AnonymousWriteEndpoints_AreLimitedToReviewedAllowlist()
    {
        var anonymousWrites = ApiEndpoints()
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .SelectMany(endpoint => Methods(endpoint).Select(method => (Endpoint: endpoint, Method: method)))
            .Where(item => item.Method is "POST" or "PUT" or "PATCH" or "DELETE")
            .Select(item => $"{item.Method} {item.Endpoint.RoutePattern.RawText}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Equal(
            AnonymousWriteAllowlist.OrderBy(value => value, StringComparer.OrdinalIgnoreCase),
            anonymousWrites.OrderBy(value => value, StringComparer.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("api/Employee", "Admin")]
    [InlineData("api/Contact", "Admin")]
    [InlineData("api/Statistics", "Admin")]
    public void SensitiveControllerRoutes_RequireExpectedRoleWhenNotPublic(
        string routePrefix,
        string role)
    {
        var protectedEndpoints = ApiEndpoints()
            .Where(endpoint => endpoint.RoutePattern.RawText?.StartsWith(routePrefix, StringComparison.OrdinalIgnoreCase) == true)
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is null)
            .ToArray();

        Assert.NotEmpty(protectedEndpoints);
        Assert.All(protectedEndpoints, endpoint => Assert.Contains(role, Roles(endpoint)));
    }

    [Fact]
    public void ProductManagementRoutes_SeparateAdminAndAgentRoles()
    {
        var protectedEndpoints = ApiEndpoints()
            .Where(endpoint => endpoint.RoutePattern.RawText?.StartsWith("api/Products", StringComparison.OrdinalIgnoreCase) == true)
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is null)
            .ToArray();

        Assert.All(protectedEndpoints, endpoint =>
        {
            var expectedRole = endpoint.RoutePattern.RawText?.StartsWith(
                "api/Products/Mine",
                StringComparison.OrdinalIgnoreCase) == true
                ? "Agent"
                : "Admin";
            Assert.Contains(expectedRole, Roles(endpoint));
        });
    }

    [Theory]
    [InlineData("POST", "api/PropertyRequests", "Member")]
    [InlineData("POST", "api/PropertyRequests/{id}/cancel", "Member")]
    [InlineData("GET", "api/PropertyRequests/assigned-to-me", "Agent")]
    [InlineData("POST", "api/PropertyRequests/{id}/progress", "Agent")]
    [InlineData("GET", "api/PropertyRequests", "Admin")]
    [InlineData("DELETE", "api/PropertyRequests/{id}", "Admin")]
    [InlineData("GET", "api/PropertyRequests/{id}", "Admin")]
    [InlineData("PUT", "api/PropertyRequests/UpdateStatus", "Admin")]
    [InlineData("POST", "api/PropertyRequests/{id}/assign", "Admin")]
    [InlineData("POST", "api/Favorites/Toggle", "Member")]
    [InlineData("GET", "api/Favorites/MyFavorites", "Member")]
    [InlineData("GET", "api/AppUsers", "Admin")]
    public void WorkflowRoutes_RequireExpectedRole(string method, string route, string role)
    {
        var endpoint = Assert.Single(ApiEndpoints(), candidate =>
            string.Equals(candidate.RoutePattern.RawText, route, StringComparison.OrdinalIgnoreCase)
            && Methods(candidate).Contains(method));

        Assert.Contains(role, Roles(endpoint));
    }

    private RouteEndpoint[] ApiEndpoints()
    {
        _factory.CreateClient();
        return _factory.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints)
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.RoutePattern.RawText?.StartsWith("api/", StringComparison.OrdinalIgnoreCase) == true)
            .ToArray();
    }

    private static IEnumerable<string> Methods(RouteEndpoint endpoint) =>
        endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods
        ?? Array.Empty<string>();

    private static IEnumerable<string> Roles(RouteEndpoint endpoint) =>
        endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>()
            .SelectMany(data => (data.Roles ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    private static string Describe(RouteEndpoint endpoint) =>
        $"{string.Join(',', Methods(endpoint))} {endpoint.RoutePattern.RawText}";
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;
using RealEstate_Dapper_Api.Dtos.RegisterDtos;
using RealEstate_Dapper_Api.Tests.Infrastructure;
using RealEstate_Dapper_Api.Validators;

namespace RealEstate_Dapper_Api.Tests.Api;

public sealed class StageZeroSecurityContractTests : IClassFixture<ApiApplicationFactory>
{
    private readonly ApiApplicationFactory _factory;

    public StageZeroSecurityContractTests(ApiApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void EmployeeInvitationRoutes_HaveExpectedAuthorizationContract()
    {
        _factory.CreateClient();
        var endpoints = _factory.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints)
            .OfType<RouteEndpoint>()
            .ToArray();

        AssertRole(endpoints, "api/Employee", "POST", "Admin");
        AssertRole(endpoints, "api/Employee/{id}/invitation", "POST", "Admin");

        var accept = Assert.Single(endpoints, endpoint =>
            endpoint.RoutePattern.RawText == "api/Employee/accept-invitation"
            && endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods.Contains("POST") == true);
        Assert.NotNull(accept.Metadata.GetMetadata<IAllowAnonymous>());
    }

    [Fact]
    public void DraftManagementRoute_IsAdminOnly()
    {
        _factory.CreateClient();
        var endpoints = _factory.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints)
            .OfType<RouteEndpoint>()
            .ToArray();

        AssertRole(endpoints, "api/Products/Admin", "GET", "Admin");
    }

    [Fact]
    public async Task CorsPolicy_IsFailClosedAndNeverCredentialed()
    {
        _factory.CreateClient();
        var provider = _factory.Services.GetRequiredService<ICorsPolicyProvider>();
        var policy = await provider.GetPolicyAsync(new DefaultHttpContext(), "CorsPolicy");

        Assert.NotNull(policy);
        Assert.False(policy.SupportsCredentials);
        Assert.DoesNotContain("*", policy.Origins);
        Assert.Empty(policy.Origins);
    }

    [Theory]
    [InlineData("Short1!", false)]
    [InlineData("abcdefghijkl", false)]
    [InlineData("Abcdefghijkl1!", true)]
    public void RegisterPasswordPolicy_RequiresStrongPassword(string password, bool expectedValid)
    {
        var result = new CreateRegisterValidator().Validate(new CreateRegisterDto
        {
            Name = "Test User",
            Username = "test.user",
            Email = "test.user@example.invalid",
            PhoneNumber = "5550000010",
            Password = password
        });

        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public void InvitationPasswordPolicy_RejectsUtf8ValuesOverBcryptLimit()
    {
        var password = string.Concat(Enumerable.Repeat("Ş", 40)) + "Aa1!";
        var result = new AcceptEmployeeInvitationValidator().Validate(new AcceptEmployeeInvitationDto
        {
            Token = "test-token",
            Password = password,
            ConfirmPassword = password
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.ErrorMessage.Contains("72 byte", StringComparison.Ordinal));
    }

    private static void AssertRole(
        IEnumerable<RouteEndpoint> endpoints,
        string route,
        string method,
        string role)
    {
        var endpoint = Assert.Single(endpoints, candidate =>
            string.Equals(candidate.RoutePattern.RawText, route, StringComparison.OrdinalIgnoreCase)
            && candidate.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods.Contains(method) == true);
        var roles = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>()
            .SelectMany(data => (data.Roles ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        Assert.Contains(role, roles);
    }
}

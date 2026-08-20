using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstate_Dapper_Api.Extensions;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Tests.Api;

// Repository'ler Context ile ayni yasam dongusunde olmali ve bagimliliklarini yalnizca
// container'dan almali. Elle "new NotificationRepository(context)" zinciri geri gelirse
// bu testler yakalar.
public sealed class RepositoryCompositionTests
{
    [Fact]
    public void AllRepositoryRegistrations_ShareTheScopedLifetime()
    {
        var services = new ServiceCollection();
        services.AddRepositoryServices();

        var nonScoped = services
            .Where(descriptor => descriptor.Lifetime != ServiceLifetime.Scoped)
            .Select(descriptor => $"{descriptor.ServiceType.Name}:{descriptor.Lifetime}")
            .ToArray();

        Assert.Empty(nonScoped);
    }

    [Fact]
    public void AllRepositories_ResolveFromASingleScope()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:connection"] = "Server=(local);Database=RealEstateTests;Integrated Security=true"
            })
            .Build());
        services.AddRepositoryServices();

        var serviceTypes = services
            .Select(descriptor => descriptor.ServiceType)
            .Distinct()
            .ToArray();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var scope = provider.CreateScope();

        foreach (var serviceType in serviceTypes)
            Assert.NotNull(scope.ServiceProvider.GetRequiredService(serviceType));
    }

    [Fact]
    public void RepositoryImplementations_HaveASingleConstructor()
    {
        var services = new ServiceCollection();
        services.AddRepositoryServices();

        var multipleConstructors = services
            .Select(descriptor => descriptor.ImplementationType)
            .Where(type => type is not null && type != typeof(Context))
            .Select(type => type!)
            .Where(type => type.GetConstructors().Length > 1)
            .Select(type => type.Name)
            .ToArray();

        Assert.Empty(multipleConstructors);
    }
}

using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Polly.Retry;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_Api.Tests.Api;

// UI'daki yazma islemleri de dayanikli client uzerinden gitmelidir; ancak POST/PUT/DELETE
// idempotent olmadigi icin retry acik kalirsa mukerrer kayit riski dogar.
public sealed class ApiResilienceTests
{
    [Fact]
    public async Task WriteProfile_DoesNotRetryFailedRequests()
    {
        var options = new HttpStandardResilienceOptions();
        ApiResilience.ConfigureWrite(options);

        var context = ResilienceContextPool.Shared.Get();
        try
        {
            var shouldRetry = await options.Retry.ShouldHandle(new RetryPredicateArguments<HttpResponseMessage>(
                context,
                Outcome.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)),
                attemptNumber: 0));

            Assert.False(shouldRetry);
        }
        finally
        {
            ResilienceContextPool.Shared.Return(context);
        }
    }

    [Fact]
    public async Task ReadProfile_StillRetriesFailedRequests()
    {
        var options = new HttpStandardResilienceOptions();
        ApiResilience.ConfigureRead(options);

        var context = ResilienceContextPool.Shared.Get();
        try
        {
            var shouldRetry = await options.Retry.ShouldHandle(new RetryPredicateArguments<HttpResponseMessage>(
                context,
                Outcome.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)),
                attemptNumber: 0));

            Assert.True(shouldRetry);
            Assert.Equal(2, options.Retry.MaxRetryAttempts);
        }
        finally
        {
            ResilienceContextPool.Shared.Return(context);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResilienceProfiles_SatisfyStandardHandlerConstraints(bool write)
    {
        var options = new HttpStandardResilienceOptions();
        if (write)
            ApiResilience.ConfigureWrite(options);
        else
            ApiResilience.ConfigureRead(options);

        Assert.True(options.AttemptTimeout.Timeout <= options.TotalRequestTimeout.Timeout);
        Assert.True(options.CircuitBreaker.SamplingDuration >= options.AttemptTimeout.Timeout * 2);
    }

    [Fact]
    public void BothNamedClients_CanBeResolvedWithTheirResilienceHandlers()
    {
        var services = new ServiceCollection();
        services.AddHttpClient(ApiService.ReadClientName, client => client.BaseAddress = new Uri("http://localhost/"))
            .AddStandardResilienceHandler(ApiResilience.ConfigureRead);
        services.AddHttpClient(ApiService.WriteClientName, client => client.BaseAddress = new Uri("http://localhost/"))
            .AddStandardResilienceHandler(ApiResilience.ConfigureWrite);

        using var provider = services.BuildServiceProvider();
        var factory = provider.GetRequiredService<IHttpClientFactory>();

        using var readClient = factory.CreateClient(ApiService.ReadClientName);
        using var writeClient = factory.CreateClient(ApiService.WriteClientName);

        Assert.NotNull(readClient.BaseAddress);
        Assert.NotNull(writeClient.BaseAddress);
    }
}

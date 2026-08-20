using Microsoft.Extensions.Http.Resilience;

namespace RealEstate_Dapper_UI.Services;

public static class ApiResilience
{
    public static void ConfigureRead(HttpStandardResilienceOptions options)
    {
        ConfigureShared(options);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(15);
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(5);
        options.Retry.MaxRetryAttempts = 2;
    }

    // POST/PUT/DELETE idempotent olmadigi icin tekrar denenmez: bir tarafta yan etki olusup
    // yanit kaybolursa ikinci deneme mukerrer kayit uretir. Tek deneme toplam sureyi kullanir,
    // timeout ve devre kesici korumasi ise okuma tarafiyla ayni kalir.
    public static void ConfigureWrite(HttpStandardResilienceOptions options)
    {
        ConfigureShared(options);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(15);
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(14);
        options.Retry.MaxRetryAttempts = 1;
        options.Retry.Delay = TimeSpan.Zero;
        options.Retry.ShouldHandle = static _ => ValueTask.FromResult(false);
    }

    private static void ConfigureShared(HttpStandardResilienceOptions options)
    {
        options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
        options.CircuitBreaker.BreakDuration = TimeSpan.FromSeconds(30);
        options.CircuitBreaker.MinimumThroughput = 5;
    }
}

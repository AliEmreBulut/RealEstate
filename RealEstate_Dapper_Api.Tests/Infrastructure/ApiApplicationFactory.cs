using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace RealEstate_Dapper_Api.Tests.Infrastructure;

public sealed class ApiApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:ValidIssuer"] = "RealEstate.Tests",
                ["JwtSettings:ValidAudience"] = "RealEstate.Tests",
                ["JwtSettings:Key"] = "real-estate-tests-only-signing-key-32-bytes-minimum",
                ["JwtSettings:ExpireMinutes"] = "60",
                ["ConnectionStrings:connection"] =
                    "Server=127.0.0.1,1;Database=RealEstateTests;User Id=invalid;Password=invalid;TrustServerCertificate=True;Connect Timeout=1"
            });
        });
    }
}

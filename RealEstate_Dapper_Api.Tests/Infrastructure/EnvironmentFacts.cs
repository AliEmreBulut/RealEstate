using Xunit;
using Microsoft.Data.SqlClient;

namespace RealEstate_Dapper_Api.Tests.Infrastructure;

[AttributeUsage(AttributeTargets.Method)]
public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("REAL_ESTATE_TEST_CONNECTION_STRING")))
            Skip = "Gerçek SQL testi için REAL_ESTATE_TEST_CONNECTION_STRING ayarlanmalıdır.";
    }
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class IsolatedSqlServerFactAttribute : FactAttribute
{
    public IsolatedSqlServerFactAttribute()
    {
        var connectionString = Environment.GetEnvironmentVariable("REAL_ESTATE_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Skip = "Gercek SQL testi icin REAL_ESTATE_TEST_CONNECTION_STRING ayarlanmalidir.";
            return;
        }

        try
        {
            var databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
            if (!databaseName.EndsWith("Tests", StringComparison.OrdinalIgnoreCase))
                Skip = "Veri yazan concurrency testleri yalnizca adi Tests ile biten izole veritabaninda calistirilir.";
        }
        catch (ArgumentException)
        {
            Skip = "REAL_ESTATE_TEST_CONNECTION_STRING gecerli bir SQL Server baglanti dizesi degil.";
        }
    }
}

[AttributeUsage(AttributeTargets.Method)]
public class UiFactAttribute : FactAttribute
{
    public UiFactAttribute(params string[] requiredVariables)
    {
        var variables = new[] { "REAL_ESTATE_UI_BASE_URL" }.Concat(requiredVariables);
        var missing = variables.Where(name =>
            string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name))).ToArray();

        if (missing.Length > 0)
            Skip = $"UI smoke testi için şu ortam değişkenleri ayarlanmalıdır: {string.Join(", ", missing)}";
    }
}

public sealed class AdminUiFactAttribute : UiFactAttribute
{
    public AdminUiFactAttribute()
        : base("REAL_ESTATE_ADMIN_USERNAME", "REAL_ESTATE_ADMIN_PASSWORD") { }
}

public sealed class AgentUiFactAttribute : UiFactAttribute
{
    public AgentUiFactAttribute()
        : base("REAL_ESTATE_AGENT_USERNAME", "REAL_ESTATE_AGENT_PASSWORD") { }
}

public sealed class MemberUiFactAttribute : UiFactAttribute
{
    public MemberUiFactAttribute()
        : base("REAL_ESTATE_MEMBER_USERNAME", "REAL_ESTATE_MEMBER_PASSWORD") { }
}

public sealed class MemberMutationUiFactAttribute : FactAttribute
{
    public MemberMutationUiFactAttribute()
    {
        var requiredVariables = new[]
        {
            "REAL_ESTATE_UI_BASE_URL",
            "REAL_ESTATE_MEMBER_USERNAME",
            "REAL_ESTATE_MEMBER_PASSWORD",
            "REAL_ESTATE_TEST_CONNECTION_STRING"
        };
        var missing = requiredVariables.Where(name =>
            string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name))).ToArray();
        if (missing.Length > 0)
        {
            Skip = $"UI mutation testi icin su ortam degiskenleri ayarlanmalidir: {string.Join(", ", missing)}";
            return;
        }

        try
        {
            var connectionString = Environment.GetEnvironmentVariable("REAL_ESTATE_TEST_CONNECTION_STRING")!;
            var databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
            if (!databaseName.EndsWith("Tests", StringComparison.OrdinalIgnoreCase))
                Skip = "UI mutation testleri yalnizca adi Tests ile biten izole veritabaninda calistirilir.";
        }
        catch (ArgumentException)
        {
            Skip = "REAL_ESTATE_TEST_CONNECTION_STRING gecerli bir SQL Server baglanti dizesi degil.";
        }
    }
}

public sealed class PropertyRequestWorkflowUiFactAttribute : FactAttribute
{
    public PropertyRequestWorkflowUiFactAttribute()
    {
        var requiredVariables = new[]
        {
            "REAL_ESTATE_UI_BASE_URL",
            "REAL_ESTATE_ADMIN_USERNAME", "REAL_ESTATE_ADMIN_PASSWORD",
            "REAL_ESTATE_AGENT_USERNAME", "REAL_ESTATE_AGENT_PASSWORD",
            "REAL_ESTATE_MEMBER_USERNAME", "REAL_ESTATE_MEMBER_PASSWORD",
            "REAL_ESTATE_TEST_CONNECTION_STRING"
        };
        var missing = requiredVariables.Where(name =>
            string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name))).ToArray();
        if (missing.Length > 0)
        {
            Skip = $"Property request workflow testi icin su ortam degiskenleri ayarlanmalidir: {string.Join(", ", missing)}";
            return;
        }

        try
        {
            var connectionString = Environment.GetEnvironmentVariable("REAL_ESTATE_TEST_CONNECTION_STRING")!;
            var databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
            if (!databaseName.EndsWith("Tests", StringComparison.OrdinalIgnoreCase))
                Skip = "UI workflow testleri yalnizca adi Tests ile biten izole veritabaninda calistirilir.";
        }
        catch (ArgumentException)
        {
            Skip = "REAL_ESTATE_TEST_CONNECTION_STRING gecerli bir SQL Server baglanti dizesi degil.";
        }
    }
}

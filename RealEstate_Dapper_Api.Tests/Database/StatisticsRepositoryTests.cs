using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.ProductRepository;
using RealEstate_Dapper_Api.Repositories.StatisticsRepository;
using RealEstate_Dapper_Api.Tests.Infrastructure;
using Xunit;

namespace RealEstate_Dapper_Api.Tests.Database;

public sealed class StatisticsRepositoryTests
{
    [SqlServerFact]
    public async Task GetFilteredProducts_ReturnsSeededListing()
    {
        await using var connection = await OpenConnectionAsync();
        var queryService = new ProductQueryService(CreateContext());

        var products = await queryService.GetFilteredProductsAsync(
            null, null, null, null, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null);

        Assert.Contains(products, product => product.Title == "Concurrency Test Ilani");
    }

    [IsolatedSqlServerFact]
    public async Task GetDashboardStatisticsAsync_MatchesIndividualQueries()
    {
        await using var connection = await OpenConnectionAsync();
        var repository = new StatisticsRepository(CreateContext());

        var dashboard = await repository.GetDashboardStatisticsAsync();

        Assert.Equal(await repository.ActiveCategoryCount(), dashboard.ActiveCategoryCount);
        Assert.Equal(await repository.ActiveEmployeeCount(), dashboard.ActiveEmployeeCount);
        Assert.Equal(await repository.AverageProductPriceByRent(), dashboard.AverageProductPriceByRent);
        Assert.Equal(await repository.AverageProductPriceBySale(), dashboard.AverageProductPriceBySale);
        Assert.Equal(await repository.AverageRoomCount(), dashboard.AverageRoomCount);
        Assert.Equal(await repository.CategoryNameByMaxProductCount(), dashboard.CategoryNameByMaxProductCount);
        Assert.Equal(await repository.CityNameByMaxProductCount(), dashboard.CityNameByMaxProductCount);
        Assert.Equal(await repository.DifferentCityCount(), dashboard.DifferentCityCount);
        Assert.Equal(await repository.EmployeeNameByMaxProductCount(), dashboard.EmployeeNameByMaxProductCount);
        Assert.Equal(await repository.LastProductPrice(), dashboard.LastProductPrice);
        Assert.Equal(await repository.NewestBuildingYear(), dashboard.NewestBuildingYear);
        Assert.Equal(await repository.OldestBuildingYear(), dashboard.OldestBuildingYear);
        Assert.Equal(await repository.PassiveCategoryCount(), dashboard.PassiveCategoryCount);
        Assert.Equal(await repository.ProductCount(), dashboard.ProductCount);
    }

    [IsolatedSqlServerFact]
    public async Task AverageProductPrice_MatchesCanonicalProductTypes()
    {
        await using var connection = await OpenConnectionAsync();
        var repository = new StatisticsRepository(CreateContext());

        var agentId = await CreateAgentAsync(connection);
        var categoryId = await GetOrCreateCategoryAsync(connection);
        var marker = $"Istatistik Testi {Guid.NewGuid():N}";

        try
        {
            await InsertProductAsync(connection, $"{marker} 1", ProductType.Sale, 4_000_000m, categoryId, agentId);
            await InsertProductAsync(connection, $"{marker} 2", ProductType.Rent, 30_000m, categoryId, agentId);

            var saleAverage = await repository.AverageProductPriceBySale();
            var rentAverage = await repository.AverageProductPriceByRent();

            Assert.True(saleAverage > 0, "Satılık ortalaması sıfır dönmemeli.");
            Assert.True(rentAverage > 0, "Kiralık ortalaması sıfır dönmemeli.");
            Assert.Equal(await ExpectedAverageAsync(connection, ProductType.Sale), saleAverage);
            Assert.Equal(await ExpectedAverageAsync(connection, ProductType.Rent), rentAverage);
        }
        finally
        {
            await connection.ExecuteAsync(
                """
                DELETE FROM ProductDetails WHERE ProductID IN (SELECT ProductID FROM Product WHERE Title LIKE @pattern);
                DELETE FROM Product WHERE Title LIKE @pattern;
                DELETE FROM AppUser WHERE UserId=@agentId;
                """,
                new { pattern = $"{marker}%", agentId });
        }
    }

    private static Task<decimal> ExpectedAverageAsync(SqlConnection connection, string type) =>
        connection.ExecuteScalarAsync<decimal>(
            """
            SELECT ISNULL(AVG(p.Price), 0)
            FROM Product p
            INNER JOIN Category c ON c.CategoryID = p.CategoryID
            WHERE p.Type = @type;
            """,
            new { type });

    private static Task InsertProductAsync(
        SqlConnection connection, string title, string type, decimal price, int categoryId, int agentId) =>
        connection.ExecuteAsync(
            """
            INSERT INTO Product (Title, Price, City, District, CategoryID, Type, IsApproved,
                                 AppUserId, InitialAgentId, PortfolioNo)
            VALUES (@title, @price, N'İstanbul', N'Kadıköy', @categoryId, @type, 1,
                    @agentId, @agentId, LEFT(CONCAT(N'STAT-', REPLACE(CAST(NEWID() AS NVARCHAR(36)), '-', '')), 20));
            """,
            new { title, price, categoryId, type, agentId });

    private static Context CreateContext()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:connection"] = ConnectionString()
            }).Build();
        return new Context(configuration);
    }

    private static async Task<SqlConnection> OpenConnectionAsync()
    {
        var connection = new SqlConnection(ConnectionString());
        await connection.OpenAsync();
        return connection;
    }

    private static string ConnectionString() =>
        Environment.GetEnvironmentVariable("REAL_ESTATE_TEST_CONNECTION_STRING")!;

    private static async Task<int> CreateAgentAsync(SqlConnection connection)
    {
        var username = $"stat_{Guid.NewGuid():N}"[..20];
        return await connection.QuerySingleAsync<int>(
            """
            INSERT INTO AppUser (Username, Password, RoleType, IsActive, NameSurname, Email)
            VALUES (@username, 'hash123', @roleType, 1, N'İstatistik Danışmanı', CONCAT(@username, '@test.com'));
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """,
            new { username, roleType = (byte)RoleType.Agent });
    }

    private static async Task<int> GetOrCreateCategoryAsync(SqlConnection connection)
    {
        var categoryId = await connection.ExecuteScalarAsync<int?>(
            "SELECT TOP (1) CategoryID FROM Category WHERE CategoryStatus = 1");
        if (categoryId is > 0)
            return categoryId.Value;

        return await connection.QuerySingleAsync<int>(
            """
            INSERT INTO Category (CategoryName, CategoryStatus) VALUES (N'Daire', 1);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """);
    }
}

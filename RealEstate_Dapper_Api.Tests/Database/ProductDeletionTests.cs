using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.FavoriteRepository;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;
using RealEstate_Dapper_Api.Repositories.ProductRepository;
using RealEstate_Dapper_Api.Tests.Infrastructure;
using Xunit;

namespace RealEstate_Dapper_Api.Tests.Database;

public sealed class ProductDeletionTests
{
    [IsolatedSqlServerFact]
    public async Task DeleteProduct_RemovesFavoritedProduct_AndItsDependentRows()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var productRepository = new ProductRepository(context, new NotificationRepository(context));
        var favoriteRepository = new FavoriteRepository(context);

        var agentId = await CreateTestUserAsync(connection, RoleType.Agent, isActive: true);
        var memberId = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);
        var categoryId = await GetOrCreateCategoryAsync(connection);
        var title = $"Favorili Silme Testi {Guid.NewGuid():N}";
        int productId = 0;

        try
        {
            await productRepository.CreateProduct(new CreateProductDto
            {
                Title = title,
                Price = 1_500_000m,
                City = "İstanbul",
                District = "Kadıköy",
                CoverImage = "cover.jpg",
                Description = "Silme testi ilanı",
                Type = "Satılık",
                CategoryID = categoryId,
                AppUserId = agentId,
                Address = "Kadıköy, İstanbul",
                IsApproved = true,
                Images = new List<string> { "/image-1.jpg", "/image-2.jpg" }
            });

            productId = await connection.ExecuteScalarAsync<int>(
                "SELECT ProductID FROM Product WHERE Title=@title", new { title });

            await favoriteRepository.AddFavoriteAsync(memberId, productId);
            Assert.True(await favoriteRepository.IsFavoriteAsync(memberId, productId));

            await productRepository.DeleteProduct(productId);

            Assert.Equal(0, await CountAsync(connection, "Product", "ProductID", productId));
            Assert.Equal(0, await CountAsync(connection, "Favorites", "ProductId", productId));
            Assert.Equal(0, await CountAsync(connection, "ProductImage", "ProductID", productId));
            Assert.Equal(0, await CountAsync(connection, "ProductDetails", "ProductID", productId));
        }
        finally
        {
            await connection.ExecuteAsync(
                """
                DELETE FROM Favorites WHERE ProductId=@productId OR AppUserId IN (@agentId, @memberId);
                DELETE FROM ProductImage WHERE ProductID=@productId;
                DELETE FROM ProductDetails WHERE ProductID=@productId;
                DELETE FROM ProductAssignmentHistory WHERE ProductId=@productId;
                DELETE FROM Product WHERE ProductID=@productId;
                DELETE FROM AppUser WHERE UserId IN (@agentId, @memberId);
                """,
                new { productId, agentId, memberId });
        }
    }

    private static Task<int> CountAsync(SqlConnection connection, string table, string column, int productId) =>
        connection.ExecuteScalarAsync<int>(
            $"SELECT COUNT(1) FROM {table} WHERE {column}=@productId", new { productId });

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

    private static async Task<int> CreateTestUserAsync(SqlConnection connection, RoleType role, bool isActive)
    {
        var username = $"del_{role}_{Guid.NewGuid():N}"[..20];
        return await connection.QuerySingleAsync<int>(
            """
            INSERT INTO AppUser (Username, Password, RoleType, IsActive, NameSurname, Email)
            VALUES (@username, 'hash123', @roleType, @isActive, @name, CONCAT(@username, '@test.com'));
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """,
            new { username, roleType = (byte)role, isActive, name = $"{role} User" });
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

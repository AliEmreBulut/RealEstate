using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;
using RealEstate_Dapper_Api.Repositories.ProductRepository;
using RealEstate_Dapper_Api.Repositories.PropertyRequestRepository;
using RealEstate_Dapper_Api.Tests.Infrastructure;
using Xunit;

namespace RealEstate_Dapper_Api.Tests.Database;

// Atama aninda taslak ilan olusur ve talep 'Assigned' durumunda kalir. Danisman bu taslagi
// kaydettiginde talep otomatik 'Reviewing'e gecmemelidir; onaya gonderme ayri bir adimdir.
public sealed class PropertyRequestStatusTransitionTests
{
    [IsolatedSqlServerFact]
    public async Task SavingDraftProduct_WhileRequestIsAssigned_DoesNotSkipContactStages()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepository = new NotificationRepository(context);
        var requestRepository = new PropertyRequestRepository(context, notificationRepository);
        var productRepository = new ProductRepository(context, notificationRepository);

        var adminId = await CreateUserAsync(connection, RoleType.Admin);
        var agentId = await CreateUserAsync(connection, RoleType.Agent);
        var memberId = await CreateUserAsync(connection, RoleType.Member);
        var categoryId = await GetOrCreateCategoryAsync(connection);
        var submissionKey = Guid.NewGuid();

        try
        {
            await requestRepository.CreatePropertyRequestAsync(new CreatePropertyRequestDto
            {
                SubmissionKey = submissionKey,
                AppUserId = memberId,
                CategoryID = categoryId,
                NameSurname = "Süreç Atlama Testi",
                Email = "transition-test@example.invalid",
                PhoneNumber = "05550009988",
                Title = $"Süreç Testi {submissionKey:N}",
                Description = "Açıklama",
                Price = 2_000_000,
                City = "İstanbul",
                District = "Kadıköy"
            });

            var requestId = await connection.ExecuteScalarAsync<int>(
                "SELECT PropertyRequestId FROM PropertyRequest WHERE SubmissionKey=@submissionKey",
                new { submissionKey });

            await requestRepository.AssignAsync(requestId, new AssignPropertyRequestDto
            {
                AgentId = agentId,
                CustomerMessage = "Danışmanınız atandı."
            }, adminId);

            var assigned = await connection.QuerySingleAsync<RequestState>(
                "SELECT Status, ConvertedProductId FROM PropertyRequest WHERE PropertyRequestId=@requestId",
                new { requestId });
            Assert.Equal("Assigned", assigned.Status);
            Assert.NotNull(assigned.ConvertedProductId);

            var productId = assigned.ConvertedProductId!.Value;

            // Danisman henuz musteriyle gorusmeden taslak ilani kaydediyor.
            await productRepository.UpdateProduct(DraftUpdate(productId, categoryId, agentId), agentId);

            var afterFirstSave = await connection.ExecuteScalarAsync<string>(
                "SELECT Status FROM PropertyRequest WHERE PropertyRequestId=@requestId", new { requestId });
            Assert.Equal("Assigned", afterFirstSave);

            var reviewingHistory = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM PropertyRequestStatusHistory WHERE PropertyRequestId=@requestId AND NewStatus='Reviewing'",
                new { requestId });
            Assert.Equal(0, reviewingHistory);

            // Normal surec islediginde ('Preparing') taslak kaydetmek durumu degistirmemeli.
            await requestRepository.UpdateProgressAsync(requestId, new UpdatePropertyRequestProgressDto
            {
                Status = "ContactAttempted",
                CustomerMessage = "Müşteri arandı."
            }, agentId, isAdmin: false);
            await requestRepository.UpdateProgressAsync(requestId, new UpdatePropertyRequestProgressDto
            {
                Status = "Preparing",
                CustomerMessage = "İlan hazırlanıyor."
            }, agentId, isAdmin: false);

            await productRepository.UpdateProduct(DraftUpdate(productId, categoryId, agentId), agentId);

            var afterPreparingSave = await connection.ExecuteScalarAsync<string>(
                "SELECT Status FROM PropertyRequest WHERE PropertyRequestId=@requestId", new { requestId });
            Assert.Equal("Preparing", afterPreparingSave);

            reviewingHistory = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM PropertyRequestStatusHistory WHERE PropertyRequestId=@requestId AND NewStatus='Reviewing'",
                new { requestId });
            Assert.Equal(0, reviewingHistory);

            await requestRepository.SubmitForApprovalAsync(requestId, agentId);

            var afterSubmit = await connection.ExecuteScalarAsync<string>(
                "SELECT Status FROM PropertyRequest WHERE PropertyRequestId=@requestId", new { requestId });
            Assert.Equal("Reviewing", afterSubmit);
        }
        finally
        {
            await CleanupAsync(connection, memberId, adminId, agentId);
        }
    }

    private static UpdateProductDto DraftUpdate(int productId, int categoryId, int agentId) => new()
    {
        ProductID = productId,
        Title = "Taslak İlan Başlığı",
        Price = 2_000_000m,
        City = "İstanbul",
        District = "Kadıköy",
        CoverImage = "cover.jpg",
        Description = "Taslak açıklama",
        Type = ProductType.Sale,
        CategoryID = categoryId,
        AppUserId = agentId,
        Address = "Kadıköy, İstanbul",
        IsApproved = false
    };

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

    private static async Task<int> CreateUserAsync(SqlConnection connection, RoleType role)
    {
        var username = $"tr_{role}_{Guid.NewGuid():N}"[..20];
        return await connection.QuerySingleAsync<int>(
            """
            INSERT INTO AppUser (Username, Password, RoleType, IsActive, NameSurname, Email)
            VALUES (@username, 'hash123', @roleType, 1, @name, CONCAT(@username, '@test.com'));
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """,
            new { username, roleType = (byte)role, name = $"{role} User" });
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

    private static async Task CleanupAsync(SqlConnection connection, params int[] userIds)
    {
        await connection.ExecuteAsync("DELETE FROM Notification WHERE RecipientUserId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM ProductAssignmentHistory WHERE ChangedByUserId IN @userIds OR FromAppUserId IN @userIds OR ToAppUserId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM PropertyRequestStatusHistory WHERE ChangedByUserId IN @userIds OR PropertyRequestId IN (SELECT PropertyRequestId FROM PropertyRequest WHERE AppUserId IN @userIds OR AssignedAgentId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("UPDATE PropertyRequest SET ConvertedProductId = NULL WHERE AppUserId IN @userIds OR AssignedAgentId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM Favorites WHERE ProductId IN (SELECT ProductID FROM Product WHERE AppUserId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("DELETE FROM ProductImage WHERE ProductID IN (SELECT ProductID FROM Product WHERE AppUserId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("DELETE FROM ProductDetails WHERE ProductID IN (SELECT ProductID FROM Product WHERE AppUserId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("DELETE FROM PropertyRequest WHERE AppUserId IN @userIds OR AssignedAgentId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM Product WHERE AppUserId IN @userIds OR InitialAgentId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM AppUser WHERE UserId IN @userIds", new { userIds });
    }

    private sealed class RequestState
    {
        public string Status { get; set; } = string.Empty;
        public int? ConvertedProductId { get; set; }
    }
}

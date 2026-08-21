using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.FavoriteRepository;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;
using RealEstate_Dapper_Api.Repositories.PropertyRequestRepository;
using RealEstate_Dapper_Api.Tests.Infrastructure;

namespace RealEstate_Dapper_Api.Tests.Database;

public sealed class ConcurrencyIntegrityTests
{
    [SqlServerFact]
    public async Task StandaloneBaseline_HasExpectedSchemaSurface()
    {
        await using var connection = await OpenConnectionAsync();
        var tableNames = (await connection.QueryAsync<string>(
            "SELECT name FROM sys.tables WHERE is_ms_shipped=0"))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
        var expectedTables = new[]
        {
            "AppUser", "BottomGrid", "Category", "Contact", "Favorites", "Notification", "PopularLocation",
            "Product", "ProductAssignmentHistory", "ProductDetails", "ProductImage",
            "PropertyRequest", "PropertyRequestStatusHistory", "Service", "Testimonial",
            "UserStatusHistory", "WhoWeAreDetail"
        }.OrderBy(name => name, StringComparer.Ordinal).ToArray();
        Assert.Equal(expectedTables, tableNames);

        var counts = await connection.QuerySingleAsync<SchemaCounts>(
            """
            SELECT
                (SELECT COUNT(*) FROM sys.columns c
                 INNER JOIN sys.tables t ON t.object_id=c.object_id WHERE t.is_ms_shipped=0) AS Columns,
                (SELECT COUNT(*) FROM sys.foreign_keys WHERE is_ms_shipped=0) AS ForeignKeys,
                (SELECT COUNT(*) FROM sys.check_constraints WHERE is_ms_shipped=0) AS Checks,
                (SELECT COUNT(*) FROM sys.indexes i
                 INNER JOIN sys.tables t ON t.object_id=i.object_id
                 WHERE t.is_ms_shipped=0 AND i.name IS NOT NULL) AS Indexes;
            """);
        Assert.Equal(154, counts.Columns);
        Assert.Equal(20, counts.ForeignKeys);
        Assert.Equal(3, counts.Checks);
        Assert.Equal(45, counts.Indexes);
    }

    [SqlServerFact]
    public async Task RequiredUniqueIndexes_AreInstalled()
    {
        await using var connection = await OpenConnectionAsync();
        var indexes = (await connection.QueryAsync<(string TableName, string IndexName, bool IsUnique)>(
            """
            SELECT OBJECT_NAME(object_id) AS TableName, name AS IndexName, is_unique AS IsUnique
            FROM sys.indexes
            WHERE name IN (
                'UX_Favorites_AppUserId_ProductId', 'UQ_Favorites_AppUser_Product',
                'UX_AppUser_Email', 'UX_PropertyRequest_SubmissionKey', 'UX_Notification_DeduplicationKey');
            """)).ToDictionary(row => row.IndexName, StringComparer.OrdinalIgnoreCase);

        Assert.Contains(indexes, pair =>
            pair.Value.TableName == "Favorites"
            && pair.Value.IsUnique
            && pair.Key is "UX_Favorites_AppUserId_ProductId" or "UQ_Favorites_AppUser_Product");
        Assert.True(indexes["UX_AppUser_Email"].IsUnique);
        Assert.True(indexes["UX_PropertyRequest_SubmissionKey"].IsUnique);
        Assert.True(indexes["UX_Notification_DeduplicationKey"].IsUnique);
    }

    [IsolatedSqlServerFact]
    public async Task ConcurrentFavoriteAdds_LeaveExactlyOneRow()
    {
        await using var connection = await OpenConnectionAsync();
        var pair = await connection.QuerySingleOrDefaultAsync<FavoritePair>(
            """
            SELECT TOP (1) u.UserId, p.ProductID
            FROM AppUser u
            CROSS JOIN Product p
            WHERE u.RoleType = 2 AND u.IsActive = 1
              AND NOT EXISTS (
                  SELECT 1 FROM Favorites f
                  WHERE f.AppUserId = u.UserId AND f.ProductId = p.ProductID)
            ORDER BY u.UserId, p.ProductID;
            """);
        Assert.NotNull(pair);

        var repository = new FavoriteRepository(CreateContext());
        try
        {
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var tasks = Enumerable.Range(0, 20).Select(async _ =>
            {
                await gate.Task;
                await repository.AddFavoriteAsync(pair.UserId, pair.ProductID);
            }).ToArray();

            gate.SetResult();
            await Task.WhenAll(tasks);

            var count = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Favorites WHERE AppUserId=@UserId AND ProductId=@ProductID", pair);
            Assert.Equal(1, count);
        }
        finally
        {
            await connection.ExecuteAsync(
                "DELETE FROM Favorites WHERE AppUserId=@UserId AND ProductId=@ProductID", pair);
        }
    }

    [IsolatedSqlServerFact]
    public async Task ConcurrentPropertyRequestSubmissions_CreateOneRequestAndOneInitialHistory()
    {
        await using var connection = await OpenConnectionAsync();
        var seed = await connection.QuerySingleOrDefaultAsync<RequestSeed>(
            """
            SELECT TOP (1) u.UserId, c.CategoryID
            FROM AppUser u
            CROSS JOIN Category c
            WHERE u.RoleType = 2 AND u.IsActive = 1 AND c.CategoryStatus = 1
            ORDER BY u.UserId, c.CategoryID;
            """);
        Assert.NotNull(seed);

        var submissionKey = Guid.NewGuid();
        var marker = $"concurrency-{submissionKey:N}";
        var dto = new CreatePropertyRequestDto
        {
            SubmissionKey = submissionKey,
            AppUserId = seed.UserId,
            CategoryID = seed.CategoryID,
            NameSurname = "Concurrency Test",
            Email = "concurrency-test@example.invalid",
            PhoneNumber = "0000000000",
            Title = marker,
            Description = marker,
            Price = 1,
            City = "Test",
            District = "Test"
        };
        var requestContext = CreateContext();
        var repository = new PropertyRequestRepository(requestContext, new NotificationRepository(requestContext));

        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var tasks = Enumerable.Range(0, 10).Select(async _ =>
            {
                await gate.Task;
                return await repository.CreatePropertyRequestAsync(dto);
            }).ToArray();

            gate.SetResult();
            var results = await Task.WhenAll(tasks).WaitAsync(cts.Token);

            var requestIds = (await connection.QueryAsync<int>(
                "SELECT PropertyRequestId FROM PropertyRequest WHERE SubmissionKey=@submissionKey",
                new { submissionKey })).ToArray();
            Assert.Single(requestIds);
            Assert.Equal(1, results.Count(created => created));

            var historyCount = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM PropertyRequestStatusHistory WHERE PropertyRequestId=@id",
                new { id = requestIds[0] });
            Assert.Equal(1, historyCount);
        }
        finally
        {
            await connection.ExecuteAsync(
                """
                DELETE h FROM PropertyRequestStatusHistory h
                INNER JOIN PropertyRequest r ON r.PropertyRequestId=h.PropertyRequestId
                WHERE r.SubmissionKey=@submissionKey;
                DELETE FROM PropertyRequest WHERE SubmissionKey=@submissionKey;
                """,
                new { submissionKey });
        }
    }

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

    private sealed class FavoritePair
    {
        public int UserId { get; init; }
        public int ProductID { get; init; }
    }

    private sealed class RequestSeed
    {
        public int UserId { get; init; }
        public int CategoryID { get; init; }
    }

    private sealed class SchemaCounts
    {
        public int Columns { get; init; }
        public int ForeignKeys { get; init; }
        public int Checks { get; init; }
        public int Indexes { get; init; }
    }
}

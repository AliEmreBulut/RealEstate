using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;
using RealEstate_Dapper_Api.Dtos.LoginDtos;
using RealEstate_Dapper_Api.Controllers;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.AuthRepository;
using RealEstate_Dapper_Api.Repositories.EmployeeRepository;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;
using RealEstate_Dapper_Api.Repositories.ProductImageRepository;
using RealEstate_Dapper_Api.Repositories.ProductRepository;
using RealEstate_Dapper_Api.Tests.Infrastructure;
using RealEstate_Dapper_Api.Tools;
using Microsoft.AspNetCore.Mvc;

namespace RealEstate_Dapper_Api.Tests.Database;

public sealed class StageZeroSecurityDatabaseTests
{
    [IsolatedSqlServerFact]
    public async Task EmployeeInvitation_IsSingleUse_AndNeverUsesKnownDefaultPassword()
    {
        var marker = Guid.NewGuid().ToString("N");
        var email = $"invite-{marker}@example.invalid";
        var repository = new EmployeeRepository(CreateContext());
        var invitation = await repository.CreateEmployee(new CreateEmployeeDto
        {
            Name = "Invite Test Agent",
            Title = "Danışman",
            Mail = email,
            PhoneNumber = "5550000099",
            ImageUrl = "/images/test-agent.jpg"
        });

        await using var connection = await OpenConnectionAsync();
        try
        {
            var pending = await connection.QuerySingleAsync<InvitationState>(
                """
                SELECT IsActive, Password, PasswordSetupTokenHash, PasswordSetupExpiresAt
                FROM AppUser WHERE UserId=@employeeId;
                """,
                new { invitation.EmployeeId });
            Assert.False(pending.IsActive);
            Assert.False(BCrypt.Net.BCrypt.Verify("123456", pending.Password));
            Assert.NotNull(pending.PasswordSetupTokenHash);
            Assert.True(pending.PasswordSetupExpiresAt > DateTime.UtcNow);

            const string strongPassword = "InviteOnly-2026!Strong";
            var request = new AcceptEmployeeInvitationDto
            {
                Token = invitation.Token,
                Password = strongPassword,
                ConfirmPassword = strongPassword
            };
            await repository.AcceptInvitationAsync(request);

            var active = await connection.QuerySingleAsync<InvitationState>(
                """
                SELECT IsActive, Password, PasswordSetupTokenHash, PasswordSetupExpiresAt
                FROM AppUser WHERE UserId=@employeeId;
                """,
                new { invitation.EmployeeId });
            Assert.True(active.IsActive);
            Assert.True(BCrypt.Net.BCrypt.Verify(strongPassword, active.Password));
            Assert.Null(active.PasswordSetupTokenHash);
            Assert.Null(active.PasswordSetupExpiresAt);

            await Assert.ThrowsAsync<ArgumentException>(() => repository.AcceptInvitationAsync(request));

            var renewed = await repository.RenewInvitationAsync(invitation.EmployeeId);
            var resetPending = await connection.QuerySingleAsync<InvitationState>(
                """
                SELECT IsActive, Password, PasswordSetupTokenHash, PasswordSetupExpiresAt
                FROM AppUser WHERE UserId=@employeeId;
                """,
                new { invitation.EmployeeId });
            Assert.False(resetPending.IsActive);
            Assert.NotEqual(invitation.Token, renewed.Token);

            const string renewedPassword = "Renewed-2026!Strong";
            await repository.AcceptInvitationAsync(new AcceptEmployeeInvitationDto
            {
                Token = renewed.Token,
                Password = renewedPassword,
                ConfirmPassword = renewedPassword
            });
            var renewedHash = await connection.ExecuteScalarAsync<string>(
                "SELECT Password FROM AppUser WHERE UserId=@employeeId",
                new { invitation.EmployeeId });
            Assert.True(BCrypt.Net.BCrypt.Verify(renewedPassword, renewedHash));
        }
        finally
        {
            await connection.ExecuteAsync(
                "DELETE FROM AppUser WHERE UserId=@employeeId",
                new { invitation.EmployeeId });
        }
    }

    [IsolatedSqlServerFact]
    public async Task Login_RejectsLegacyAgentDefaultPassword()
    {
        var username = $"legacy-{Guid.NewGuid():N}@example.invalid";
        await using var connection = await OpenConnectionAsync();
        var userId = await connection.ExecuteScalarAsync<int>(
            """
            INSERT INTO AppUser (Username, Password, Email, RoleType, IsActive)
            OUTPUT INSERTED.UserId
            VALUES (@username, @password, @username, 3, 1);
            """,
            new
            {
                username,
                password = BCrypt.Net.BCrypt.HashPassword("123456")
            });

        try
        {
            var settings = new JwtSettings
            {
                ValidIssuer = "RealEstate.Tests",
                ValidAudience = "RealEstate.Tests",
                Key = "real-estate-tests-only-signing-key-32-bytes-minimum",
                ExpireMinutes = 60
            };
            var controller = new LoginController(
                new AuthRepository(CreateContext()),
                new JwtTokenGenerator(settings));
            var response = await controller.SignIn(new CreateLoginDto
            {
                Username = username,
                Password = "123456"
            });

            var result = Assert.IsType<ObjectResult>(response);
            Assert.Equal(403, result.StatusCode);
        }
        finally
        {
            await connection.ExecuteAsync("DELETE FROM AppUser WHERE UserId=@userId", new { userId });
        }
    }

    [IsolatedSqlServerFact]
    public async Task PublicProductQueries_HideDraftDetailsListsAndImages()
    {
        await using var connection = await OpenConnectionAsync();
        var seed = await connection.QuerySingleAsync<ProductSeed>(
            """
            SELECT TOP (1) u.UserId, c.CategoryID
            FROM AppUser u CROSS JOIN Category c
            WHERE u.RoleType=3 AND u.IsActive=1 AND c.CategoryStatus=1;
            """);
        var marker = $"D-{Guid.NewGuid():N}"[..20];
        var productId = await connection.ExecuteScalarAsync<int>(
            """
            INSERT INTO Product
                (Title, Price, CategoryID, IsApproved, AppUserId, PortfolioNo, InitialAgentId)
            OUTPUT INSERTED.ProductID
            VALUES (@marker, 1, @CategoryID, 0, @UserId, @marker, @UserId);
            """,
            new { marker, seed.CategoryID, seed.UserId });
        await connection.ExecuteAsync(
            "INSERT INTO ProductImage (ProductID, ImageUrl) VALUES (@productId, '/draft-secret.jpg')",
            new { productId });

        try
        {
            var queryService = new ProductQueryService(CreateContext());
            var productContext = CreateContext();
            var productRepository = new ProductRepository(productContext, new NotificationRepository(productContext));
            var imageRepository = new ProductImageRepository(CreateContext());

            var publicList = await queryService.GetAllProductAsync(1, 1000, approvedOnly: true);
            var adminList = await queryService.GetAllProductAsync(1, 1000, approvedOnly: false);
            Assert.DoesNotContain(publicList.Items, item => item.ProductID == productId);
            Assert.Contains(adminList.Items, item => item.ProductID == productId);
            Assert.Null(await productRepository.GetIdProduct(productId, approvedOnly: true));
            Assert.NotNull(await productRepository.GetIdProduct(productId, approvedOnly: false));
            Assert.Empty(await imageRepository.GetProductImageByProductIdAsync(productId));
        }
        finally
        {
            await connection.ExecuteAsync(
                """
                DELETE FROM ProductImage WHERE ProductID=@productId;
                DELETE FROM Product WHERE ProductID=@productId;
                """,
                new { productId });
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

    private sealed class InvitationState
    {
        public bool IsActive { get; set; }
        public string Password { get; set; } = string.Empty;
        public byte[]? PasswordSetupTokenHash { get; set; }
        public DateTime? PasswordSetupExpiresAt { get; set; }
    }

    private sealed class ProductSeed
    {
        public int UserId { get; set; }
        public int CategoryID { get; set; }
    }
}

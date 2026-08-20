using System.Globalization;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealEstate_Dapper_Api.Dtos.NotificationDtos;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.FavoriteRepository;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;
using RealEstate_Dapper_Api.Repositories.ProductRepository;
using RealEstate_Dapper_Api.Repositories.PropertyRequestRepository;
using RealEstate_Dapper_Api.Tests.Infrastructure;
using Xunit;

namespace RealEstate_Dapper_Api.Tests.Database;

public sealed class NotificationModuleTests
{
    [IsolatedSqlServerFact]
    public async Task Scenario01_02_PropertyRequest_Creation_SendsNotificationToActiveAdminsOnly()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepo = new NotificationRepository(context);
        var requestRepo = new PropertyRequestRepository(context, notificationRepo);

        // Aktif ve pasif admin olustur
        var activeAdminId = await CreateTestUserAsync(connection, RoleType.Admin, isActive: true);
        var inactiveAdminId = await CreateTestUserAsync(connection, RoleType.Admin, isActive: false);
        var memberId = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);
        var categoryId = await GetOrCreateCategoryAsync(connection);

        var submissionKey = Guid.NewGuid();
        var dto = new CreatePropertyRequestDto
        {
            SubmissionKey = submissionKey,
            AppUserId = memberId,
            CategoryID = categoryId,
            NameSurname = "Admin Notification Test",
            Email = "admin-notif-test@example.com",
            PhoneNumber = "05550001122",
            Title = $"Lüks Daire {submissionKey:N}",
            Description = "Açıklama",
            Price = 5000000,
            City = "İstanbul",
            District = "Kadıköy"
        };

        try
        {
            var created = await requestRepo.CreatePropertyRequestAsync(dto);
            Assert.True(created);

            var requestId = await connection.ExecuteScalarAsync<int>(
                "SELECT PropertyRequestId FROM PropertyRequest WHERE SubmissionKey=@submissionKey", new { submissionKey });

            // 1. Aktif admin bildirim aldi
            var activeAdminNotifs = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@activeAdminId AND EntityType='PropertyRequest' AND EntityId=@requestId",
                new { activeAdminId, requestId })).ToList();
            Assert.Single(activeAdminNotifs);
            Assert.Equal("PropertyRequestCreated", activeAdminNotifs[0].Type);
            Assert.False(activeAdminNotifs[0].IsRead);
            Assert.Equal("/AdminPropertyRequest/Index", activeAdminNotifs[0].ActionUrl);

            // 2. Pasif admin bildirim almadi
            var inactiveAdminNotifs = await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@inactiveAdminId AND EntityType='PropertyRequest' AND EntityId=@requestId",
                new { inactiveAdminId, requestId });
            Assert.Empty(inactiveAdminNotifs);
        }
        finally
        {
            await CleanupUserAndRequestsAsync(connection, memberId, activeAdminId, inactiveAdminId);
        }
    }

    [IsolatedSqlServerFact]
    public async Task Scenario03_PropertyRequest_TransactionRollback_DoesNotCreateNotifications()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepo = new NotificationRepository(context);

        var adminId = await CreateTestUserAsync(connection, RoleType.Admin, isActive: true);
        var memberId = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);

        var testKey = $"test_rollback_{Guid.NewGuid():N}";
        try
        {
            // Transaction acip iceride bildirim yazip sonra rollback yapalim
            await using (var transConn = new SqlConnection(ConnectionString()))
            {
                await transConn.OpenAsync();
                await using var transaction = transConn.BeginTransaction();

                await notificationRepo.InsertNotificationAsync(transConn, transaction, new NotificationInsertModel
                {
                    RecipientUserId = adminId,
                    Type = NotificationType.PropertyRequestCreated,
                    Title = "Rollback Test",
                    Message = "Bu mesaj kaydedilmemeli",
                    EntityType = "PropertyRequest",
                    EntityId = 999999,
                    ActionUrl = "/AdminPropertyRequest/Index",
                    DeduplicationKey = testKey
                });

                transaction.Rollback();
            }

            var count = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Notification WHERE DeduplicationKey=@testKey", new { testKey });
            Assert.Equal(0, count);
        }
        finally
        {
            await CleanupUserAndRequestsAsync(connection, memberId, adminId);
        }
    }

    [IsolatedSqlServerFact]
    public async Task Scenario04_05_06_PropertyRequest_Assign_And_Reassign_Behavior()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepo = new NotificationRepository(context);
        var requestRepo = new PropertyRequestRepository(context, notificationRepo);

        var adminId = await CreateTestUserAsync(connection, RoleType.Admin, isActive: true);
        var agent1Id = await CreateTestUserAsync(connection, RoleType.Agent, isActive: true);
        var agent2Id = await CreateTestUserAsync(connection, RoleType.Agent, isActive: true);
        var memberId = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);
        var categoryId = await GetOrCreateCategoryAsync(connection);

        var submissionKey = Guid.NewGuid();
        var createDto = new CreatePropertyRequestDto
        {
            SubmissionKey = submissionKey,
            AppUserId = memberId,
            CategoryID = categoryId,
            NameSurname = "Assign Test",
            Email = "assign-test@example.com",
            PhoneNumber = "05551112233",
            Title = $"Atama Testi {submissionKey:N}",
            Description = "Atama açıklaması",
            Price = 3000000,
            City = "İzmir",
            District = "Bornova"
        };

        try
        {
            await requestRepo.CreatePropertyRequestAsync(createDto);
            var requestId = await connection.ExecuteScalarAsync<int>(
                "SELECT PropertyRequestId FROM PropertyRequest WHERE SubmissionKey=@submissionKey", new { submissionKey });

            // 4. Danışman 1 atandı -> Danışman 1 ve Üye bildirim almalı
            await requestRepo.AssignAsync(requestId, new AssignPropertyRequestDto
            {
                AgentId = agent1Id,
                CustomerMessage = "Danışman 1 atandı.",
                InternalNote = "Gizli not 1"
            }, adminId);

            var agent1Notifs = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@agent1Id AND EntityType='PropertyRequest' AND EntityId=@requestId",
                new { agent1Id, requestId })).ToList();
            Assert.Single(agent1Notifs);
            Assert.Equal("PropertyRequestAssigned", agent1Notifs[0].Type);
            Assert.Equal("/EstateAgent/AssignedRequests/Index", agent1Notifs[0].ActionUrl);

            var memberNotifs = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@memberId AND EntityType='PropertyRequest' AND EntityId=@requestId AND Type='PropertyRequestAssigned'",
                new { memberId, requestId })).ToList();
            Assert.Single(memberNotifs);
            Assert.Equal("/Profile/Index#v-pills-requests", memberNotifs[0].ActionUrl);

            // 5. Aynı danışmana tekrar atama duplicate üretmemeli
            await requestRepo.AssignAsync(requestId, new AssignPropertyRequestDto
            {
                AgentId = agent1Id,
                CustomerMessage = "Tekrar aynı danışman.",
                InternalNote = "Gizli not tekrar"
            }, adminId);

            var agent1CountAfterRepeat = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Notification WHERE RecipientUserId=@agent1Id AND EntityType='PropertyRequest' AND EntityId=@requestId",
                new { agent1Id, requestId });
            Assert.Equal(1, agent1CountAfterRepeat);

            // 6. Yeni danışmana (Danışman 2) atandığında sadece yeni danışman yeni bildirim alır
            await requestRepo.AssignAsync(requestId, new AssignPropertyRequestDto
            {
                AgentId = agent2Id,
                CustomerMessage = "Danışman 2 atandı.",
                InternalNote = "Gizli not 2"
            }, adminId);

            var agent2Notifs = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@agent2Id AND EntityType='PropertyRequest' AND EntityId=@requestId",
                new { agent2Id, requestId })).ToList();
            Assert.Single(agent2Notifs);
            Assert.Equal("PropertyRequestAssigned", agent2Notifs[0].Type);

            var agent1FinalCount = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Notification WHERE RecipientUserId=@agent1Id AND EntityType='PropertyRequest' AND EntityId=@requestId",
                new { agent1Id, requestId });
            Assert.Equal(1, agent1FinalCount); // Eski danismana fazladan bildirim gitmedi
        }
        finally
        {
            await CleanupUserAndRequestsAsync(connection, memberId, adminId, agent1Id, agent2Id);
        }
    }

    [IsolatedSqlServerFact]
    public async Task Scenario07_08_PropertyRequest_StatusChange_DoesNotLeakInternalNote_AndIgnoresSameStatus()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepo = new NotificationRepository(context);
        var requestRepo = new PropertyRequestRepository(context, notificationRepo);

        var adminId = await CreateTestUserAsync(connection, RoleType.Admin, isActive: true);
        var agentId = await CreateTestUserAsync(connection, RoleType.Agent, isActive: true);
        var memberId = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);
        var categoryId = await GetOrCreateCategoryAsync(connection);

        var submissionKey = Guid.NewGuid();
        var createDto = new CreatePropertyRequestDto
        {
            SubmissionKey = submissionKey,
            AppUserId = memberId,
            CategoryID = categoryId,
            NameSurname = "Progress Test",
            Email = "progress-test@example.com",
            PhoneNumber = "05553334455",
            Title = $"Süreç Testi {submissionKey:N}",
            Description = "Açıklama",
            Price = 4000000,
            City = "Ankara",
            District = "Çankaya"
        };

        try
        {
            await requestRepo.CreatePropertyRequestAsync(createDto);
            var requestId = await connection.ExecuteScalarAsync<int>(
                "SELECT PropertyRequestId FROM PropertyRequest WHERE SubmissionKey=@submissionKey", new { submissionKey });

            await requestRepo.AssignAsync(requestId, new AssignPropertyRequestDto
            {
                AgentId = agentId,
                CustomerMessage = "Atandı",
                InternalNote = "GIZLI_ADMIN_NOTU_1"
            }, adminId);

            // 7 & 8. Danışman süreç güncelliyor: "ContactAttempted"
            const string secretInternalNote = "GIZLI_NOT_KULLANICI_GORMEMELI_999";
            const string safeCustomerMsg = "Müşteri ile telefonla görüşülmeye çalışıldı.";

            await requestRepo.UpdateProgressAsync(requestId, new UpdatePropertyRequestProgressDto
            {
                Status = "ContactAttempted",
                CustomerMessage = safeCustomerMsg
            }, agentId, isAdmin: false);

            var statusNotifs = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@memberId AND EntityType='PropertyRequest' AND EntityId=@requestId AND Type='PropertyRequestStatusChanged'",
                new { memberId, requestId })).ToList();

            Assert.Single(statusNotifs);
            Assert.Contains(safeCustomerMsg, statusNotifs[0].Message);
            Assert.DoesNotContain(secretInternalNote, statusNotifs[0].Message);
            Assert.DoesNotContain("GIZLI_ADMIN_NOTU_1", statusNotifs[0].Message);

            // Aynı durum tekrar gönderilirse yeni bildirim oluşmamalı
            await requestRepo.UpdateProgressAsync(requestId, new UpdatePropertyRequestProgressDto
            {
                Status = "ContactAttempted",
                CustomerMessage = "Tekrar denendi"
            }, agentId, isAdmin: false);

            var statusNotifsAfterRepeat = await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@memberId AND EntityType='PropertyRequest' AND EntityId=@requestId AND Type='PropertyRequestStatusChanged'",
                new { memberId, requestId });
            Assert.Single(statusNotifsAfterRepeat);
        }
        finally
        {
            await CleanupUserAndRequestsAsync(connection, memberId, adminId, agentId);
        }
    }

    [IsolatedSqlServerFact]
    public async Task Scenario09_10_11_12_13_14_Product_PriceDrop_And_Approval_Rules()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepo = new NotificationRepository(context);
        var productRepo = new ProductRepository(context, notificationRepo);
        var favoriteRepo = new FavoriteRepository(context);

        var adminId = await CreateTestUserAsync(connection, RoleType.Admin, isActive: true);
        var agentId = await CreateTestUserAsync(connection, RoleType.Agent, isActive: true);
        var favMember1Id = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);
        var nonFavMember2Id = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);
        var categoryId = await GetOrCreateCategoryAsync(connection);

        var title = $"Fiyat Düşüş Test İlanı {Guid.NewGuid():N}";
        var initialPrice = 10_000_000m;

        // 14. İlk yayınlamada (Admin oluşturuyor - IsApproved=true) fiyat düşüşü bildirimi oluşmaz
        var createDto = new CreateProductDto
        {
            Title = title,
            Price = initialPrice,
            City = "İstanbul",
            District = "Beşiktaş",
            CoverImage = "cover.jpg",
            Description = "Deniz manzaralı",
            Type = "Satılık",
            CategoryID = categoryId,
            AppUserId = agentId,
            Address = "Beşiktaş, İstanbul",
            Location = "41.0, 29.0",
            IsApproved = true
        };

        try
        {
            await productRepo.CreateProduct(createDto);
            var productId = await connection.ExecuteScalarAsync<int>(
                "SELECT ProductID FROM Product WHERE Title=@title", new { title });

            // Favoriye ekleme
            await favoriteRepo.AddFavoriteAsync(favMember1Id, productId);

            // İlk yayında LastPublishedPrice = 10.000.000 olmalı ve bildirim olmamalı
            var productState = await connection.QuerySingleAsync<(decimal Price, decimal? LastPublishedPrice)>(
                "SELECT Price, LastPublishedPrice FROM Product WHERE ProductID=@productId", new { productId });
            Assert.Equal(initialPrice, productState.Price);
            Assert.Equal(initialPrice, productState.LastPublishedPrice);

            var initialNotifs = await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE EntityType='Product' AND EntityId=@productId", new { productId });
            Assert.Empty(initialNotifs);

            // 10. Fiyat yükseldiğinde (10M -> 12M) bildirim oluşmamalı
            await productRepo.UpdateProduct(new UpdateProductDto
            {
                ProductID = productId,
                Title = title,
                Price = 12_000_000m,
                City = "İstanbul",
                District = "Beşiktaş",
                CoverImage = "cover.jpg",
                Description = "Açıklama",
                Type = "Satılık",
                CategoryID = categoryId,
                AppUserId = agentId,
                Address = "Beşiktaş",
                IsApproved = true
            }, adminId);

            var higherNotifs = await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE EntityType='Product' AND EntityId=@productId", new { productId });
            Assert.Empty(higherNotifs);

            // 9 & 11. Fiyat düştüğünde (12M -> 9M): Favorideki kullanıcı (favMember1) bildirim alır, favoride olmayan (nonFavMember2) almaz
            await productRepo.UpdateProduct(new UpdateProductDto
            {
                ProductID = productId,
                Title = title,
                Price = 9_000_000m,
                City = "İstanbul",
                District = "Beşiktaş",
                CoverImage = "cover.jpg",
                Description = "Açıklama",
                Type = "Satılık",
                CategoryID = categoryId,
                AppUserId = agentId,
                Address = "Beşiktaş",
                IsApproved = true
            }, adminId);

            var favNotifs = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@favMember1Id AND EntityType='Product' AND EntityId=@productId",
                new { favMember1Id, productId })).ToList();
            Assert.Single(favNotifs);
            Assert.Equal("ProductPriceDropped", favNotifs[0].Type);
            Assert.Contains("9.000.000", favNotifs[0].Message);
            Assert.Equal($"/Property/Index/{productId}", favNotifs[0].ActionUrl);

            var nonFavNotifs = await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@nonFavMember2Id AND EntityType='Product' AND EntityId=@productId",
                new { nonFavMember2Id, productId });
            Assert.Empty(nonFavNotifs);

            // 12. Danışman ilanı taslak olarak günceller ve fiyatı 8M yapar (IsApproved=false). Bildirim oluşmamalı!
            await productRepo.UpdateProduct(new UpdateProductDto
            {
                ProductID = productId,
                Title = title,
                Price = 8_000_000m,
                City = "İstanbul",
                District = "Beşiktaş",
                CoverImage = "cover.jpg",
                Description = "Açıklama",
                Type = "Satılık",
                CategoryID = categoryId,
                AppUserId = agentId,
                Address = "Beşiktaş",
                IsApproved = false
            }, agentId);

            var notifsWhileDraft = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@favMember1Id AND EntityType='Product' AND EntityId=@productId",
                new { favMember1Id, productId })).ToList();
            Assert.Single(notifsWhileDraft); // Hala sadece önceki 9M bildirimi var, yeni bildirim oluşmadı

            // 13. Admin ilanı onaylar (SetApprovalAsync -> isApproved=true). Son yayınlanan fiyat 9M, yeni fiyat 8M < 9M -> Bildirim gitmeli!
            await productRepo.SetApprovalAsync(productId, true, adminId);

            var notifsAfterApproval = (await connection.QueryAsync<ResultNotificationDto>(
                "SELECT * FROM Notification WHERE RecipientUserId=@favMember1Id AND EntityType='Product' AND EntityId=@productId ORDER BY NotificationId DESC",
                new { favMember1Id, productId })).ToList();
            Assert.Equal(2, notifsAfterApproval.Count);
            Assert.Contains(notifsAfterApproval, n => n.Message.Contains("8.000.000"));
        }
        finally
        {
            await connection.ExecuteAsync(
                "DELETE FROM Favorites WHERE AppUserId IN (@favMember1Id, @nonFavMember2Id)",
                new { favMember1Id, nonFavMember2Id });
            await connection.ExecuteAsync(
                "DELETE FROM Notification WHERE RecipientUserId IN (@favMember1Id, @nonFavMember2Id, @agentId, @adminId)",
                new { favMember1Id, nonFavMember2Id, agentId, adminId });
            await connection.ExecuteAsync(
                "DELETE FROM ProductDetails WHERE ProductID IN (SELECT ProductID FROM Product WHERE Title=@title)", new { title });
            await connection.ExecuteAsync(
                "DELETE FROM Product WHERE Title=@title", new { title });
            await connection.ExecuteAsync(
                "DELETE FROM AppUser WHERE UserId IN (@favMember1Id, @nonFavMember2Id, @agentId, @adminId)",
                new { favMember1Id, nonFavMember2Id, agentId, adminId });
        }
    }

    [IsolatedSqlServerFact]
    public async Task Scenario15_16_Notification_Security_Counts_And_MarkAsRead()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepo = new NotificationRepository(context);

        var userA = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);
        var userB = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);

        try
        {
            // User A için 2 bildirim ekle
            await notificationRepo.InsertNotificationAsync(connection, null!, new NotificationInsertModel
            {
                RecipientUserId = userA,
                Type = "PropertyRequestCreated",
                Title = "User A Bildirim 1",
                Message = "Mesaj 1",
                ActionUrl = "/test1",
                DeduplicationKey = $"notif_a_1_{Guid.NewGuid():N}"
            });
            await notificationRepo.InsertNotificationAsync(connection, null!, new NotificationInsertModel
            {
                RecipientUserId = userA,
                Type = "PropertyRequestCreated",
                Title = "User A Bildirim 2",
                Message = "Mesaj 2",
                ActionUrl = "/test2",
                DeduplicationKey = $"notif_a_2_{Guid.NewGuid():N}"
            });

            // User B için 1 bildirim ekle
            await notificationRepo.InsertNotificationAsync(connection, null!, new NotificationInsertModel
            {
                RecipientUserId = userB,
                Type = "PropertyRequestCreated",
                Title = "User B Bildirim 1",
                Message = "Mesaj B",
                ActionUrl = "/testB",
                DeduplicationKey = $"notif_b_1_{Guid.NewGuid():N}"
            });

            // 16. Okunmamis sayac
            var unreadA = await notificationRepo.GetUnreadCountAsync(userA);
            var unreadB = await notificationRepo.GetUnreadCountAsync(userB);
            Assert.Equal(2, unreadA);
            Assert.Equal(1, unreadB);

            // User A'nın bildirimlerini sayfalı çek
            var pagedA = await notificationRepo.GetUserNotificationsAsync(userA, 1, 10);
            Assert.Equal(2, pagedA.TotalCount);
            Assert.Equal(2, pagedA.UnreadCount);
            Assert.Equal(2, pagedA.Items.Count);

            var notifA1Id = pagedA.Items[0].NotificationId;

            // 15. User B, User A'nın bildirimini okundu YAPAMAMALI
            var markByOther = await notificationRepo.MarkAsReadAsync(notifA1Id, userB);
            Assert.False(markByOther);

            // User A kendi bildirimini okundu yapabilmeli
            var markByOwner = await notificationRepo.MarkAsReadAsync(notifA1Id, userA);
            Assert.True(markByOwner);

            var unreadAfterSingle = await notificationRepo.GetUnreadCountAsync(userA);
            Assert.Equal(1, unreadAfterSingle);

            // Tümünü okundu yap
            var markAllCount = await notificationRepo.MarkAllAsReadAsync(userA);
            Assert.Equal(1, markAllCount);

            var unreadAfterAll = await notificationRepo.GetUnreadCountAsync(userA);
            Assert.Equal(0, unreadAfterAll);
        }
        finally
        {
            await connection.ExecuteAsync("DELETE FROM Notification WHERE RecipientUserId IN (@userA, @userB)", new { userA, userB });
            await connection.ExecuteAsync("DELETE FROM AppUser WHERE UserId IN (@userA, @userB)", new { userA, userB });
        }
    }

    [IsolatedSqlServerFact]
    public async Task Scenario17_Notification_CleanupService_EnforcesRetentionDays()
    {
        await using var connection = await OpenConnectionAsync();
        var context = CreateContext();
        var notificationRepo = new NotificationRepository(context);
        var user = await CreateTestUserAsync(connection, RoleType.Member, isActive: true);

        try
        {
            // 1. Okunmuş ve 35 gün eski (silinmeli)
            await connection.ExecuteAsync(
                """
                INSERT INTO Notification (RecipientUserId, Type, Title, Message, ActionUrl, IsRead, ReadAt, CreatedAt, DeduplicationKey)
                VALUES (@user, 'Test', 'Eski Okunmus', 'Mesaj', '/', 1, DATEADD(DAY, -35, SYSUTCDATETIME()), DATEADD(DAY, -35, SYSUTCDATETIME()), @k1)
                """, new { user, k1 = $"cleanup_old_read_{Guid.NewGuid():N}" });

            // 2. Okunmuş ve 10 gün eski (kalmalı - 30 günden küçük)
            await connection.ExecuteAsync(
                """
                INSERT INTO Notification (RecipientUserId, Type, Title, Message, ActionUrl, IsRead, ReadAt, CreatedAt, DeduplicationKey)
                VALUES (@user, 'Test', 'Yeni Okunmus', 'Mesaj', '/', 1, DATEADD(DAY, -10, SYSUTCDATETIME()), DATEADD(DAY, -10, SYSUTCDATETIME()), @k2)
                """, new { user, k2 = $"cleanup_new_read_{Guid.NewGuid():N}" });

            // 3. Okunmamış ve 65 gün eski (silinmeli - 60 günden büyük)
            await connection.ExecuteAsync(
                """
                INSERT INTO Notification (RecipientUserId, Type, Title, Message, ActionUrl, IsRead, CreatedAt, DeduplicationKey)
                VALUES (@user, 'Test', 'Eski Okunmamis', 'Mesaj', '/', 0, DATEADD(DAY, -65, SYSUTCDATETIME()), @k3)
                """, new { user, k3 = $"cleanup_old_unread_{Guid.NewGuid():N}" });

            // 4. Okunmamış ve 40 gün eski (kalmalı - 60 günden küçük)
            await connection.ExecuteAsync(
                """
                INSERT INTO Notification (RecipientUserId, Type, Title, Message, ActionUrl, IsRead, CreatedAt, DeduplicationKey)
                VALUES (@user, 'Test', 'Yeni Okunmamis', 'Mesaj', '/', 0, DATEADD(DAY, -40, SYSUTCDATETIME()), @k4)
                """, new { user, k4 = $"cleanup_new_unread_{Guid.NewGuid():N}" });

            // Cleanup çalıştır: 30 gün read, 60 gün unread
            var deleted = await notificationRepo.CleanupExpiredNotificationsAsync(30, 60, 100, CancellationToken.None);
            Assert.True(deleted >= 2);

            var remaining = (await connection.QueryAsync<string>(
                "SELECT Title FROM Notification WHERE RecipientUserId=@user", new { user })).ToList();

            Assert.Contains("Yeni Okunmus", remaining);
            Assert.Contains("Yeni Okunmamis", remaining);
            Assert.DoesNotContain("Eski Okunmus", remaining);
            Assert.DoesNotContain("Eski Okunmamis", remaining);
        }
        finally
        {
            await connection.ExecuteAsync("DELETE FROM Notification WHERE RecipientUserId=@user", new { user });
            await connection.ExecuteAsync("DELETE FROM AppUser WHERE UserId=@user", new { user });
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

    private static async Task<int> CreateTestUserAsync(SqlConnection connection, RoleType role, bool isActive)
    {
        var username = $"test_{role}_{Guid.NewGuid():N}"[..20];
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
        var catId = await connection.ExecuteScalarAsync<int?>(
            "SELECT TOP (1) CategoryID FROM Category WHERE CategoryStatus = 1");
        if (catId.HasValue && catId.Value > 0)
            return catId.Value;

        return await connection.QuerySingleAsync<int>(
            """
            INSERT INTO Category (CategoryName, CategoryStatus) VALUES (N'Daire', 1);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """);
    }

    private static async Task CleanupUserAndRequestsAsync(SqlConnection connection, params int[] userIds)
    {
        if (userIds == null || userIds.Length == 0) return;
        await connection.ExecuteAsync("DELETE FROM Notification WHERE RecipientUserId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM ProductAssignmentHistory WHERE ChangedByUserId IN @userIds OR FromAppUserId IN @userIds OR ToAppUserId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM PropertyRequestStatusHistory WHERE ChangedByUserId IN @userIds OR PropertyRequestId IN (SELECT PropertyRequestId FROM PropertyRequest WHERE AppUserId IN @userIds OR AssignedAgentId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("UPDATE PropertyRequest SET ConvertedProductId = NULL WHERE AppUserId IN @userIds OR AssignedAgentId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM Favorites WHERE AppUserId IN @userIds OR ProductID IN (SELECT ProductID FROM Product WHERE AppUserId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("DELETE FROM ProductImage WHERE ProductID IN (SELECT ProductID FROM Product WHERE AppUserId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("DELETE FROM ProductDetails WHERE ProductID IN (SELECT ProductID FROM Product WHERE AppUserId IN @userIds)", new { userIds });
        await connection.ExecuteAsync("DELETE FROM PropertyRequest WHERE AppUserId IN @userIds OR AssignedAgentId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM Product WHERE AppUserId IN @userIds OR InitialAgentId IN @userIds", new { userIds });
        await connection.ExecuteAsync("DELETE FROM AppUser WHERE UserId IN @userIds", new { userIds });
    }
}

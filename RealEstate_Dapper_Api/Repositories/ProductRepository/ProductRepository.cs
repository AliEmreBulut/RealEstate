using System.Data;
using System.Security.Cryptography;
using Dapper;
using RealEstate_Dapper_Api.Dtos.NotificationDtos;
using RealEstate_Dapper_Api.Dtos.ProductDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;

namespace RealEstate_Dapper_Api.Repositories.ProductRepository;

public sealed class ProductRepository : IProductRepository
{
    private const string InsertDetailsSql = """
        INSERT INTO ProductDetails
        (ProductID, RoomCount, LivingRoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, VideoUrl,
         ProductSize, Heating, Floor, TotalFloors, Balcony, Elevator, InSite,
         EligibleForCredit, MasterBathroom, DressingRoom, UnderfloorHeating, SmartHome,
         DeedStatus, StructureStatus, LandArea, Ada, Parsel, Emsal, Gabari,
         CommercialType, StructureType)
        VALUES
        (@productID, @roomCount, @livingRoomCount, @bathCount, @bedRoomCount, @garageSize, @builtYear,
         @videoUrl, @productSize, @heating, @floor, @totalFloors, @balcony, @elevator,
         @inSite, @eligibleForCredit, @masterBathroom, @dressingRoom, @underfloorHeating,
         @smartHome, @deedStatus, @structureStatus, @landArea, @ada, @parsel, @emsal,
         @gabari, @commercialType, @structureType);
        """;

    private readonly Context _context;
    private readonly INotificationRepository _notificationRepository;

    public ProductRepository(Context context)
        : this(context, new NotificationRepository.NotificationRepository(context))
    {
    }

    public ProductRepository(Context context, INotificationRepository notificationRepository)
    {
        _context = context;
        _notificationRepository = notificationRepository;
    }

    public async Task CreateProduct(CreateProductDto dto)
    {
        const string insertProductSql = """
            INSERT INTO Product
            (Title, Price, City, District, CoverImage, Description, Type, CategoryID,
             AppUserId, InitialAgentId, Address, Location, CreatedDate, IsApproved, PortfolioNo, LastPublishedPrice)
            VALUES
            (@Title, @Price, @City, @District, @CoverImage, @Description, @Type,
             @CategoryID, @AppUserId, @AppUserId, @Address, @Location, @CreatedDate, @IsApproved,
             @PortfolioNo, @LastPublishedPrice);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        var productParameters = new
        {
            dto.Title,
            dto.Price,
            dto.City,
            dto.District,
            dto.CoverImage,
            dto.Description,
            dto.Type,
            dto.CategoryID,
            AppUserId = dto.AppUserId is > 0 ? dto.AppUserId : null,
            dto.Address,
            dto.Location,
            CreatedDate = dto.CreatedDate == default ? DateTime.Now : dto.CreatedDate,
            dto.IsApproved,
            PortfolioNo = $"P{RandomNumberGenerator.GetInt32(10_000_000, 100_000_000)}",
            LastPublishedPrice = dto.IsApproved ? dto.Price : (decimal?)null
        };

        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            await ValidateAssigneeAsync(connection, transaction, productParameters.AppUserId, dto.IsApproved);
            var productId = await connection.QuerySingleAsync<int>(
                insertProductSql,
                productParameters,
                transaction
            );
            await connection.ExecuteAsync(
                InsertDetailsSql,
                CreateDetailsParameters(productId, dto),
                transaction
            );
            await InsertImagesAsync(connection, transaction, productId, dto.Images);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task UpdateProduct(UpdateProductDto dto, int changedByUserId)
    {
        const string updateProductSql = """
            UPDATE Product
            SET Title = @Title,
                Price = @Price,
                City = @City,
                District = @District,
                CoverImage = @CoverImage,
                Description = @Description,
                Type = @Type,
                Address = @Address,
                CategoryID = @CategoryID,
                AppUserId = @AppUserId,
                InitialAgentId = COALESCE(InitialAgentId, @AppUserId),
                Location = @Location,
                DealOfTheDay = @DealOfTheDay,
                IsApproved = @IsApproved,
                LastPublishedPrice = @LastPublishedPrice
            WHERE ProductID = @ProductID;
            """;
        const string upsertDetailsSql = """
            IF EXISTS (SELECT 1 FROM ProductDetails WHERE ProductID = @productID)
            BEGIN
                UPDATE ProductDetails
                SET RoomCount = @roomCount,
                    LivingRoomCount = @livingRoomCount,
                    BathCount = @bathCount,
                    BedRoomCount = @bedRoomCount,
                    GarageSize = @garageSize,
                    BuiltYear = @builtYear,
                    VideoUrl = @videoUrl,
                    ProductSize = @productSize,
                    Heating = @heating,
                    Floor = @floor,
                    TotalFloors = @totalFloors,
                    Balcony = @balcony,
                    Elevator = @elevator,
                    InSite = @inSite,
                    EligibleForCredit = @eligibleForCredit,
                    MasterBathroom = @masterBathroom,
                    DressingRoom = @dressingRoom,
                    UnderfloorHeating = @underfloorHeating,
                    SmartHome = @smartHome,
                    DeedStatus = @deedStatus,
                    StructureStatus = @structureStatus,
                    LandArea = @landArea,
                    Ada = @ada,
                    Parsel = @parsel,
                    Emsal = @emsal,
                    Gabari = @gabari,
                    CommercialType = @commercialType,
                    StructureType = @structureType
                WHERE ProductID = @productID;
            END
            ELSE
            BEGIN
                INSERT INTO ProductDetails
                (ProductID, RoomCount, LivingRoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear,
                 VideoUrl, ProductSize, Heating, Floor, TotalFloors, Balcony, Elevator,
                 InSite, EligibleForCredit, MasterBathroom, DressingRoom, UnderfloorHeating,
                 SmartHome, DeedStatus, StructureStatus, LandArea, Ada, Parsel, Emsal,
                 Gabari, CommercialType, StructureType)
                VALUES
                (@productID, @roomCount, @livingRoomCount, @bathCount, @bedRoomCount, @garageSize,
                 @builtYear, @videoUrl, @productSize, @heating, @floor, @totalFloors,
                 @balcony, @elevator, @inSite, @eligibleForCredit, @masterBathroom,
                 @dressingRoom, @underfloorHeating, @smartHome, @deedStatus,
                 @structureStatus, @landArea, @ada, @parsel, @emsal, @gabari,
                 @commercialType, @structureType);
            END;
            """;

        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var assignment = await connection.QuerySingleOrDefaultAsync<ProductAssignmentState>(
                "SELECT ProductID, AppUserId, Price, IsApproved, LastPublishedPrice, Title FROM Product WITH (UPDLOCK, HOLDLOCK) WHERE ProductID = @productId",
                new { productId = dto.ProductID },
                transaction
            );
            if (assignment is null)
                throw new KeyNotFoundException("İlan bulunamadı.");

            var targetAppUserId = dto.AppUserId is > 0 ? dto.AppUserId : null;
            await ValidateAssigneeAsync(connection, transaction, targetAppUserId, dto.IsApproved);

            decimal? newLastPublishedPrice;
            if (dto.IsApproved)
            {
                if (assignment.LastPublishedPrice.HasValue && dto.Price < assignment.LastPublishedPrice.Value)
                {
                    await _notificationRepository.InsertFavoriteNotificationsForPriceDropAsync(
                        connection, transaction, dto.ProductID, dto.Title, assignment.LastPublishedPrice.Value, dto.Price);
                }
                newLastPublishedPrice = dto.Price;
            }
            else
            {
                newLastPublishedPrice = assignment.LastPublishedPrice;
            }

            var productParameters = new
            {
                dto.ProductID,
                dto.Title,
                dto.Price,
                dto.City,
                dto.District,
                dto.CoverImage,
                dto.Description,
                dto.Type,
                dto.Address,
                dto.CategoryID,
                AppUserId = targetAppUserId,
                dto.Location,
                dto.DealOfTheDay,
                dto.IsApproved,
                LastPublishedPrice = newLastPublishedPrice
            };

            await connection.ExecuteAsync(updateProductSql, productParameters, transaction);

            if (assignment.AppUserId != productParameters.AppUserId)
            {
                var batchId = Guid.NewGuid();
                await connection.ExecuteAsync(
                    @"INSERT INTO ProductAssignmentHistory
                      (ProductId, FromAppUserId, ToAppUserId, ChangedByUserId, ChangeType, BatchId)
                      VALUES (@productId, @fromUserId, @toUserId, @changedByUserId, 'ManualReassignment', @batchId)",
                    new
                    {
                        productId = dto.ProductID,
                        fromUserId = assignment.AppUserId,
                        toUserId = productParameters.AppUserId,
                        changedByUserId,
                        batchId
                    },
                    transaction
                );

                if (productParameters.AppUserId.HasValue)
                {
                    await _notificationRepository.InsertNotificationAsync(connection, transaction, new NotificationInsertModel
                    {
                        RecipientUserId = productParameters.AppUserId.Value,
                        Type = NotificationType.ProductReassigned,
                        Title = "Yeni Portföy/İlan Atandı",
                        Message = $"\"{dto.Title}\" başlıklı ilan portföyünüze atandı.",
                        EntityType = "Product",
                        EntityId = dto.ProductID,
                        ActionUrl = "/EstateAgent/MyAdverts/Index",
                        DeduplicationKey = $"product_reassigned:{dto.ProductID}:{productParameters.AppUserId.Value}:{batchId}"
                    });
                }
            }

            await connection.ExecuteAsync(
                upsertDetailsSql,
                CreateDetailsParameters(dto.ProductID, dto),
                transaction
            );

            if (dto.Images is not null)
            {
                await connection.ExecuteAsync(
                    "DELETE FROM ProductImage WHERE ProductID = @productId",
                    new { productId = dto.ProductID },
                    transaction
                );
                await InsertImagesAsync(connection, transaction, dto.ProductID, dto.Images);
            }

            if (dto.IsApproved)
            {
                await connection.ExecuteAsync(
                    """
                       DECLARE @requestId INT, @oldStatus NVARCHAR(40);
                       SELECT @requestId=PropertyRequestId, @oldStatus=Status
                       FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK)
                       WHERE ConvertedProductId=@productId;
                       IF @requestId IS NOT NULL AND @oldStatus <> 'Published'
                       BEGIN
                           UPDATE PropertyRequest SET Status='Published', LastStatusAt=SYSUTCDATETIME()
                           WHERE PropertyRequestId=@requestId;
                           INSERT INTO PropertyRequestStatusHistory
                               (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, CustomerMessage)
                           VALUES (@requestId, @oldStatus, 'Published', @changedByUserId,
                                   N'İlanınız yayına alındı.');
                       END
                       """,
                    new { productId = dto.ProductID, changedByUserId }, transaction);
            }
            else
            {
                await connection.ExecuteAsync(
                    """
                    -- 'Assigned' ve iletisim asamalari haric tutulur: atama aninda taslak ilan
                    -- olustugu icin danismanin ilk kaydi sureci onaya gonderilmis gibi gostermemeli.
                    DECLARE @requestId INT, @oldStatus VARCHAR(50);
                    SELECT @requestId=PropertyRequestId, @oldStatus=Status FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK)
                    WHERE ConvertedProductId=@productId AND Status IN ('Published', 'Preparing');
                    IF @requestId IS NOT NULL
                    BEGIN
                        UPDATE PropertyRequest SET Status='Reviewing', LastStatusAt=SYSUTCDATETIME()
                        WHERE PropertyRequestId=@requestId;
                        INSERT INTO PropertyRequestStatusHistory
                            (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, CustomerMessage)
                        VALUES (@requestId, @oldStatus, 'Reviewing', @changedByUserId,
                                N'İlanınız danışman tarafından hazırlandı ve yönetici onayına gönderildi.');
                    END
                    """,
                    new { productId = dto.ProductID, changedByUserId }, transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task SetApprovalAsync(int productId, bool isApproved, int changedByUserId)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            var product = await connection.QuerySingleOrDefaultAsync<ProductApprovalState>(
                "SELECT ProductID, AppUserId, Price, IsApproved, LastPublishedPrice, Title FROM Product WITH (UPDLOCK, HOLDLOCK) WHERE ProductID=@productId",
                new { productId },
                transaction);

            if (product is null)
                throw new KeyNotFoundException("İlan bulunamadı.");

            if (isApproved)
                await ValidateAssigneeAsync(connection, transaction, product.AppUserId, true);

            var request = await connection.QuerySingleOrDefaultAsync<RequestPublicationState>(
                "SELECT PropertyRequestId, Status FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK) WHERE ConvertedProductId=@productId",
                new { productId },
                transaction);

            if (isApproved && request?.Status is ("Rejected" or "Cancelled"))
                throw new InvalidOperationException("Reddedilmiş veya iptal edilmiş bir talebe bağlı ilan yayınlanamaz.");

            if (isApproved)
            {
                if (product.LastPublishedPrice.HasValue && product.Price < product.LastPublishedPrice.Value)
                {
                    await _notificationRepository.InsertFavoriteNotificationsForPriceDropAsync(
                        connection, transaction, productId, product.Title, product.LastPublishedPrice.Value, product.Price);
                }

                await connection.ExecuteAsync(
                    "UPDATE Product SET IsApproved=1, LastPublishedPrice=@price WHERE ProductID=@productId",
                    new { productId, price = product.Price },
                    transaction);
            }
            else if (product.IsApproved)
            {
                await connection.ExecuteAsync(
                    "UPDATE Product SET IsApproved=0 WHERE ProductID=@productId",
                    new { productId },
                    transaction);
            }

            if (request is not null
                && (isApproved ? request.Status != "Published" : request.Status == "Published"))
            {
                var newStatus = isApproved ? "Published" : "Preparing";
                var customerMessage = isApproved
                    ? "İlanınız yayına alındı."
                    : "İlan geçici olarak yayından kaldırıldı ve yeniden hazırlanıyor.";

                await connection.ExecuteAsync(
                    """
                    UPDATE PropertyRequest
                    SET Status=@newStatus, LastStatusAt=SYSUTCDATETIME()
                    WHERE PropertyRequestId=@requestId;

                    INSERT INTO PropertyRequestStatusHistory
                        (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, CustomerMessage)
                    VALUES
                        (@requestId, @oldStatus, @newStatus, @changedByUserId, @customerMessage);
                    """,
                    new
                    {
                        requestId = request.PropertyRequestId,
                        oldStatus = request.Status,
                        newStatus,
                        changedByUserId,
                        customerMessage
                    },
                    transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task DeleteProduct(int id)
    {
        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var parameters = new { productId = id };
            await connection.ExecuteAsync(
                "DELETE FROM Favorites WHERE ProductId = @productId",
                parameters,
                transaction
            );
            await connection.ExecuteAsync(
                "DELETE FROM ProductImage WHERE ProductID = @productId",
                parameters,
                transaction
            );
            await connection.ExecuteAsync(
                "DELETE FROM ProductDetails WHERE ProductID = @productId",
                parameters,
                transaction
            );
            await connection.ExecuteAsync(
                "DELETE FROM ProductAssignmentHistory WHERE ProductId = @productId",
                parameters,
                transaction
            );
            await connection.ExecuteAsync(
                "UPDATE PropertyRequest SET ConvertedProductId = NULL WHERE ConvertedProductId = @productId",
                parameters,
                transaction
            );
            await connection.ExecuteAsync(
                "DELETE FROM Product WHERE ProductID = @productId",
                parameters,
                transaction
            );
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> IsOwnedByAsync(int productId, int userId)
    {
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM Product WHERE ProductID=@productId AND AppUserId=@userId",
            new { productId, userId }) > 0;
    }

    public Task ProductDealOfTheDayStatusChangeToTrue(int id) =>
        SetDealOfTheDayStatus(id, true);

    public Task ProductDealOfTheDayStatusChangeToFalse(int id) =>
        SetDealOfTheDayStatus(id, false);

    public async Task<GetByIdProductDto?> GetIdProduct(int id, bool approvedOnly = true)
    {
        const string query = """
            SELECT p.*, pd.RoomCount, pd.LivingRoomCount, pd.BathCount, pd.BedRoomCount, pd.GarageSize,
                   pd.BuiltYear, pd.VideoUrl, pd.ProductSize, pd.Heating, pd.Floor,
                   pd.TotalFloors, pd.Balcony, pd.Elevator, pd.InSite,
                   pd.EligibleForCredit, pd.MasterBathroom, pd.DressingRoom,
                   pd.UnderfloorHeating, pd.SmartHome, pd.DeedStatus,
                   pd.StructureStatus, pd.LandArea, pd.Ada, pd.Parsel, pd.Emsal,
                   pd.Gabari, pd.CommercialType, pd.StructureType, c.CategoryName,
                   u.NameSurname AS EmployeeName, u.Title AS EmployeeTitle,
                   u.Email AS EmployeeMail, u.PhoneNumber AS EmployeePhoneNumber,
                   u.ImageUrl AS EmployeeImageUrl
            FROM Product p
            LEFT JOIN ProductDetails pd ON p.ProductID = pd.ProductID
            LEFT JOIN Category c ON p.CategoryID = c.CategoryID
            LEFT JOIN AppUser u ON u.UserId = p.AppUserId
            WHERE p.ProductID = @id AND (@approvedOnly = 0 OR p.IsApproved = 1);
            """;

        using var connection = _context.CreateConnection();
        var product = await connection.QueryFirstOrDefaultAsync<GetByIdProductDto>(
            query,
            new { id, approvedOnly });
        if (product is null)
            return null;

        product.Images = (
            await connection.QueryAsync<string>(
                "SELECT ImageUrl FROM ProductImage WHERE ProductID = @id ORDER BY ProductImageID",
                new { id }
            )
        ).ToList();
        ProductFeatureMapper.MapFeatures(product);
        return product;
    }

    private async Task SetDealOfTheDayStatus(int id, bool enabled)
    {
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(
            "UPDATE Product SET DealOfTheDay = @enabled WHERE ProductID = @id",
            new { id, enabled }
        );
    }

    private static object CreateDetailsParameters(int productId, IProductDetailsInput dto) => new
    {
        productID = productId,
        roomCount = dto.RoomCount,
        livingRoomCount = dto.LivingRoomCount,
        bathCount = dto.BathCount,
        bedRoomCount = dto.BedRoomCount,
        productSize = dto.ProductSize,
        garageSize = dto.GarageSize,
        builtYear = dto.BuiltYear,
        videoUrl = dto.VideoUrl,
        heating = dto.Heating,
        floor = dto.Floor,
        totalFloors = dto.TotalFloors,
        balcony = dto.Balcony,
        elevator = dto.Elevator,
        inSite = dto.InSite,
        eligibleForCredit = dto.EligibleForCredit,
        masterBathroom = dto.MasterBathroom,
        dressingRoom = dto.DressingRoom,
        underfloorHeating = dto.UnderfloorHeating,
        smartHome = dto.SmartHome,
        deedStatus = dto.DeedStatus,
        structureStatus = dto.StructureStatus,
        landArea = dto.LandArea,
        ada = dto.Ada,
        parsel = dto.Parsel,
        emsal = dto.Emsal,
        gabari = dto.Gabari,
        commercialType = dto.CommercialType,
        structureType = dto.StructureType
    };

    private static async Task InsertImagesAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        int productId,
        IEnumerable<string>? images
    )
    {
        if (images is null)
            return;

        foreach (var imageUrl in images.Where(url => !string.IsNullOrWhiteSpace(url)))
        {
            await connection.ExecuteAsync(
                "INSERT INTO ProductImage (ImageUrl, ProductID) VALUES (@imageUrl, @productId)",
                new { imageUrl, productId },
                transaction
            );
        }
    }

    private static async Task ValidateAssigneeAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        int? appUserId,
        bool isApproved)
    {
        if (!appUserId.HasValue)
        {
            if (isApproved)
                throw new ArgumentException("Onaylı bir ilan aktif danışmana atanmalıdır.");
            return;
        }

        var isValid = await connection.ExecuteScalarAsync<bool>(
            @"SELECT CASE WHEN EXISTS (
                SELECT 1 FROM AppUser WITH (UPDLOCK, HOLDLOCK)
                WHERE UserId = @appUserId AND RoleType = 3 AND IsActive = 1
            ) THEN 1 ELSE 0 END",
            new { appUserId },
            transaction
        );
        if (!isValid)
            throw new ArgumentException("İlan yalnızca aktif bir danışmana atanabilir.");
    }

    private sealed class ProductAssignmentState
    {
        public int ProductID { get; set; }
        public int? AppUserId { get; set; }
        public decimal Price { get; set; }
        public bool IsApproved { get; set; }
        public decimal? LastPublishedPrice { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    private sealed class ProductApprovalState
    {
        public int ProductID { get; set; }
        public int? AppUserId { get; set; }
        public decimal Price { get; set; }
        public bool IsApproved { get; set; }
        public decimal? LastPublishedPrice { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    private sealed class RequestPublicationState
    {
        public int PropertyRequestId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}

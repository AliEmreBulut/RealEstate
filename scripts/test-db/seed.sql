:setvar TestDatabase "RealEstateTests"

USE [$(TestDatabase)];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF DB_NAME() <> N'$(TestDatabase)' OR DB_NAME() NOT LIKE N'%Tests'
    THROW 51110, 'Seed yalnizca Tests ile biten hedef test veritabaninda calistirilabilir.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @PasswordHash NVARCHAR(100) = N'$2a$11$1NMk3cRCCvjOyriY6E6pPeFOrlnqG8Pt9ffSBNm1cnMdn/AyO.KtC';

    INSERT INTO dbo.AppUser
        (Username, Password, NameSurname, Email, PhoneNumber, ImageUrl, Title, IsActive, RoleType, AuthVersion)
    SELECT seed.Username, @PasswordHash, seed.NameSurname, seed.Email, seed.PhoneNumber,
           seed.ImageUrl, seed.Title, 1, seed.RoleType, 0
    FROM (VALUES
        (N'admin.test',  N'Test Admin',  N'admin.test@example.invalid',  N'5550000001', N'/starter/assets/images/messi.jpg', N'Yonetici', CAST(1 AS TINYINT)),
        (N'member.test', N'Test Member', N'member.test@example.invalid', N'5550000002', N'/starter/assets/images/messi.jpg', N'Uye',      CAST(2 AS TINYINT)),
        (N'agent.test',  N'Test Agent',  N'agent.test@example.invalid',  N'5550000003', N'/starter/assets/images/messi.jpg', N'Danisman', CAST(3 AS TINYINT))
    ) seed(Username, NameSurname, Email, PhoneNumber, ImageUrl, Title, RoleType)
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.AppUser existing WHERE existing.Username = seed.Username
    );

    IF NOT EXISTS (SELECT 1 FROM dbo.Category WHERE CategoryName = N'Test Konut')
        INSERT INTO dbo.Category (CategoryName, CategoryStatus)
        VALUES (N'Test Konut', 1);

    DECLARE @AgentId INT = (SELECT UserId FROM dbo.AppUser WHERE Username = N'agent.test');
    DECLARE @CategoryId INT = (SELECT CategoryID FROM dbo.Category WHERE CategoryName = N'Test Konut');

    IF @AgentId IS NULL
        THROW 51120, 'agent.test kullanicisi seed verisinde bulunamadi.', 1;
    IF @CategoryId IS NULL
        THROW 51121, 'Test Konut kategorisi seed verisinde bulunamadi.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE PortfolioNo = N'TEST-0001')
    BEGIN
        INSERT INTO dbo.Product
            (Title, Price, City, District, CoverImage, Description, Address, DealOfTheDay,
             CategoryID, Type, Location, CreatedDate, IsApproved, AppUserId, PortfolioNo, InitialAgentId)
        VALUES
            (N'Concurrency Test Ilani', 1000000, N'Istanbul', N'Kadikoy', N'/starter/assets/images/p1.jpg',
             N'Yalnizca otomatik testlerde kullanilir.', N'Test Adresi', 0,
             @CategoryId, N'Satılık', N'Istanbul/Kadikoy', GETDATE(), 1, @AgentId, N'TEST-0001', @AgentId);

        DECLARE @ProductId INT = CAST(SCOPE_IDENTITY() AS INT);
        INSERT INTO dbo.ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, ProductSize, LivingRoomCount, BuiltYear)
        VALUES (@ProductId, 3, 1, 2, 100, 1, 2020);
    END;

    COMMIT TRANSACTION;
    PRINT 'Minimum test verisi eklendi. Hesaplar: admin.test, agent.test, member.test';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO

-- Veri bütünlüğü ve yoğun sorgular için indeksler.
-- Çalıştırmadan önce veritabanı yedeği alın ve preflight hatalarını düzeltin.
USE RealEstate;
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF EXISTS (
    SELECT ProductID
    FROM dbo.ProductDetails
    GROUP BY ProductID
    HAVING COUNT_BIG(*) > 1
)
    THROW 51000, 'ProductDetails tablosunda aynı ProductID için birden fazla kayıt var. UNIQUE constraint öncesinde veriyi düzeltin.', 1;

IF NOT EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.ProductDetails')
      AND name = N'UQ_ProductDetails_ProductID'
)
    ALTER TABLE dbo.ProductDetails
        ADD CONSTRAINT UQ_ProductDetails_ProductID UNIQUE NONCLUSTERED (ProductID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Product') AND name = N'IX_Product_CategoryID')
    CREATE NONCLUSTERED INDEX IX_Product_CategoryID ON dbo.Product(CategoryID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Product') AND name = N'IX_Product_AppUserId')
    CREATE NONCLUSTERED INDEX IX_Product_AppUserId ON dbo.Product(AppUserId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Product') AND name = N'IX_Product_IsApproved_City')
    CREATE NONCLUSTERED INDEX IX_Product_IsApproved_City
        ON dbo.Product(IsApproved, City)
        INCLUDE (Title, Price, District, CoverImage);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Product') AND name = N'IX_Product_Type')
    CREATE NONCLUSTERED INDEX IX_Product_Type ON dbo.Product(Type);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Product') AND name = N'IX_Product_DealOfTheDay')
    CREATE NONCLUSTERED INDEX IX_Product_DealOfTheDay
        ON dbo.Product(DealOfTheDay)
        WHERE DealOfTheDay = 1;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ProductImage') AND name = N'IX_ProductImage_ProductID')
    CREATE NONCLUSTERED INDEX IX_ProductImage_ProductID ON dbo.ProductImage(ProductID);

IF EXISTS (
    SELECT Username
    FROM dbo.AppUser
    WHERE IsActive = 1
    GROUP BY Username
    HAVING COUNT_BIG(*) > 1
)
    THROW 51001, 'Aktif AppUser kayıtlarında yinelenen Username değerleri var. UNIQUE index öncesinde veriyi düzeltin.', 1;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AppUser') AND name = N'UX_AppUser_Username')
    CREATE UNIQUE NONCLUSTERED INDEX UX_AppUser_Username
        ON dbo.AppUser(Username)
        WHERE IsActive = 1;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Favorites') AND name = N'IX_Favorites_AppUserId')
    CREATE NONCLUSTERED INDEX IX_Favorites_AppUserId
        ON dbo.Favorites(AppUserId)
        INCLUDE (ProductId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PropertyRequest') AND name = N'IX_PropertyRequest_AppUserId')
    CREATE NONCLUSTERED INDEX IX_PropertyRequest_AppUserId ON dbo.PropertyRequest(AppUserId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PropertyRequest') AND name = N'IX_PropertyRequest_Status')
    CREATE NONCLUSTERED INDEX IX_PropertyRequest_Status ON dbo.PropertyRequest(Status);

COMMIT TRANSACTION;
GO

PRINT '003_add_constraints_and_indexes.sql tamamlandi.';
GO

-- ProductDetails alanlarını deployment sırasında ekler.
-- Uygulama başlangıcında DDL çalıştırılmaz.
USE RealEstate;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH(N'dbo.ProductDetails', N'MasterBathroom') IS NULL
    ALTER TABLE dbo.ProductDetails ADD MasterBathroom BIT NULL;

IF COL_LENGTH(N'dbo.ProductDetails', N'DressingRoom') IS NULL
    ALTER TABLE dbo.ProductDetails ADD DressingRoom BIT NULL;

IF COL_LENGTH(N'dbo.ProductDetails', N'UnderfloorHeating') IS NULL
    ALTER TABLE dbo.ProductDetails ADD UnderfloorHeating BIT NULL;

IF COL_LENGTH(N'dbo.ProductDetails', N'SmartHome') IS NULL
    ALTER TABLE dbo.ProductDetails ADD SmartHome BIT NULL;

COMMIT TRANSACTION;
GO

PRINT '002_add_product_detail_columns.sql tamamlandi.';
GO

-- Eşzamanlı favori ve kullanıcı kayıtlarında veri bütünlüğünü DB seviyesinde korur.
-- 003_add_constraints_and_indexes.sql sonrasında çalıştırılmalıdır.
USE RealEstate;
GO

SET XACT_ABORT ON;
IF @@TRANCOUNT <> 0
    THROW 51050, 'Bu oturumda açık transaction var. Migrationı çalıştırmadan önce transactionı sonlandırın.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (
        SELECT AppUserId, ProductId
        FROM dbo.Favorites
        GROUP BY AppUserId, ProductId
        HAVING COUNT_BIG(*) > 1
    )
        THROW 51051, 'Favorites tablosunda yinelenen kullanıcı-ilan çiftleri var. UNIQUE index öncesinde veriyi düzeltin.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Favorites')
          AND name IN (N'UX_Favorites_AppUserId_ProductId', N'UQ_Favorites_AppUser_Product')
    )
        CREATE UNIQUE NONCLUSTERED INDEX UX_Favorites_AppUserId_ProductId
            ON dbo.Favorites(AppUserId, ProductId);

    IF EXISTS (
        SELECT Email
        FROM dbo.AppUser
        WHERE IsActive = 1 AND Email IS NOT NULL AND LTRIM(RTRIM(Email)) <> ''
        GROUP BY Email
        HAVING COUNT_BIG(*) > 1
    )
        THROW 51052, 'Aktif AppUser kayıtlarında yinelenen Email değerleri var. UNIQUE index öncesinde veriyi düzeltin.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.AppUser')
          AND name = N'UX_AppUser_Email'
    )
        CREATE UNIQUE NONCLUSTERED INDEX UX_AppUser_Email
            ON dbo.AppUser(Email)
            WHERE IsActive = 1 AND Email IS NOT NULL;

    COMMIT TRANSACTION;
    PRINT '008_concurrency_integrity.sql tamamlandı.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

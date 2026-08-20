-- Favorites(ProductId) ve Notification saklama/temizlik indeksleri.
-- Fiyat dususu bildirimi ve urun silme Favorites uzerinde ProductId ile filtreler;
-- NotificationCleanupBackgroundService ise IsRead + CreatedAt/ReadAt ile toplu silme yapar.
-- Script tekrar calistirilabilir.
USE RealEstate;
GO

SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Favorites', N'U') IS NOT NULL
    AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Favorites')
          AND name = N'IX_Favorites_ProductId'
    )
    BEGIN
        CREATE NONCLUSTERED INDEX IX_Favorites_ProductId
            ON dbo.Favorites(ProductId);
    END;

    IF OBJECT_ID(N'dbo.Notification', N'U') IS NOT NULL
    AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Notification')
          AND name = N'IX_Notification_ReadRetention'
    )
    BEGIN
        CREATE NONCLUSTERED INDEX IX_Notification_ReadRetention
            ON dbo.Notification(CreatedAt, ReadAt)
            WHERE IsRead = 1;
    END;

    IF OBJECT_ID(N'dbo.Notification', N'U') IS NOT NULL
    AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Notification')
          AND name = N'IX_Notification_UnreadRetention'
    )
    BEGIN
        CREATE NONCLUSTERED INDEX IX_Notification_UnreadRetention
            ON dbo.Notification(CreatedAt)
            WHERE IsRead = 0;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

PRINT '012_add_favorites_and_notification_indexes.sql tamamlandi.';
GO

-- In-App Bildirim Modulu semasi ve Product.LastPublishedPrice alani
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

BEGIN TRY
    BEGIN TRANSACTION;

    -- Product tablosuna son yayinlanan fiyat snapshot alani
    IF COL_LENGTH(N'dbo.Product', N'LastPublishedPrice') IS NULL
        EXEC(N'ALTER TABLE dbo.Product ADD LastPublishedPrice DECIMAL(18,2) NULL;');

    -- Mevcut yayindaki ilanlar icin LastPublishedPrice alanini mevcut fiyat ile ilklendir
    EXEC(N'UPDATE dbo.Product SET LastPublishedPrice = Price WHERE IsApproved = 1 AND LastPublishedPrice IS NULL;');

    -- Notification tablosu
    IF OBJECT_ID(N'dbo.Notification', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Notification (
            NotificationId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notification PRIMARY KEY,
            RecipientUserId INT NOT NULL,
            Type NVARCHAR(50) NOT NULL,
            Title NVARCHAR(200) NOT NULL,
            Message NVARCHAR(1000) NOT NULL,
            EntityType NVARCHAR(50) NULL,
            EntityId INT NULL,
            ActionUrl NVARCHAR(500) NOT NULL,
            IsRead BIT NOT NULL CONSTRAINT DF_Notification_IsRead DEFAULT (0),
            ReadAt DATETIME2(0) NULL,
            CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Notification_CreatedAt DEFAULT (SYSUTCDATETIME()),
            DeduplicationKey NVARCHAR(150) NOT NULL,
            PayloadJson NVARCHAR(MAX) NULL,
            CONSTRAINT FK_Notification_AppUser FOREIGN KEY (RecipientUserId)
                REFERENCES dbo.AppUser(UserId) ON DELETE CASCADE
        );
    END;

    -- DeduplicationKey Unique Index
    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Notification')
          AND name = N'UX_Notification_DeduplicationKey'
    )
    BEGIN
        CREATE UNIQUE NONCLUSTERED INDEX UX_Notification_DeduplicationKey
            ON dbo.Notification(DeduplicationKey);
    END;

    -- Okunmamis sayac ve sayfali liste indexi
    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Notification')
          AND name = N'IX_Notification_Recipient_IsRead_CreatedAt'
    )
    BEGIN
        CREATE NONCLUSTERED INDEX IX_Notification_Recipient_IsRead_CreatedAt
            ON dbo.Notification(RecipientUserId, IsRead, CreatedAt DESC)
            INCLUDE (Title, Message, ActionUrl, Type, EntityType, EntityId, ReadAt);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

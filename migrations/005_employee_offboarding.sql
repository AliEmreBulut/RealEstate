-- Personel pasiflestirme, portfoy devri ve oturum iptali altyapisi.
-- 001-004 migrationlarindan sonra calistirilmalidir.
USE RealEstate;
GO

SET XACT_ABORT ON;

IF @@TRANCOUNT <> 0
    THROW 51009, 'Bu oturumda acik transaction var. Migrationi calistirmadan once transactioni sonlandirin.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.AppUser', N'AuthVersion') IS NULL
        ALTER TABLE dbo.AppUser ADD AuthVersion INT NOT NULL
            CONSTRAINT DF_AppUser_AuthVersion DEFAULT (0);

    IF COL_LENGTH(N'dbo.Product', N'InitialAgentId') IS NULL
        ALTER TABLE dbo.Product ADD InitialAgentId INT NULL;

    -- Yeni eklenen kolon ayni batch icinde dogrudan kullanilirsa SQL Server
    -- batch'i ALTER TABLE calismadan once derleyip "Invalid column name" verir.
    EXEC sys.sp_executesql N'
        UPDATE dbo.Product
        SET InitialAgentId = AppUserId
        WHERE InitialAgentId IS NULL AND AppUserId IS NOT NULL;';

    IF OBJECT_ID(N'dbo.UserStatusHistory', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.UserStatusHistory (
            UserStatusHistoryId BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            AppUserId INT NOT NULL,
            OldIsActive BIT NOT NULL,
            NewIsActive BIT NOT NULL,
            ChangedByUserId INT NOT NULL,
            ChangedAt DATETIME2(0) NOT NULL CONSTRAINT DF_UserStatusHistory_ChangedAt DEFAULT (SYSUTCDATETIME()),
            Reason NVARCHAR(500) NULL,
            BatchId UNIQUEIDENTIFIER NOT NULL,
            CONSTRAINT FK_UserStatusHistory_User FOREIGN KEY (AppUserId) REFERENCES dbo.AppUser(UserId),
            CONSTRAINT FK_UserStatusHistory_ChangedBy FOREIGN KEY (ChangedByUserId) REFERENCES dbo.AppUser(UserId)
        );
    END;

    IF OBJECT_ID(N'dbo.ProductAssignmentHistory', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.ProductAssignmentHistory (
            ProductAssignmentHistoryId BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            ProductId INT NOT NULL,
            FromAppUserId INT NULL,
            ToAppUserId INT NULL,
            ChangedByUserId INT NOT NULL,
            ChangedAt DATETIME2(0) NOT NULL CONSTRAINT DF_ProductAssignmentHistory_ChangedAt DEFAULT (SYSUTCDATETIME()),
            Reason NVARCHAR(500) NULL,
            ChangeType NVARCHAR(40) NOT NULL,
            BatchId UNIQUEIDENTIFIER NOT NULL,
            CONSTRAINT FK_ProductAssignmentHistory_Product FOREIGN KEY (ProductId) REFERENCES dbo.Product(ProductID) ON DELETE CASCADE,
            CONSTRAINT FK_ProductAssignmentHistory_FromUser FOREIGN KEY (FromAppUserId) REFERENCES dbo.AppUser(UserId),
            CONSTRAINT FK_ProductAssignmentHistory_ToUser FOREIGN KEY (ToAppUserId) REFERENCES dbo.AppUser(UserId),
            CONSTRAINT FK_ProductAssignmentHistory_ChangedBy FOREIGN KEY (ChangedByUserId) REFERENCES dbo.AppUser(UserId)
        );
    END;

    IF EXISTS (
        SELECT 1
        FROM dbo.Product p
        LEFT JOIN dbo.AppUser u ON u.UserId = p.AppUserId
        WHERE p.AppUserId IS NOT NULL AND u.UserId IS NULL
    )
        THROW 51010, 'Olmayan AppUser kaydina bagli Product satirlari var. FK eklenmeden once duzeltin.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.foreign_key_columns fkc
        INNER JOIN sys.columns pc ON pc.object_id = fkc.parent_object_id AND pc.column_id = fkc.parent_column_id
        WHERE fkc.parent_object_id = OBJECT_ID(N'dbo.Product')
          AND fkc.referenced_object_id = OBJECT_ID(N'dbo.AppUser')
          AND pc.name = N'AppUserId'
    )
        ALTER TABLE dbo.Product WITH CHECK ADD CONSTRAINT FK_Product_AppUser
            FOREIGN KEY (AppUserId) REFERENCES dbo.AppUser(UserId);

    IF NOT EXISTS (
        SELECT 1
        FROM sys.foreign_key_columns fkc
        INNER JOIN sys.columns pc ON pc.object_id = fkc.parent_object_id AND pc.column_id = fkc.parent_column_id
        WHERE fkc.parent_object_id = OBJECT_ID(N'dbo.Product')
          AND fkc.referenced_object_id = OBJECT_ID(N'dbo.AppUser')
          AND pc.name = N'InitialAgentId'
    )
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.Product WITH CHECK ADD CONSTRAINT FK_Product_InitialAgent
                FOREIGN KEY (InitialAgentId) REFERENCES dbo.AppUser(UserId);';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Product') AND name = N'IX_Product_InitialAgentId')
        EXEC sys.sp_executesql N'
            CREATE INDEX IX_Product_InitialAgentId ON dbo.Product(InitialAgentId);';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ProductAssignmentHistory') AND name = N'IX_ProductAssignmentHistory_ProductId')
        EXEC sys.sp_executesql N'
            CREATE INDEX IX_ProductAssignmentHistory_ProductId
            ON dbo.ProductAssignmentHistory(ProductId, ChangedAt DESC);';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ProductAssignmentHistory') AND name = N'IX_ProductAssignmentHistory_BatchId')
        EXEC sys.sp_executesql N'
            CREATE INDEX IX_ProductAssignmentHistory_BatchId
            ON dbo.ProductAssignmentHistory(BatchId);';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.UserStatusHistory') AND name = N'IX_UserStatusHistory_AppUserId')
        EXEC sys.sp_executesql N'
            CREATE INDEX IX_UserStatusHistory_AppUserId
            ON dbo.UserStatusHistory(AppUserId, ChangedAt DESC);';

    COMMIT TRANSACTION;
    PRINT '005_employee_offboarding.sql tamamlandi.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Ilan talebi atama, danisman takibi ve musteri zaman cizelgesi.
-- 005_employee_offboarding.sql sonrasinda calistirilmalidir.
USE RealEstate;
GO

SET XACT_ABORT ON;
IF @@TRANCOUNT <> 0
    THROW 51030, 'Bu oturumda acik transaction var. Migrationi calistirmadan once transactioni sonlandirin.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.PropertyRequest', N'AssignedAgentId') IS NULL
        ALTER TABLE dbo.PropertyRequest ADD AssignedAgentId INT NULL;

    IF COL_LENGTH(N'dbo.PropertyRequest', N'AssignedByUserId') IS NULL
        ALTER TABLE dbo.PropertyRequest ADD AssignedByUserId INT NULL;

    IF COL_LENGTH(N'dbo.PropertyRequest', N'AssignedAt') IS NULL
        ALTER TABLE dbo.PropertyRequest ADD AssignedAt DATETIME2(0) NULL;

    IF COL_LENGTH(N'dbo.PropertyRequest', N'ConvertedProductId') IS NULL
        ALTER TABLE dbo.PropertyRequest ADD ConvertedProductId INT NULL;

    IF COL_LENGTH(N'dbo.PropertyRequest', N'LastStatusAt') IS NULL
        ALTER TABLE dbo.PropertyRequest ADD LastStatusAt DATETIME2(0) NULL;

    EXEC sys.sp_executesql N'
        UPDATE dbo.PropertyRequest
        SET Status = CASE
            WHEN Status IN (N''Beklemede'', N''Pending'') OR Status IS NULL OR LTRIM(RTRIM(Status)) = N'''' THEN N''Pending''
            WHEN Status IN (N''Onaylandı'', N''Approved'') THEN N''Reviewing''
            WHEN Status IN (N''Reddedildi'', N''Rejected'') THEN N''Rejected''
            ELSE Status
        END,
        LastStatusAt = COALESCE(LastStatusAt, RequestDate, SYSUTCDATETIME());';

    IF OBJECT_ID(N'dbo.PropertyRequestStatusHistory', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.PropertyRequestStatusHistory (
            PropertyRequestStatusHistoryId BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            PropertyRequestId INT NOT NULL,
            OldStatus NVARCHAR(40) NULL,
            NewStatus NVARCHAR(40) NOT NULL,
            ChangedByUserId INT NULL,
            ChangedAt DATETIME2(0) NOT NULL CONSTRAINT DF_PropertyRequestStatusHistory_ChangedAt DEFAULT (SYSUTCDATETIME()),
            InternalNote NVARCHAR(1000) NULL,
            CustomerMessage NVARCHAR(500) NULL,
            CONSTRAINT FK_PropertyRequestStatusHistory_Request FOREIGN KEY (PropertyRequestId)
                REFERENCES dbo.PropertyRequest(PropertyRequestId) ON DELETE CASCADE,
            CONSTRAINT FK_PropertyRequestStatusHistory_ChangedBy FOREIGN KEY (ChangedByUserId)
                REFERENCES dbo.AppUser(UserId)
        );
    END;

    EXEC sys.sp_executesql N'
        INSERT INTO dbo.PropertyRequestStatusHistory
            (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, ChangedAt, CustomerMessage)
        SELECT pr.PropertyRequestId, NULL, pr.Status, NULL,
               COALESCE(pr.LastStatusAt, pr.RequestDate, SYSUTCDATETIME()),
               N''Talebiniz sisteme alındı.''
        FROM dbo.PropertyRequest pr
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.PropertyRequestStatusHistory h
            WHERE h.PropertyRequestId = pr.PropertyRequestId
        );';

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PropertyRequest_AssignedAgent')
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.PropertyRequest WITH CHECK ADD CONSTRAINT FK_PropertyRequest_AssignedAgent
                FOREIGN KEY (AssignedAgentId) REFERENCES dbo.AppUser(UserId);';

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PropertyRequest_AssignedBy')
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.PropertyRequest WITH CHECK ADD CONSTRAINT FK_PropertyRequest_AssignedBy
                FOREIGN KEY (AssignedByUserId) REFERENCES dbo.AppUser(UserId);';

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PropertyRequest_ConvertedProduct')
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.PropertyRequest WITH CHECK ADD CONSTRAINT FK_PropertyRequest_ConvertedProduct
                FOREIGN KEY (ConvertedProductId) REFERENCES dbo.Product(ProductID);';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PropertyRequest') AND name = N'IX_PropertyRequest_AssignedAgentId')
        EXEC sys.sp_executesql N'CREATE INDEX IX_PropertyRequest_AssignedAgentId ON dbo.PropertyRequest(AssignedAgentId, Status);';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PropertyRequest') AND name = N'UX_PropertyRequest_ConvertedProductId')
        EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_PropertyRequest_ConvertedProductId ON dbo.PropertyRequest(ConvertedProductId) WHERE ConvertedProductId IS NOT NULL;';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PropertyRequestStatusHistory') AND name = N'IX_PropertyRequestStatusHistory_Request')
        EXEC sys.sp_executesql N'CREATE INDEX IX_PropertyRequestStatusHistory_Request ON dbo.PropertyRequestStatusHistory(PropertyRequestId, ChangedAt);';

    COMMIT TRANSACTION;
    PRINT '006_property_request_workflow.sql tamamlandi.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

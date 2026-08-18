-- Ayni ilan talebi formunun birden fazla kez kaydedilmesini engeller.
-- 006_property_request_workflow.sql sonrasinda calistirilmalidir.
USE RealEstate;
GO

SET XACT_ABORT ON;
IF @@TRANCOUNT <> 0
    THROW 51040, 'Bu oturumda acik transaction var. Migrationi calistirmadan once transactioni sonlandirin.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.PropertyRequest', N'SubmissionKey') IS NULL
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.PropertyRequest
            ADD SubmissionKey UNIQUEIDENTIFIER NULL;';

    IF NOT EXISTS (
        SELECT 1
        FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.PropertyRequest')
          AND name = N'CK_PropertyRequest_SubmissionKey_NotEmpty'
    )
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.PropertyRequest WITH CHECK
            ADD CONSTRAINT CK_PropertyRequest_SubmissionKey_NotEmpty
            CHECK (SubmissionKey IS NULL OR SubmissionKey <> ''00000000-0000-0000-0000-000000000000'');';

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.PropertyRequest')
          AND name = N'UX_PropertyRequest_SubmissionKey'
    )
        EXEC sys.sp_executesql N'
            CREATE UNIQUE INDEX UX_PropertyRequest_SubmissionKey
            ON dbo.PropertyRequest(SubmissionKey)
            WHERE SubmissionKey IS NOT NULL;';

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.PropertyRequest')
          AND name = N'IX_PropertyRequest_DuplicateGuard'
    )
        EXEC sys.sp_executesql N'
            CREATE INDEX IX_PropertyRequest_DuplicateGuard
            ON dbo.PropertyRequest(AppUserId, RequestDate)
            INCLUDE (Status, CategoryID, Title, City, District, Price);';

    COMMIT TRANSACTION;
    PRINT '007_property_request_idempotency.sql tamamlandi.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

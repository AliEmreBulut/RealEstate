-- Danışman hesaplarında bilinen/sabit parola kullanımını kaldırır.
-- Ham davet tokenı saklanmaz; yalnız SHA-256 özeti ve son kullanma zamanı tutulur.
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

    IF COL_LENGTH(N'dbo.AppUser', N'PasswordSetupTokenHash') IS NULL
        EXEC(N'ALTER TABLE dbo.AppUser ADD PasswordSetupTokenHash VARBINARY(32) NULL;');

    IF COL_LENGTH(N'dbo.AppUser', N'PasswordSetupExpiresAt') IS NULL
        EXEC(N'ALTER TABLE dbo.AppUser ADD PasswordSetupExpiresAt DATETIME2(0) NULL;');

    IF OBJECT_ID(N'dbo.CK_AppUser_PasswordSetupToken', N'C') IS NULL
        EXEC(N'
            ALTER TABLE dbo.AppUser WITH CHECK ADD CONSTRAINT CK_AppUser_PasswordSetupToken
                CHECK (
                    (PasswordSetupTokenHash IS NULL AND PasswordSetupExpiresAt IS NULL)
                    OR
                    (PasswordSetupTokenHash IS NOT NULL AND PasswordSetupExpiresAt IS NOT NULL)
                );
        ');

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.AppUser')
          AND name = N'UX_AppUser_PasswordSetupTokenHash'
    )
        EXEC(N'
            CREATE UNIQUE NONCLUSTERED INDEX UX_AppUser_PasswordSetupTokenHash
                ON dbo.AppUser(PasswordSetupTokenHash)
                WHERE PasswordSetupTokenHash IS NOT NULL;
        ');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

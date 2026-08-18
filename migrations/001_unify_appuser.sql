-- AppUser + RoleType birlestirme migrasyonu
-- Calistirmadan once RealEstate veritabaninin yedegini alin.
-- Script idempotent olacak sekilde tasarlanmistir ve yari uygulanmis durumda tekrar calistirilabilir.
USE RealEstate;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.AppUser', N'U') IS NULL
        THROW 51000, 'dbo.AppUser tablosu bulunamadi. Migration durduruldu.', 1;

    IF OBJECT_ID(N'dbo.Product', N'U') IS NULL
        THROW 51001, 'dbo.Product tablosu bulunamadi. Migration durduruldu.', 1;

    -- 1. IsActive kolonu
    IF COL_LENGTH(N'dbo.AppUser', N'IsActive') IS NULL
    BEGIN
        EXEC sys.sp_executesql
            N'ALTER TABLE dbo.AppUser
              ADD IsActive BIT NOT NULL
                  CONSTRAINT DF_AppUser_IsActive DEFAULT (1);';
    END;

    -- 2. RoleType kolonu
    IF COL_LENGTH(N'dbo.AppUser', N'RoleType') IS NULL
    BEGIN
        EXEC sys.sp_executesql
            N'ALTER TABLE dbo.AppUser ADD RoleType TINYINT NULL;';
    END;

    -- 3. Employee -> AppUser veri birlestirme
    IF OBJECT_ID(N'dbo.Employee', N'U') IS NOT NULL
    BEGIN
        EXEC sys.sp_executesql N'
            UPDATE u
            SET
                u.NameSurname = COALESCE(NULLIF(u.NameSurname, ''''), e.Name),
                u.Email = COALESCE(NULLIF(u.Email, ''''), e.Mail),
                u.PhoneNumber = COALESCE(NULLIF(u.PhoneNumber, ''''), e.PhoneNumber),
                u.ImageUrl = COALESCE(NULLIF(u.ImageUrl, ''''), e.ImageUrl),
                u.Title = COALESCE(NULLIF(u.Title, ''''), e.Title),
                u.IsActive = CASE WHEN e.Status = 0 THEN 0 ELSE u.IsActive END
            FROM dbo.AppUser u
            INNER JOIN dbo.Employee e ON
                (u.Email IS NOT NULL AND u.Email <> '''' AND LOWER(u.Email) = LOWER(e.Mail))
                OR (u.NameSurname IS NOT NULL AND u.NameSurname = e.Name);';

        IF COL_LENGTH(N'dbo.AppUser', N'UserRole') IS NOT NULL
        BEGIN
            EXEC sys.sp_executesql N'
                INSERT INTO dbo.AppUser
                    (Username, Password, NameSurname, Email, PhoneNumber, ImageUrl, Title, IsActive, UserRole)
                SELECT
                    COALESCE(NULLIF(LOWER(LTRIM(RTRIM(e.Mail))), ''''), LOWER(REPLACE(e.Name, '' '', ''''))),
                    N''$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy'',
                    e.Name, e.Mail, e.PhoneNumber, e.ImageUrl, e.Title, e.Status, 3
                FROM dbo.Employee e
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM dbo.AppUser u
                    WHERE (u.Email IS NOT NULL AND u.Email <> '''' AND LOWER(u.Email) = LOWER(e.Mail))
                       OR u.NameSurname = e.Name
                       OR u.Username = COALESCE(
                           NULLIF(LOWER(LTRIM(RTRIM(e.Mail))), ''''),
                           LOWER(REPLACE(e.Name, '' '', ''''))
                       )
                );';
        END;
        ELSE
        BEGIN
            EXEC sys.sp_executesql N'
                INSERT INTO dbo.AppUser
                    (Username, Password, NameSurname, Email, PhoneNumber, ImageUrl, Title, IsActive, RoleType)
                SELECT
                    COALESCE(NULLIF(LOWER(LTRIM(RTRIM(e.Mail))), ''''), LOWER(REPLACE(e.Name, '' '', ''''))),
                    N''$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy'',
                    e.Name, e.Mail, e.PhoneNumber, e.ImageUrl, e.Title, e.Status, 3
                FROM dbo.Employee e
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM dbo.AppUser u
                    WHERE (u.Email IS NOT NULL AND u.Email <> '''' AND LOWER(u.Email) = LOWER(e.Mail))
                       OR u.NameSurname = e.Name
                       OR u.Username = COALESCE(
                           NULLIF(LOWER(LTRIM(RTRIM(e.Mail))), ''''),
                           LOWER(REPLACE(e.Name, '' '', ''''))
                       )
                );';
        END;
    END;

    -- 4. Product.AppUserId backfill
    IF COL_LENGTH(N'dbo.Product', N'EmployeeID') IS NOT NULL
    BEGIN
        IF OBJECT_ID(N'dbo.Employee', N'U') IS NOT NULL
        BEGIN
            EXEC sys.sp_executesql N'
                UPDATE p
                SET p.AppUserId = u.UserId
                FROM dbo.Product p
                INNER JOIN dbo.Employee e ON p.EmployeeID = e.EmployeeID
                INNER JOIN dbo.AppUser u ON
                    (u.Email IS NOT NULL AND u.Email <> '''' AND LOWER(u.Email) = LOWER(e.Mail))
                    OR u.NameSurname = e.Name
                WHERE p.AppUserId IS NULL;';
        END;

        EXEC sys.sp_executesql N'
            IF EXISTS (
                SELECT 1
                FROM dbo.Product
                WHERE EmployeeID IS NOT NULL
                  AND AppUserId IS NULL
            )
                THROW 51002,
                    ''AppUserId atanmamis Product kayitlari var. EmployeeID kaldirilmadan once eslemeyi duzeltin.'',
                    1;';
    END;

    -- 5. UserRole -> RoleType normalizasyonu
    IF COL_LENGTH(N'dbo.AppUser', N'UserRole') IS NOT NULL
    BEGIN
        EXEC sys.sp_executesql N'
            UPDATE dbo.AppUser
            SET RoleType = CASE
                WHEN LTRIM(RTRIM(CONVERT(NVARCHAR(50), UserRole))) IN (''1'', ''Admin'') THEN 1
                WHEN LTRIM(RTRIM(CONVERT(NVARCHAR(50), UserRole))) IN (''2'', ''Member'') THEN 2
                WHEN LTRIM(RTRIM(CONVERT(NVARCHAR(50), UserRole))) IN
                     (''3'', ''4'', ''Agent'', ''Manager'', ''Visitor'')
                     AND Title IS NOT NULL AND Title <> '''' THEN 3
                WHEN LTRIM(RTRIM(CONVERT(NVARCHAR(50), UserRole))) IN
                     (''3'', ''4'', ''Agent'', ''Manager'') THEN 3
                WHEN LTRIM(RTRIM(CONVERT(NVARCHAR(50), UserRole))) = ''Visitor'' THEN 2
                WHEN TRY_CAST(UserRole AS TINYINT) BETWEEN 1 AND 3 THEN TRY_CAST(UserRole AS TINYINT)
                ELSE 2
            END
            WHERE RoleType IS NULL;';
    END;

    EXEC sys.sp_executesql N'
        UPDATE dbo.AppUser
        SET RoleType = 2
        WHERE RoleType IS NULL OR RoleType NOT IN (1, 2, 3);';

    -- 6. UserRole kaldir
    IF COL_LENGTH(N'dbo.AppUser', N'UserRole') IS NOT NULL
    BEGIN
        DECLARE @dfName SYSNAME;

        SELECT @dfName = dc.name
        FROM sys.default_constraints dc
        INNER JOIN sys.columns c
            ON dc.parent_object_id = c.object_id
           AND dc.parent_column_id = c.column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.AppUser')
          AND c.name = N'UserRole';

        IF @dfName IS NOT NULL
        BEGIN
            DECLARE @dropDfSql NVARCHAR(MAX);
            SET @dropDfSql = N'ALTER TABLE dbo.AppUser DROP CONSTRAINT ' + QUOTENAME(@dfName) + N';';
            EXEC sys.sp_executesql @dropDfSql;
        END;

        EXEC sys.sp_executesql N'ALTER TABLE dbo.AppUser DROP COLUMN UserRole;';
    END;

    EXEC sys.sp_executesql
        N'ALTER TABLE dbo.AppUser ALTER COLUMN RoleType TINYINT NOT NULL;';

    IF NOT EXISTS (
        SELECT 1
        FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.AppUser')
          AND name = N'CK_AppUser_RoleType'
    )
    BEGIN
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.AppUser WITH CHECK
            ADD CONSTRAINT CK_AppUser_RoleType
                CHECK (RoleType IN (1, 2, 3));

            ALTER TABLE dbo.AppUser
            CHECK CONSTRAINT CK_AppUser_RoleType;';
    END;

    -- 7. Product.EmployeeID kaldir
    IF COL_LENGTH(N'dbo.Product', N'EmployeeID') IS NOT NULL
    BEGIN
        DECLARE @prodEmpFk SYSNAME;

        SELECT TOP (1) @prodEmpFk = fk.name
        FROM sys.foreign_keys fk
        INNER JOIN sys.foreign_key_columns fkc
            ON fk.object_id = fkc.constraint_object_id
        INNER JOIN sys.columns c
            ON fkc.parent_object_id = c.object_id
           AND fkc.parent_column_id = c.column_id
        WHERE fk.parent_object_id = OBJECT_ID(N'dbo.Product')
          AND c.name = N'EmployeeID';

        IF @prodEmpFk IS NOT NULL
        BEGIN
            DECLARE @dropFkSql NVARCHAR(MAX);
            SET @dropFkSql = N'ALTER TABLE dbo.Product DROP CONSTRAINT ' + QUOTENAME(@prodEmpFk) + N';';
            EXEC sys.sp_executesql @dropFkSql;
        END;

        EXEC sys.sp_executesql N'ALTER TABLE dbo.Product DROP COLUMN EmployeeID;';
    END;

    -- 8. Employee tablosunu kaldir
    IF OBJECT_ID(N'dbo.Employee', N'U') IS NOT NULL
    BEGIN
        EXEC sys.sp_executesql N'
            IF EXISTS (
                SELECT 1
                FROM dbo.Employee e
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM dbo.AppUser u
                    WHERE (u.Email IS NOT NULL AND u.Email <> '''' AND LOWER(u.Email) = LOWER(e.Mail))
                       OR (u.NameSurname IS NOT NULL AND u.NameSurname = e.Name)
                )
            )
                THROW 51003,
                    ''AppUser tablosuna aktarilmamis Employee kayitlari var. Employee tablosu silinmedi.'',
                    1;

            DROP TABLE dbo.Employee;';
    END;

    COMMIT TRANSACTION;
    PRINT '001_unify_appuser.sql basariyla tamamlandi.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
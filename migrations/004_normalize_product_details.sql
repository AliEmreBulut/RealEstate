-- LivingRoomCount alanini Product tablosundan ProductDetails tablosuna tasir.
-- Script tekrar calistirilabilir; ikinci ve sonraki calistirmalarda veri/DDL degisikligi yapmaz.
USE RealEstate;
GO

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Product', N'U') IS NULL
        THROW 51020, 'dbo.Product tablosu bulunamadi.', 1;

    IF OBJECT_ID(N'dbo.ProductDetails', N'U') IS NULL
        THROW 51021, 'dbo.ProductDetails tablosu bulunamadi.', 1;

    IF COL_LENGTH(N'dbo.ProductDetails', N'LivingRoomCount') IS NULL
        ALTER TABLE dbo.ProductDetails ADD LivingRoomCount INT NULL;

    -- Kolon daha once tasinmissa Product tarafina referans veren ifadeler derlenmemelidir.
    -- Bu nedenle backfill ve kaynak kolonun kaldirilmasi dinamik SQL ile yapilir.
    IF COL_LENGTH(N'dbo.Product', N'LivingRoomCount') IS NOT NULL
    BEGIN
        EXEC sys.sp_executesql N'
            INSERT INTO dbo.ProductDetails (ProductID, LivingRoomCount)
            SELECT p.ProductID, p.LivingRoomCount
            FROM dbo.Product AS p
            WHERE p.LivingRoomCount IS NOT NULL
              AND NOT EXISTS (
                  SELECT 1
                  FROM dbo.ProductDetails AS pd
                  WHERE pd.ProductID = p.ProductID
              );

            UPDATE pd
            SET pd.LivingRoomCount = p.LivingRoomCount
            FROM dbo.ProductDetails AS pd
            INNER JOIN dbo.Product AS p ON p.ProductID = pd.ProductID
            WHERE p.LivingRoomCount IS NOT NULL;

            IF EXISTS (
                SELECT 1
                FROM dbo.Product AS p
                WHERE p.LivingRoomCount IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1
                      FROM dbo.ProductDetails AS pd
                      WHERE pd.ProductID = p.ProductID
                        AND pd.LivingRoomCount = p.LivingRoomCount
                  )
            )
                THROW 51022, ''LivingRoomCount backfill dogrulamasi basarisiz oldu.'', 1;
        ';

        DECLARE @DefaultConstraintName sysname;

        SELECT @DefaultConstraintName = dc.name
        FROM sys.default_constraints AS dc
        INNER JOIN sys.columns AS col
            ON col.object_id = dc.parent_object_id
           AND col.column_id = dc.parent_column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Product')
          AND col.name = N'LivingRoomCount';

        IF @DefaultConstraintName IS NOT NULL
        BEGIN
            DECLARE @dropDfSql NVARCHAR(MAX);
            SET @dropDfSql = N'ALTER TABLE dbo.Product DROP CONSTRAINT ' + QUOTENAME(@DefaultConstraintName) + N';';
            EXEC sys.sp_executesql @dropDfSql;
        END;

        EXEC sys.sp_executesql N'ALTER TABLE dbo.Product DROP COLUMN LivingRoomCount;';
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

PRINT '004_normalize_product_details.sql tamamlandi.';
GO
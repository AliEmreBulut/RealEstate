-- Product.Type kolonundaki aksansiz eski degerleri ('Satilik'/'Kiralik') kanonik
-- Turkce yazimlarina ('Satılık'/'Kiralık') tasir. Veritabani Turkish_CI_AS oldugu icin
-- bu iki yazim farkli degerlerdir ve istatistik/filtre sorgularinin sifir donmesine yol aciyordu.
-- Script tekrar calistirilabilir; ikinci ve sonraki calistirmalarda satir guncellemez.
USE RealEstate;
GO

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Product', N'U') IS NULL
        THROW 51110, 'dbo.Product tablosu bulunamadi.', 1;

    UPDATE dbo.Product
    SET Type = N'Satılık'
    WHERE Type COLLATE Latin1_General_BIN2 = N'Satilik' COLLATE Latin1_General_BIN2;

    UPDATE dbo.Product
    SET Type = N'Kiralık'
    WHERE Type COLLATE Latin1_General_BIN2 = N'Kiralik' COLLATE Latin1_General_BIN2;

    IF EXISTS (
        SELECT 1
        FROM dbo.Product
        WHERE Type COLLATE Latin1_General_BIN2 IN
            (N'Satilik' COLLATE Latin1_General_BIN2, N'Kiralik' COLLATE Latin1_General_BIN2)
    )
        THROW 51111, 'Product.Type normalizasyonu dogrulanamadi.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

PRINT '011_normalize_product_type.sql tamamlandi.';
GO

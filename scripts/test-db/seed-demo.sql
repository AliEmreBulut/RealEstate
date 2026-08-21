:setvar TestDatabase "RealEstateTests"

USE [$(TestDatabase)];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF DB_NAME() <> N'$(TestDatabase)' OR DB_NAME() NOT LIKE N'%Tests'
    THROW 51130, 'Demo seed yalnizca Tests ile biten hedef veritabaninda calistirilabilir.', 1;

IF EXISTS (SELECT 1 FROM dbo.Product WHERE PortfolioNo = N'DEMO-0001')
BEGIN
    PRINT 'Demo verisi zaten yuklu; seed-demo atlandi.';
    RETURN;
END;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @PasswordHash NVARCHAR(100) = N'$2a$11$1NMk3cRCCvjOyriY6E6pPeFOrlnqG8Pt9ffSBNm1cnMdn/AyO.KtC';
    DECLARE @AgentId INT = (SELECT UserId FROM dbo.AppUser WHERE Username = N'agent.test');
    DECLARE @AdminId INT = (SELECT UserId FROM dbo.AppUser WHERE Username = N'admin.test');
    DECLARE @MemberId INT = (SELECT UserId FROM dbo.AppUser WHERE Username = N'member.test');

    IF @AgentId IS NULL OR @AdminId IS NULL
        THROW 51131, 'Demo seed icin admin.test ve agent.test kullanicilari gerekli.', 1;

    INSERT INTO dbo.AppUser
        (Username, Password, NameSurname, Email, PhoneNumber, ImageUrl, Title, IsActive, RoleType, AuthVersion)
    SELECT seed.Username, @PasswordHash, seed.NameSurname, seed.Email, seed.PhoneNumber,
           seed.ImageUrl, seed.Title, 1, CAST(3 AS TINYINT), 0
    FROM (VALUES
        (N'ayse.demo', N'Ayse Demir',   N'ayse.demo@example.invalid',  N'5321112233', N'/starter/assets/images/team2.jpg', N'Emlak Uzmani'),
        (N'mehmet.demo', N'Mehmet Kaya', N'mehmet.demo@example.invalid', N'5442223344', N'/starter/assets/images/team3.jpg', N'Kidemli Danisman')
    ) seed(Username, NameSurname, Email, PhoneNumber, ImageUrl, Title)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.AppUser u WHERE u.Username = seed.Username);

    DECLARE @AgentAyseId INT = (SELECT UserId FROM dbo.AppUser WHERE Username = N'ayse.demo');

    INSERT INTO dbo.Category (CategoryName, CategoryStatus)
    SELECT seed.CategoryName, 1
    FROM (VALUES
        (N'Daire'),
        (N'Arsa'),
        (N'İş Yeri')
    ) seed(CategoryName)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Category c WHERE c.CategoryName = seed.CategoryName);

    DECLARE @CatDaire INT = (SELECT CategoryID FROM dbo.Category WHERE CategoryName = N'Daire');
    DECLARE @CatArsa INT = (SELECT CategoryID FROM dbo.Category WHERE CategoryName = N'Arsa');
    DECLARE @CatIsYeri INT = (SELECT CategoryID FROM dbo.Category WHERE CategoryName = N'İş Yeri');

    INSERT INTO dbo.BottomGrid (Icon, Title, Description)
    SELECT seed.Icon, seed.Title, seed.Description
    FROM (VALUES
        (N'fa fa-home',        N'Genis Portfoy',      N'Konut, arsa ve ticari gayrimenkul secenekleri tek cati altinda.'),
        (N'fa fa-handshake',   N'Guvenilir Danisman', N'Her ilan deneyimli danismanlarimiz tarafindan yonetilir.'),
        (N'fa fa-map-marker',  N'Konum Analizi',      N'Bolge raporlari ve yatirim potansiyeli degerlendirmesi.'),
        (N'fa fa-shield-alt',  N'Seffaf Surec',       N'Ilan yayinindan sozlesmeye kadar tum adimlar kayit altinda.')
    ) seed(Icon, Title, Description)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.BottomGrid);

    IF NOT EXISTS (SELECT 1 FROM dbo.WhoWeAreDetail)
        INSERT INTO dbo.WhoWeAreDetail (Title, Subtitle, Description1, Description2)
        VALUES (
            N'Real Estate',
            N'Gayrimenkulde guvenilir cozum ortaginiz',
            N'Yillardir konut ve ticari gayrimenkul alaninda musterilerimize seffaf, hizli ve profesyonel hizmet sunuyoruz.',
            N'Danisman agimiz, dijital vitrinimiz ve operasyon ekibimiz ile alici ve saticiyi guvenle bulusturuyoruz.'
        );

    INSERT INTO dbo.Service (ServiceName, ServiceStatus)
    SELECT seed.ServiceName, 1
    FROM (VALUES
        (N'Konut Satisi'),
        (N'Konut Kiralama'),
        (N'Arsa & Arazi'),
        (N'Ticari Gayrimenkul'),
        (N'Yatirim Danismanligi'),
        (N'Ekspertiz Koordinasyonu')
    ) seed(ServiceName)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Service s WHERE s.ServiceName = seed.ServiceName);

    INSERT INTO dbo.PopularLocation (CityName, ImageUrl)
    SELECT seed.CityName, seed.ImageUrl
    FROM (VALUES
        (N'Istanbul', N'/starter/assets/images/p1.jpg'),
        (N'Ankara',   N'/starter/assets/images/p2.jpg'),
        (N'Izmir',    N'/starter/assets/images/p3.jpg'),
        (N'Antalya',  N'/starter/assets/images/p4.jpg'),
        (N'Bursa',    N'/starter/assets/images/p5.jpg')
    ) seed(CityName, ImageUrl)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PopularLocation);

    INSERT INTO dbo.Testimonial (NameSurname, Title, Comment, Status)
    SELECT seed.NameSurname, seed.Title, seed.Comment, 1
    FROM (VALUES
        (N'Elif Yilmaz',  N'Ev Satin Aldi',     N'Surec boyunca bilgilendirildim, randevu ve evrak islemleri cok hizli ilerledi.'),
        (N'Can Ozturk',   N'Kiraci',            N'Aradigim kriterlere uygun daireyi kisa surede buldular, tavsiye ederim.'),
        (N'Selin Arslan', N'Yatirimci',         N'Bolge analizi ve fiyat karsilastirmasi sayesinde dogru karar verdim.'),
        (N'Mert Koc',     N'Is Yeri Sahibi',    N'Ticari portfoy yonetimi konusunda profesyonel destek aldik.')
    ) seed(NameSurname, Title, Comment)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Testimonial);

    DECLARE @Listings TABLE (
        PortfolioNo NVARCHAR(20) NOT NULL PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Price DECIMAL(18,2) NOT NULL,
        City NVARCHAR(100) NOT NULL,
        District NVARCHAR(100) NOT NULL,
        CoverImage NVARCHAR(200) NOT NULL,
        Description NVARCHAR(500) NOT NULL,
        Address NVARCHAR(200) NOT NULL,
        DealOfTheDay BIT NOT NULL,
        CategoryID INT NOT NULL,
        Type NVARCHAR(20) NOT NULL,
        AgentId INT NOT NULL,
        RoomCount TINYINT NULL,
        BathCount TINYINT NULL,
        BedRoomCount TINYINT NULL,
        ProductSize INT NULL,
        BuiltYear INT NULL,
        Image2 NVARCHAR(200) NULL
    );

    INSERT INTO @Listings VALUES
        (N'DEMO-0001', N'Modern 3+1 Daire - Kadikoy',           4250000, N'Istanbul', N'Kadikoy',    N'/starter/assets/images/p1.jpg', N'Metro ve sahile yurume mesafesinde, acik mutfakli modern daire.',           N'Caferaga Mah. Moda Cad. No:12', 1, @CatDaire,   N'Satilik',  @AgentId,      3, 1, 2, 125, 2019, N'/starter/assets/images/p2.jpg'),
        (N'DEMO-0002', N'Bahceli Villa - Cesme',                9800000, N'Izmir',    N'Cesme',      N'/starter/assets/images/p2.jpg', N'Deniz manzarali, ozel havuzlu mustakil villa.',                               N'Alacati Yolu uzeri No:45',     1, @CatDaire,   N'Satilik',  @AgentId,      5, 3, 4, 280, 2021, N'/starter/assets/images/p3.jpg'),
        (N'DEMO-0003', N'Merkezi 2+1 Kiralik Daire - Cankaya',  28000,   N'Ankara',   N'Cankaya',    N'/starter/assets/images/p3.jpg', N'Esya dahil, metroya 5 dk mesafede aydinlik daire.',                          N'Kizilay Mah. Ataturk Bulvari',  0, @CatDaire,   N'Kiralik',  @AgentAyseId,  2, 1, 1, 95,  2017, N'/starter/assets/images/p4.jpg'),
        (N'DEMO-0004', N'Imarli Arsa - Beykoz',                 6500000, N'Istanbul', N'Beykoz',     N'/starter/assets/images/p4.jpg', N'Yola cepheli, imar durumu konut alani.',                                      N'Riva yolu uzeri parsel 18',     0, @CatArsa,    N'Satilik',  @AgentId,      NULL, NULL, NULL, 850, NULL, N'/starter/assets/images/p5.jpg'),
        (N'DEMO-0005', N'Corner Dukkan - Besiktas',             5200000, N'Istanbul', N'Besiktas',   N'/starter/assets/images/p5.jpg', N'Ana cadde uzerinde yuksek yaya trafigi olan ticari birim.',                  N'Barbaros Bulvari No:88',        1, @CatIsYeri,  N'Satilik',  @AgentAyseId,  NULL, NULL, NULL, 110, 2015, N'/starter/assets/images/p1.jpg'),
        (N'DEMO-0006', N'Lüks 4+1 Daire - Nisantasi',           12500000,N'Istanbul', N'Sisli',      N'/starter/assets/images/p1.jpg', N'Akilli ev sistemli, kapali otoparkli rezidans dairesi.',                     N'Nisantasi Mah. Abdi Ipekci Cad.',0, @CatDaire,  N'Satilik',  @AgentId,      4, 2, 3, 185, 2022, N'/starter/assets/images/p2.jpg'),
        (N'DEMO-0007', N'Yatirimlik Arsa - Urla',               3200000, N'Izmir',    N'Urla',       N'/starter/assets/images/p2.jpg', N'Zeytinlik icerisinde imarli arazi.',                                          N'Urla Bag yolu No:3',            0, @CatArsa,    N'Satilik',  @AgentAyseId,  NULL, NULL, NULL, 1200, NULL, N'/starter/assets/images/p3.jpg'),
        (N'DEMO-0008', N'1+1 Stüdyo Kiralik - Alsancak',        18500,   N'Izmir',    N'Konak',      N'/starter/assets/images/p3.jpg', N'Esya dahil, deniz manzarali kompakt daire.',                                  N'Alsancak Kordon',               0, @CatDaire,   N'Kiralik',  @AgentId,      1, 1, 1, 55,  2018, N'/starter/assets/images/p4.jpg'),
        (N'DEMO-0009', N'Plaza Katı Ofis - Levent',             8900000, N'Istanbul', N'Besiktas',   N'/starter/assets/images/p4.jpg', N'A+ plaza, 320 m2 acik ofis alani.',                                           N'Levent Mah. Buyukdere Cad.',    0, @CatIsYeri,  N'Satilik',  @AgentAyseId,  NULL, NULL, NULL, 320, 2020, N'/starter/assets/images/p5.jpg'),
        (N'DEMO-0010', N'Aile Evi - Nilufer',                   3750000, N'Bursa',    N'Nilufer',    N'/starter/assets/images/p5.jpg', N'Bahce katli, site icerisinde guvenlikli konut.',                              N'Gorukle Mah. Universite Cad.',  0, @CatDaire,   N'Satilik',  @AgentId,      3, 2, 2, 140, 2016, N'/starter/assets/images/p1.jpg'),
        (N'DEMO-0011', N'Gunluk Kiralik Yazlik - Konyaalti',    45000,   N'Antalya',  N'Konyaalti',  N'/starter/assets/images/p1.jpg', N'Havuzlu site, denize yakin yazlik daire.',                                    N'Konyaalti Sahil yolu',          0, @CatDaire,   N'Kiralik',  @AgentAyseId,  2, 1, 1, 90,  2019, N'/starter/assets/images/p2.jpg'),
        (N'DEMO-0012', N'Tarla - Silivri',                      2100000, N'Istanbul', N'Silivri',    N'/starter/assets/images/p2.jpg', N'Toplu tasima hatlarina yakin tarim arazisi.',                                 N'Silivri merkez koy yolu',       0, @CatArsa,    N'Satilik',  @AgentId,      NULL, NULL, NULL, 5000, NULL, N'/starter/assets/images/p3.jpg');

    -- Fix Turkish Type values (PropertyFeatureBuilder expects Satılık/Kiralık)
    UPDATE @Listings SET Type = N'Satılık' WHERE Type = N'Satilik';
    UPDATE @Listings SET Type = N'Kiralık' WHERE Type = N'Kiralik';

    SET @AgentAyseId = COALESCE(@AgentAyseId, @AgentId);

    DECLARE @PortfolioNo NVARCHAR(20);
    DECLARE @Title NVARCHAR(200);
    DECLARE @Price DECIMAL(18,2);
    DECLARE @City NVARCHAR(100);
    DECLARE @District NVARCHAR(100);
    DECLARE @CoverImage NVARCHAR(200);
    DECLARE @Description NVARCHAR(500);
    DECLARE @Address NVARCHAR(200);
    DECLARE @DealOfTheDay BIT;
    DECLARE @CategoryID INT;
    DECLARE @Type NVARCHAR(20);
    DECLARE @ListingAgentId INT;
    DECLARE @RoomCount TINYINT;
    DECLARE @BathCount TINYINT;
    DECLARE @BedRoomCount TINYINT;
    DECLARE @ProductSize INT;
    DECLARE @BuiltYear INT;
    DECLARE @Image2 NVARCHAR(200);
    DECLARE @NewProductId INT;

    DECLARE listing_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT PortfolioNo, Title, Price, City, District, CoverImage, Description, Address,
               DealOfTheDay, CategoryID, Type, AgentId, RoomCount, BathCount, BedRoomCount,
               ProductSize, BuiltYear, Image2
        FROM @Listings;

    OPEN listing_cursor;
    FETCH NEXT FROM listing_cursor INTO
        @PortfolioNo, @Title, @Price, @City, @District, @CoverImage, @Description, @Address,
        @DealOfTheDay, @CategoryID, @Type, @ListingAgentId, @RoomCount, @BathCount, @BedRoomCount,
        @ProductSize, @BuiltYear, @Image2;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        INSERT INTO dbo.Product
            (Title, Price, City, District, CoverImage, Description, Address, DealOfTheDay,
             CategoryID, Type, Location, CreatedDate, IsApproved, AppUserId, PortfolioNo,
             InitialAgentId, LastPublishedPrice)
        VALUES
            (@Title, @Price, @City, @District, @CoverImage, @Description, @Address, @DealOfTheDay,
             @CategoryID, @Type, @City + N'/' + @District, DATEADD(DAY, -ABS(CHECKSUM(@PortfolioNo)) % 120, GETDATE()),
             1, @ListingAgentId, @PortfolioNo, @ListingAgentId, @Price);

        SET @NewProductId = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.ProductDetails
            (ProductID, RoomCount, BathCount, BedRoomCount, ProductSize, LivingRoomCount, BuiltYear, Heating, Balcony, Elevator, InSite, EligibleForCredit)
        VALUES
            (@NewProductId, @RoomCount, @BathCount, @BedRoomCount, @ProductSize,
             CASE WHEN @RoomCount IS NULL THEN NULL ELSE 1 END,
             @BuiltYear,
             CASE WHEN @CategoryID = @CatArsa THEN NULL ELSE N'Kombi' END,
             CASE WHEN @CategoryID = @CatDaire THEN 1 ELSE NULL END,
             CASE WHEN @CategoryID = @CatDaire AND @ProductSize >= 100 THEN 1 ELSE NULL END,
             CASE WHEN @ProductSize >= 120 THEN 1 ELSE NULL END,
             CASE WHEN @CategoryID <> @CatIsYeri THEN 1 ELSE NULL END);

        INSERT INTO dbo.ProductImage (ProductID, ImageUrl)
        VALUES (@NewProductId, @CoverImage);

        IF @Image2 IS NOT NULL
            INSERT INTO dbo.ProductImage (ProductID, ImageUrl)
            VALUES (@NewProductId, @Image2);

        FETCH NEXT FROM listing_cursor INTO
            @PortfolioNo, @Title, @Price, @City, @District, @CoverImage, @Description, @Address,
            @DealOfTheDay, @CategoryID, @Type, @ListingAgentId, @RoomCount, @BathCount, @BedRoomCount,
            @ProductSize, @BuiltYear, @Image2;
    END;

    CLOSE listing_cursor;
    DEALLOCATE listing_cursor;

    IF @MemberId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Favorites)
    BEGIN
        INSERT INTO dbo.Favorites (AppUserId, ProductId)
        SELECT @MemberId, p.ProductID
        FROM dbo.Product p
        WHERE p.PortfolioNo IN (N'DEMO-0001', N'DEMO-0006');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.PropertyRequest WHERE Title = N'Demo Talep - Uskudar 2+1')
    BEGIN
        INSERT INTO dbo.PropertyRequest
            (NameSurname, Email, PhoneNumber, Title, Description, Price, City, District,
             CategoryID, Status, AppUserId, SubmissionKey)
        VALUES
            (N'Demo Musteri A', N'demo.member.a@example.invalid', N'5559000001',
             N'Demo Talep - Uskudar 2+1', N'Uskudar bolgesinde satilik 2+1 araniyor.', 3200000,
             N'Istanbul', N'Uskudar', @CatDaire, N'Pending', @MemberId, NEWID()),
            (N'Demo Musteri B', N'demo.member.b@example.invalid', N'5559000002',
             N'Demo Talep - Cesme Villa', N'Yazlik villa icin degerlendirme talebi.', 7500000,
             N'Izmir', N'Cesme', @CatDaire, N'Pending', NULL, NEWID());

        INSERT INTO dbo.PropertyRequestStatusHistory (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, CustomerMessage)
        SELECT pr.PropertyRequestId, NULL, N'Pending', @MemberId, N'Talep alindi.'
        FROM dbo.PropertyRequest pr
        WHERE pr.Title LIKE N'Demo Talep%';
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Notification WHERE DeduplicationKey LIKE N'demo-%')
    BEGIN
        INSERT INTO dbo.Notification
            (RecipientUserId, Type, Title, Message, EntityType, EntityId, ActionUrl, DeduplicationKey)
        VALUES
            (@AdminId, N'PropertyRequestCreated', N'Yeni ilan talebi',
             N'Demo Musteri A yeni bir ilan talebi gonderdi.', N'PropertyRequest', NULL,
             N'/AdminPropertyRequest/Index', N'demo-notif-request-1'),
            (@AdminId, N'SystemInfo', N'Demo ortami hazir',
             N'Docker demo verisi yuklendi. Admin panelini gezebilirsiniz.', NULL, NULL,
             N'/Statistics/Index', N'demo-notif-welcome-1');
    END;

    COMMIT TRANSACTION;
    PRINT 'Demo verisi eklendi: 12 ilan, CMS icerikleri, 2 talep, 2 danisman.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO

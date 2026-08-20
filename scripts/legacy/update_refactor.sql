USE RealEstate;
GO

-- 1. Favoriler Tablosu Geliştirmeleri
IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'CreatedAt' AND Object_ID = Object_ID(N'Favorites'))
BEGIN
    ALTER TABLE Favorites ADD CreatedAt DATETIME DEFAULT GETDATE();
END
GO

-- Eğer mevcutsa kısıtlamayı düşürmek (hata almamak için)
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_Favorites_AppUser_Product' AND object_id = OBJECT_ID('Favorites'))
BEGIN
    ALTER TABLE Favorites DROP CONSTRAINT UQ_Favorites_AppUser_Product;
END
GO

ALTER TABLE Favorites ADD CONSTRAINT UQ_Favorites_AppUser_Product UNIQUE(AppUserId, ProductId);
GO

-- 2. Employee Tablosundaki Verileri AppUser Tablosuna Aktarma
-- Yeni rolleri 3 (Agent) olarak atıyoruz.
-- (Username olarak e.Name (boşluksuz küçük harf) kullanabiliriz)

INSERT INTO AppUser (NameSurname, Username, Password, UserRole, ImageUrl)
SELECT 
    Name, 
    LOWER(REPLACE(Name, ' ', '')), 
    '123456', -- Varsayılan şifre
    3, -- 3 = Agent / Danışman
    ImageUrl
FROM Employee
WHERE NOT EXISTS (
    SELECT 1 FROM AppUser WHERE NameSurname = Employee.Name
);
GO

-- 3. Product tablosundaki AppUserId alanını yeni AppUser Id'leri ile eşleştirme
UPDATE p
SET p.AppUserId = u.UserId
FROM Product p
INNER JOIN Employee e ON p.EmployeeId = e.EmployeeID
INNER JOIN AppUser u ON u.NameSurname = e.Name
WHERE p.AppUserId IS NULL;
GO

-- 4. Gerekirse Product'tan EmployeeId'yi silebiliriz, ama şimdilik veri kaybı olmaması için sadece FK'sini düşürüyoruz veya dokunmuyoruz.
-- Ancak projede artık EmployeeId yerine AppUserId kullanılacak!

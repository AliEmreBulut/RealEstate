USE RealEstate;
GO

DELETE FROM ProductDetails;
DELETE FROM Product;
DELETE FROM Category;
DELETE FROM Employee;
DELETE FROM PopularLocation;
DELETE FROM BottomGrid;
DELETE FROM Testimonial;
DELETE FROM WhoWeAreDetail;
DELETE FROM Service;

DBCC CHECKIDENT ('ProductDetails', RESEED, 0);
DBCC CHECKIDENT ('Product', RESEED, 0);
DBCC CHECKIDENT ('Category', RESEED, 0);
DBCC CHECKIDENT ('Employee', RESEED, 0);
DBCC CHECKIDENT ('PopularLocation', RESEED, 0);
DBCC CHECKIDENT ('BottomGrid', RESEED, 0);
DBCC CHECKIDENT ('Testimonial', RESEED, 0);
DBCC CHECKIDENT ('WhoWeAreDetail', RESEED, 0);
DBCC CHECKIDENT ('Service', RESEED, 0);

INSERT INTO Category (CategoryName, CategoryStatus) VALUES (N'Satılık', 1);
DECLARE @CatSatilik INT = SCOPE_IDENTITY();

INSERT INTO Category (CategoryName, CategoryStatus) VALUES (N'Kiralık', 1);
DECLARE @CatKiralik INT = SCOPE_IDENTITY();

INSERT INTO Employee (Name, Title, Mail, PhoneNumber, ImageUrl, Status) 
VALUES (N'Ahmet Yılmaz', N'Gayrimenkul Uzmanı', 'ahmet@test.com', '555-1234', '/starter/assets/images/team1.jpg', 1);
DECLARE @EmpID INT = SCOPE_IDENTITY();

-- 1. Satılık Daire
INSERT INTO Product (Title, Price, City, District, CoverImage, Description, Adress, DealOfTheDay, ProductCategory, EmployeeID)
VALUES (N'Boğaz Manzaralı Lüks Daire', 2500000, N'İstanbul', N'Beşiktaş', '/starter/assets/images/p1.jpg', N'Daire', N'Bebek Mah.', 1, @CatSatilik, @EmpID);
DECLARE @P1 INT = SCOPE_IDENTITY();

INSERT INTO ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, Price, Location, VideoUrl)
VALUES (@P1, 4, 2, 3, N'Yok', N'2020', 2500000, N'İstanbul, Beşiktaş', N'');

-- 2. Satılık Villa
INSERT INTO Product (Title, Price, City, District, CoverImage, Description, Adress, DealOfTheDay, ProductCategory, EmployeeID)
VALUES (N'Havuzlu Modern Villa', 5000000, N'Antalya', N'Kaş', '/starter/assets/images/p2.jpg', N'Villa', N'Kalkan Mevkii', 1, @CatSatilik, @EmpID);
DECLARE @P2 INT = SCOPE_IDENTITY();

INSERT INTO ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, Price, Location, VideoUrl)
VALUES (@P2, 5, 3, 4, N'2 Araçlık', N'2023', 5000000, N'Antalya, Kaş', N'');

-- 3. Kiralık Daire
INSERT INTO Product (Title, Price, City, District, CoverImage, Description, Adress, DealOfTheDay, ProductCategory, EmployeeID)
VALUES (N'Şehir Merkezinde 3+1', 25000, N'Ankara', N'Çankaya', '/starter/assets/images/p3.jpg', N'Daire', N'Kızılay', 0, @CatKiralik, @EmpID);
DECLARE @P3 INT = SCOPE_IDENTITY();

INSERT INTO ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, Price, Location, VideoUrl)
VALUES (@P3, 3, 1, 2, N'Yok', N'2005', 25000, N'Ankara, Çankaya', N'');

-- 4. Satılık Müstakil Ev
INSERT INTO Product (Title, Price, City, District, CoverImage, Description, Adress, DealOfTheDay, ProductCategory, EmployeeID)
VALUES (N'Doğa İçinde Müstakil Ev', 3500000, N'Muğla', N'Fethiye', '/starter/assets/images/p4.jpg', N'Müstakil Ev', N'Ölüdeniz', 1, @CatSatilik, @EmpID);
DECLARE @P4 INT = SCOPE_IDENTITY();

INSERT INTO ProductDetails (ProductID, RoomCount, BathCount, BedRoomCount, GarageSize, BuiltYear, Price, Location, VideoUrl)
VALUES (@P4, 4, 2, 3, N'1 Araçlık', N'2015', 3500000, N'Muğla, Fethiye', N'');

-- Insert PopularLocation
INSERT INTO PopularLocation (CityName, ImageUrl) VALUES (N'İstanbul', '/starter/assets/images/p1.jpg');
INSERT INTO PopularLocation (CityName, ImageUrl) VALUES (N'İzmir', '/starter/assets/images/p2.jpg');
INSERT INTO PopularLocation (CityName, ImageUrl) VALUES (N'Antalya', '/starter/assets/images/p3.jpg');
INSERT INTO PopularLocation (CityName, ImageUrl) VALUES (N'Muğla', '/starter/assets/images/p4.jpg');

-- BottomGrid
INSERT INTO BottomGrid (Icon, Title, Description) VALUES ('fa fa-home', N'Hayalinizdeki Ev', N'Bütçenize uygun binlerce ev arasından size en uygun olanı bulun.');
INSERT INTO BottomGrid (Icon, Title, Description) VALUES ('fa fa-handshake-o', N'Güvenli Alışveriş', N'Uzman kadromuzla tapu ve kredi işlemlerinizi kolayca halledin.');
INSERT INTO BottomGrid (Icon, Title, Description) VALUES ('fa fa-usd', N'En İyi Fiyat Garantisi', N'Piyasadaki en güncel ve doğru fiyatlarla yatırım yapın.');

-- Testimonials
INSERT INTO Testimonial (NameSurname, Tittle, Comment, Status) 
VALUES (N'Mehmet Yıldız', N'Müşteri', N'Ev alma sürecimizde bize çok yardımcı oldular. Harika bir ekip!', 1);
INSERT INTO Testimonial (NameSurname, Tittle, Comment, Status) 
VALUES (N'Fatma Şahin', N'Müşteri', N'Hızlı ve güvenilir hizmet. Çok teşekkür ederim.', 1);

-- WhoWeAre
INSERT INTO WhoWeAreDetail (Title, Subtitle, Description1, Description2)
VALUES (N'Biz Kimiz?', N'Gayrimenkulde Güvenin Adresi', N'Yılların verdiği tecrübe ile sizlere en iyi hizmeti sunmak için çalışıyoruz.', N'Müşteri memnuniyeti her zaman önceliğimizdir.');

-- Services
INSERT INTO Service (ServiceName, ServiceStatus) VALUES (N'Ücretsiz Ekspertiz', 1);
INSERT INTO Service (ServiceName, ServiceStatus) VALUES (N'Kredi Danışmanlığı', 1);
INSERT INTO Service (ServiceName, ServiceStatus) VALUES (N'Tapu İşlemleri Takibi', 1);

GO

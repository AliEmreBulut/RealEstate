ALTER TABLE AppUser ADD NameSurname nvarchar(100);
ALTER TABLE AppUser ADD Email nvarchar(100);
ALTER TABLE AppUser ADD PhoneNumber nvarchar(20);
ALTER TABLE AppUser ADD ImageUrl nvarchar(255);
GO

CREATE TABLE Favorites (
    FavoriteID int IDENTITY(1,1) PRIMARY KEY,
    AppUserId int NOT NULL,
    ProductId int NOT NULL,
    FOREIGN KEY (AppUserId) REFERENCES AppUser(UserId),
    FOREIGN KEY (ProductId) REFERENCES Product(ProductID)
);
GO

ALTER TABLE PropertyRequest ADD AppUserId int NULL;
GO
ALTER TABLE PropertyRequest ADD CONSTRAINT FK_PropertyRequest_AppUser FOREIGN KEY (AppUserId) REFERENCES AppUser(UserId);
GO

INSERT INTO AppUser (Username, Password, UserRole, NameSurname, Email, PhoneNumber, ImageUrl)
VALUES ('testuser', '$2a$11$qM/D6pUfI9D82.hR.S2uUOgR8l0j/8lVj89B6rQ0Xh6tM9B6rQ0Xh6t', '3', 'Test Kullanıcısı', 'test@example.com', '05551234567', 'team3.jpg');
GO

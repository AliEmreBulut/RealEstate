:setvar DatabaseName "RealEstateTests"

USE master;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF N'$(DatabaseName)' NOT LIKE N'%Tests'
    THROW 51200, 'Guvenlik nedeniyle baseline hedefi Tests ile bitmelidir.', 1;

IF DB_ID(N'$(DatabaseName)') IS NOT NULL
    THROW 51201, 'Hedef veritabani zaten var. Yeniden kurulum icin setup-test-database.ps1 -Recreate kullanin.', 1;
GO

CREATE DATABASE [$(DatabaseName)] COLLATE Turkish_CI_AS;
GO

USE [$(DatabaseName)];
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
GO

CREATE TABLE dbo.AppUser (
    UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppUser PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    NameSurname NVARCHAR(100) NULL,
    Email NVARCHAR(100) NULL,
    PhoneNumber NVARCHAR(20) NULL,
    ImageUrl NVARCHAR(255) NULL,
    Title NVARCHAR(100) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_AppUser_IsActive DEFAULT (1),
    RoleType TINYINT NOT NULL,
    AuthVersion INT NOT NULL CONSTRAINT DF_AppUser_AuthVersion DEFAULT (0),
    PasswordSetupTokenHash VARBINARY(32) NULL,
    PasswordSetupExpiresAt DATETIME2(0) NULL,
    CONSTRAINT CK_AppUser_RoleType CHECK (RoleType IN (1, 2, 3)),
    CONSTRAINT CK_AppUser_PasswordSetupToken CHECK (
        (PasswordSetupTokenHash IS NULL AND PasswordSetupExpiresAt IS NULL)
        OR
        (PasswordSetupTokenHash IS NOT NULL AND PasswordSetupExpiresAt IS NOT NULL)
    )
);

CREATE TABLE dbo.BottomGrid (
    BottomGridID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BottomGrid PRIMARY KEY,
    Icon NVARCHAR(100) NULL,
    Title NVARCHAR(200) NULL,
    Description NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.Category (
    CategoryID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Category PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    CategoryStatus BIT NOT NULL
);

CREATE TABLE dbo.Contact (
    ContactID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Contact PRIMARY KEY,
    Name NVARCHAR(100) NULL,
    Email NVARCHAR(100) NULL,
    Subject NVARCHAR(200) NULL,
    Message NVARCHAR(MAX) NULL,
    SendDate DATETIME NULL CONSTRAINT DF_Contact_SendDate DEFAULT (GETDATE())
);

CREATE TABLE dbo.PopularLocation (
    PopularLocationID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PopularLocation PRIMARY KEY,
    CityName NVARCHAR(100) NULL,
    ImageUrl NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.Service (
    ServiceID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Service PRIMARY KEY,
    ServiceName NVARCHAR(100) NOT NULL,
    ServiceStatus BIT NOT NULL
);

CREATE TABLE dbo.Testimonial (
    TestimonialID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Testimonial PRIMARY KEY,
    NameSurname NVARCHAR(100) NOT NULL,
    Title NVARCHAR(100) NULL,
    Comment NVARCHAR(MAX) NULL,
    Status BIT NOT NULL
);

CREATE TABLE dbo.WhoWeAreDetail (
    WhoWeAreDetailID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_WhoWeAreDetail PRIMARY KEY,
    Title NVARCHAR(200) NULL,
    Subtitle NVARCHAR(200) NULL,
    Description1 NVARCHAR(MAX) NULL,
    Description2 NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.Product (
    ProductID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Product PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    City NVARCHAR(100) NULL,
    District NVARCHAR(100) NULL,
    CoverImage NVARCHAR(MAX) NULL,
    Description NVARCHAR(MAX) NULL,
    Address NVARCHAR(250) NULL,
    DealOfTheDay BIT NULL CONSTRAINT DF_Product_DealOfTheDay DEFAULT (0),
    CategoryID INT NULL,
    Type NVARCHAR(100) NULL,
    Location NVARCHAR(MAX) NULL,
    CreatedDate DATETIME NULL CONSTRAINT DF_Product_CreatedDate DEFAULT (GETDATE()),
    IsApproved BIT NULL CONSTRAINT DF_Product_IsApproved DEFAULT (1),
    AppUserId INT NULL,
    PortfolioNo NVARCHAR(20) NULL,
    InitialAgentId INT NULL,
    LastPublishedPrice DECIMAL(18,2) NULL,
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryID) REFERENCES dbo.Category(CategoryID),
    CONSTRAINT FK_Product_AppUser FOREIGN KEY (AppUserId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_Product_InitialAgent FOREIGN KEY (InitialAgentId) REFERENCES dbo.AppUser(UserId)
);

CREATE TABLE dbo.ProductDetails (
    ProductDetailID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductDetails PRIMARY KEY,
    ProductID INT NULL,
    RoomCount TINYINT NULL,
    BathCount TINYINT NULL,
    BedRoomCount TINYINT NULL,
    GarageSize NVARCHAR(50) NULL,
    BuiltYear INT NULL,
    VideoUrl NVARCHAR(MAX) NULL,
    ProductSize INT NULL,
    Heating NVARCHAR(100) NULL,
    Floor NVARCHAR(50) NULL,
    TotalFloors INT NULL,
    Balcony BIT NULL,
    Elevator BIT NULL,
    InSite BIT NULL,
    EligibleForCredit BIT NULL,
    DeedStatus NVARCHAR(100) NULL,
    StructureStatus NVARCHAR(50) NULL,
    LandArea INT NULL,
    Ada NVARCHAR(50) NULL,
    Parsel NVARCHAR(50) NULL,
    Emsal NVARCHAR(20) NULL,
    Gabari NVARCHAR(20) NULL,
    CommercialType NVARCHAR(100) NULL,
    StructureType NVARCHAR(100) NULL,
    MasterBathroom BIT NULL,
    DressingRoom BIT NULL,
    UnderfloorHeating BIT NULL,
    SmartHome BIT NULL,
    LivingRoomCount INT NULL,
    CONSTRAINT UQ_ProductDetails_ProductID UNIQUE (ProductID),
    CONSTRAINT FK_ProductDetails_Product FOREIGN KEY (ProductID) REFERENCES dbo.Product(ProductID)
);

CREATE TABLE dbo.ProductImage (
    ProductImageID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductImage PRIMARY KEY,
    ProductID INT NULL,
    ImageUrl NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.Favorites (
    FavoriteID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Favorites PRIMARY KEY,
    AppUserId INT NOT NULL,
    ProductId INT NOT NULL,
    CreatedAt DATETIME NULL CONSTRAINT DF_Favorites_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT UQ_Favorites_AppUser_Product UNIQUE (AppUserId, ProductId),
    CONSTRAINT FK_Favorites_AppUser FOREIGN KEY (AppUserId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_Favorites_Product FOREIGN KEY (ProductId) REFERENCES dbo.Product(ProductID)
);

CREATE TABLE dbo.ProductAssignmentHistory (
    ProductAssignmentHistoryId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductAssignmentHistory PRIMARY KEY,
    ProductId INT NOT NULL,
    FromAppUserId INT NULL,
    ToAppUserId INT NULL,
    ChangedByUserId INT NOT NULL,
    ChangedAt DATETIME2(0) NOT NULL CONSTRAINT DF_ProductAssignmentHistory_ChangedAt DEFAULT (SYSUTCDATETIME()),
    Reason NVARCHAR(500) NULL,
    ChangeType NVARCHAR(40) NOT NULL,
    BatchId UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT FK_ProductAssignmentHistory_Product FOREIGN KEY (ProductId)
        REFERENCES dbo.Product(ProductID) ON DELETE CASCADE,
    CONSTRAINT FK_ProductAssignmentHistory_FromUser FOREIGN KEY (FromAppUserId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_ProductAssignmentHistory_ToUser FOREIGN KEY (ToAppUserId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_ProductAssignmentHistory_ChangedBy FOREIGN KEY (ChangedByUserId) REFERENCES dbo.AppUser(UserId)
);

CREATE TABLE dbo.PropertyRequest (
    PropertyRequestId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PropertyRequest PRIMARY KEY,
    NameSurname NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(18,2) NULL,
    City NVARCHAR(50) NULL,
    District NVARCHAR(50) NULL,
    CategoryID INT NOT NULL,
    Status NVARCHAR(20) NULL CONSTRAINT DF_PropertyRequest_Status DEFAULT (N'Pending'),
    RequestDate DATETIME NULL CONSTRAINT DF_PropertyRequest_RequestDate DEFAULT (GETDATE()),
    AppUserId INT NULL,
    AssignedAgentId INT NULL,
    AssignedByUserId INT NULL,
    AssignedAt DATETIME2(0) NULL,
    ConvertedProductId INT NULL,
    LastStatusAt DATETIME2(0) NULL,
    SubmissionKey UNIQUEIDENTIFIER NULL,
    CONSTRAINT CK_PropertyRequest_SubmissionKey_NotEmpty
        CHECK (SubmissionKey IS NULL OR SubmissionKey <> '00000000-0000-0000-0000-000000000000'),
    CONSTRAINT FK_PropertyRequest_Category FOREIGN KEY (CategoryID) REFERENCES dbo.Category(CategoryID),
    CONSTRAINT FK_PropertyRequest_AppUser FOREIGN KEY (AppUserId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_PropertyRequest_AssignedAgent FOREIGN KEY (AssignedAgentId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_PropertyRequest_AssignedBy FOREIGN KEY (AssignedByUserId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_PropertyRequest_ConvertedProduct FOREIGN KEY (ConvertedProductId) REFERENCES dbo.Product(ProductID)
);

CREATE TABLE dbo.PropertyRequestStatusHistory (
    PropertyRequestStatusHistoryId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PropertyRequestStatusHistory PRIMARY KEY,
    PropertyRequestId INT NOT NULL,
    OldStatus NVARCHAR(40) NULL,
    NewStatus NVARCHAR(40) NOT NULL,
    ChangedByUserId INT NULL,
    ChangedAt DATETIME2(0) NOT NULL CONSTRAINT DF_PropertyRequestStatusHistory_ChangedAt DEFAULT (SYSUTCDATETIME()),
    InternalNote NVARCHAR(1000) NULL,
    CustomerMessage NVARCHAR(500) NULL,
    CONSTRAINT FK_PropertyRequestStatusHistory_Request FOREIGN KEY (PropertyRequestId)
        REFERENCES dbo.PropertyRequest(PropertyRequestId) ON DELETE CASCADE,
    CONSTRAINT FK_PropertyRequestStatusHistory_ChangedBy FOREIGN KEY (ChangedByUserId) REFERENCES dbo.AppUser(UserId)
);

CREATE TABLE dbo.UserStatusHistory (
    UserStatusHistoryId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserStatusHistory PRIMARY KEY,
    AppUserId INT NOT NULL,
    OldIsActive BIT NOT NULL,
    NewIsActive BIT NOT NULL,
    ChangedByUserId INT NOT NULL,
    ChangedAt DATETIME2(0) NOT NULL CONSTRAINT DF_UserStatusHistory_ChangedAt DEFAULT (SYSUTCDATETIME()),
    Reason NVARCHAR(500) NULL,
    BatchId UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT FK_UserStatusHistory_User FOREIGN KEY (AppUserId) REFERENCES dbo.AppUser(UserId),
    CONSTRAINT FK_UserStatusHistory_ChangedBy FOREIGN KEY (ChangedByUserId) REFERENCES dbo.AppUser(UserId)
);

CREATE TABLE dbo.Notification (
    NotificationId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notification PRIMARY KEY,
    RecipientUserId INT NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(1000) NOT NULL,
    EntityType NVARCHAR(50) NULL,
    EntityId INT NULL,
    ActionUrl NVARCHAR(500) NOT NULL,
    IsRead BIT NOT NULL CONSTRAINT DF_Notification_IsRead DEFAULT (0),
    ReadAt DATETIME2(0) NULL,
    CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Notification_CreatedAt DEFAULT (SYSUTCDATETIME()),
    DeduplicationKey NVARCHAR(150) NOT NULL,
    PayloadJson NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Notification_AppUser FOREIGN KEY (RecipientUserId)
        REFERENCES dbo.AppUser(UserId) ON DELETE CASCADE
);
GO

CREATE UNIQUE NONCLUSTERED INDEX UX_AppUser_Username
    ON dbo.AppUser(Username) WHERE IsActive = 1;
CREATE UNIQUE NONCLUSTERED INDEX UX_AppUser_Email
    ON dbo.AppUser(Email) WHERE IsActive = 1 AND Email IS NOT NULL;
CREATE UNIQUE NONCLUSTERED INDEX UX_AppUser_PasswordSetupTokenHash
    ON dbo.AppUser(PasswordSetupTokenHash) WHERE PasswordSetupTokenHash IS NOT NULL;

CREATE NONCLUSTERED INDEX IX_Favorites_AppUserId
    ON dbo.Favorites(AppUserId) INCLUDE (ProductId);
CREATE NONCLUSTERED INDEX IX_Favorites_ProductId
    ON dbo.Favorites(ProductId);

CREATE UNIQUE NONCLUSTERED INDEX UX_Notification_DeduplicationKey
    ON dbo.Notification(DeduplicationKey);
CREATE NONCLUSTERED INDEX IX_Notification_Recipient_IsRead_CreatedAt
    ON dbo.Notification(RecipientUserId, IsRead, CreatedAt DESC)
    INCLUDE (Title, Message, ActionUrl, Type, EntityType, EntityId, ReadAt);
CREATE NONCLUSTERED INDEX IX_Notification_ReadRetention
    ON dbo.Notification(CreatedAt, ReadAt)
    WHERE IsRead = 1;
CREATE NONCLUSTERED INDEX IX_Notification_UnreadRetention
    ON dbo.Notification(CreatedAt)
    WHERE IsRead = 0;

CREATE NONCLUSTERED INDEX IX_Product_CategoryID ON dbo.Product(CategoryID);
CREATE NONCLUSTERED INDEX IX_Product_AppUserId ON dbo.Product(AppUserId);
CREATE NONCLUSTERED INDEX IX_Product_IsApproved_City
    ON dbo.Product(IsApproved, City) INCLUDE (Title, Price, District, CoverImage);
CREATE NONCLUSTERED INDEX IX_Product_Type ON dbo.Product(Type);
CREATE NONCLUSTERED INDEX IX_Product_DealOfTheDay
    ON dbo.Product(DealOfTheDay) WHERE DealOfTheDay = 1;
CREATE NONCLUSTERED INDEX IX_Product_InitialAgentId ON dbo.Product(InitialAgentId);

CREATE NONCLUSTERED INDEX IX_ProductAssignmentHistory_ProductId
    ON dbo.ProductAssignmentHistory(ProductId, ChangedAt DESC);
CREATE NONCLUSTERED INDEX IX_ProductAssignmentHistory_BatchId
    ON dbo.ProductAssignmentHistory(BatchId);

CREATE NONCLUSTERED INDEX IX_ProductImage_ProductID ON dbo.ProductImage(ProductID);

CREATE NONCLUSTERED INDEX IX_PropertyRequest_AppUserId ON dbo.PropertyRequest(AppUserId);
CREATE NONCLUSTERED INDEX IX_PropertyRequest_Status ON dbo.PropertyRequest(Status);
CREATE NONCLUSTERED INDEX IX_PropertyRequest_AssignedAgentId
    ON dbo.PropertyRequest(AssignedAgentId, Status);
CREATE UNIQUE NONCLUSTERED INDEX UX_PropertyRequest_ConvertedProductId
    ON dbo.PropertyRequest(ConvertedProductId) WHERE ConvertedProductId IS NOT NULL;
CREATE UNIQUE NONCLUSTERED INDEX UX_PropertyRequest_SubmissionKey
    ON dbo.PropertyRequest(SubmissionKey) WHERE SubmissionKey IS NOT NULL;
CREATE NONCLUSTERED INDEX IX_PropertyRequest_DuplicateGuard
    ON dbo.PropertyRequest(AppUserId, RequestDate)
    INCLUDE (Status, CategoryID, Title, City, District, Price);

CREATE NONCLUSTERED INDEX IX_PropertyRequestStatusHistory_Request
    ON dbo.PropertyRequestStatusHistory(PropertyRequestId, ChangedAt);

CREATE NONCLUSTERED INDEX IX_UserStatusHistory_AppUserId
    ON dbo.UserStatusHistory(AppUserId, ChangedAt DESC);
GO

PRINT '000_baseline_schema.sql tamamlandi.';
GO

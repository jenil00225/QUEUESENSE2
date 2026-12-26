-- ============================================================================
-- QueueSense Database Migration 001: Security, Foreign Keys, Audit & Reset
-- Idempotent upgrade script for App_Data\QueueSense.mdf
-- ============================================================================

-- 1. Admins Table (eliminates hardcoded credentials in login.aspx.cs)
IF OBJECT_ID('dbo.Admins', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Admins (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL CONSTRAINT UQ_Admins_Email UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Admins_IsActive DEFAULT (1),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Admins_CreatedAt DEFAULT (GETDATE())
    );
END;

-- 2. AuditLogs Table
IF OBJECT_ID('dbo.AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ActorRole VARCHAR(30) NOT NULL,
        ActorEmail NVARCHAR(150) NOT NULL,
        Action NVARCHAR(100) NOT NULL,
        TargetEntity NVARCHAR(100) NULL,
        TargetId NVARCHAR(100) NULL,
        Details NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_AuditLogs_CreatedAt DEFAULT (GETDATE())
    );
END;

-- 3. PasswordResetTokens Table
IF OBJECT_ID('dbo.PasswordResetTokens', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetTokens (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        AccountRole VARCHAR(20) NOT NULL,
        AccountId INT NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        TokenHash VARCHAR(128) NOT NULL,
        ExpiresAt DATETIME NOT NULL,
        IsUsed BIT NOT NULL CONSTRAINT DF_PasswordResetTokens_IsUsed DEFAULT (0),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_PasswordResetTokens_CreatedAt DEFAULT (GETUTCDATE()),
        RequestIp VARCHAR(64) NULL
    );
    CREATE INDEX IX_PasswordResetTokens_Hash ON dbo.PasswordResetTokens(TokenHash);
    CREATE INDEX IX_PasswordResetTokens_Email_Created ON dbo.PasswordResetTokens(Email, CreatedAt);
END;

-- 4. Register Table Upgrades (IsActive, IsDemo)
IF COL_LENGTH('dbo.Register', 'IsActive') IS NULL
    ALTER TABLE dbo.Register ADD IsActive BIT NOT NULL CONSTRAINT DF_Register_IsActive DEFAULT (1);
IF COL_LENGTH('dbo.Register', 'IsDemo') IS NULL
    ALTER TABLE dbo.Register ADD IsDemo BIT NOT NULL CONSTRAINT DF_Register_IsDemo DEFAULT (0);
IF COL_LENGTH('dbo.Register', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Register ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Register_CreatedAt DEFAULT (GETDATE());
GO

-- 5. Business Table Upgrades (UNIQUE Email, QueuePaused, CatId FK)
IF COL_LENGTH('dbo.Business', 'QueuePaused') IS NULL
    ALTER TABLE dbo.Business ADD QueuePaused BIT NOT NULL CONSTRAINT DF_Business_QueuePaused DEFAULT (0);
IF COL_LENGTH('dbo.Business', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Business ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Business_CreatedAt DEFAULT (GETDATE());
GO

-- Backfill Business.CatId from Category before adding FK
UPDATE b
SET b.CatId = c.Id
FROM dbo.Business b
INNER JOIN dbo.Category c
    ON LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))
WHERE b.CatId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Category c2 WHERE c2.Id = b.CatId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Business_Email' AND object_id = OBJECT_ID('dbo.Business'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UQ_Business_Email ON dbo.Business(Email) WHERE Email IS NOT NULL;
END;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Business_Category')
    ALTER TABLE dbo.Business WITH NOCHECK ADD CONSTRAINT FK_Business_Category FOREIGN KEY (CatId) REFERENCES dbo.Category(Id);
GO

-- 6. Counter Table Upgrades (BusinessId FK, CategoryId FK, CategoryName, DurationMinutes, IsActive)
IF COL_LENGTH('dbo.Counter', 'BusinessId') IS NULL
    ALTER TABLE dbo.Counter ADD BusinessId INT NULL;
IF COL_LENGTH('dbo.Counter', 'CategoryId') IS NULL
    ALTER TABLE dbo.Counter ADD CategoryId INT NULL;
IF COL_LENGTH('dbo.Counter', 'CategoryName') IS NULL
    ALTER TABLE dbo.Counter ADD CategoryName NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Counter', 'DurationMinutes') IS NULL
    ALTER TABLE dbo.Counter ADD DurationMinutes INT NOT NULL CONSTRAINT DF_Counter_Duration DEFAULT (15);
IF COL_LENGTH('dbo.Counter', 'IsActive') IS NULL
    ALTER TABLE dbo.Counter ADD IsActive BIT NOT NULL CONSTRAINT DF_Counter_IsActive DEFAULT (1);
GO

UPDATE cnt
SET cnt.BusinessId = b.Id,
    cnt.CategoryId = ISNULL(cnt.CategoryId, b.CatId),
    cnt.CategoryName = ISNULL(cnt.CategoryName, b.Category)
FROM dbo.Counter cnt
INNER JOIN dbo.Business b
    ON LTRIM(RTRIM(LOWER(cnt.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName)))
WHERE cnt.BusinessId IS NULL;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Counter_Business')
    ALTER TABLE dbo.Counter WITH NOCHECK ADD CONSTRAINT FK_Counter_Business FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Counter_Category')
    ALTER TABLE dbo.Counter WITH NOCHECK ADD CONSTRAINT FK_Counter_Category FOREIGN KEY (CategoryId) REFERENCES dbo.Category(Id);
GO

-- 7. Queue Table Upgrades (BusinessId FK, UserId FK, QueueType, Timestamps)
IF COL_LENGTH('dbo.Queue', 'BusinessId') IS NULL
    ALTER TABLE dbo.Queue ADD BusinessId INT NULL;
IF COL_LENGTH('dbo.Queue', 'UserId') IS NULL
    ALTER TABLE dbo.Queue ADD UserId INT NULL;
IF COL_LENGTH('dbo.Queue', 'QueueType') IS NULL
    ALTER TABLE dbo.Queue ADD QueueType VARCHAR(20) NOT NULL CONSTRAINT DF_Queue_Type DEFAULT ('Online');
IF COL_LENGTH('dbo.Queue', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Queue ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Queue_CreatedAt DEFAULT (GETDATE());
IF COL_LENGTH('dbo.Queue', 'ServingStartedAt') IS NULL
    ALTER TABLE dbo.Queue ADD ServingStartedAt DATETIME NULL;
IF COL_LENGTH('dbo.Queue', 'CompletedAt') IS NULL
    ALTER TABLE dbo.Queue ADD CompletedAt DATETIME NULL;
GO

UPDATE q
SET q.BusinessId = b.Id
FROM dbo.Queue q
INNER JOIN dbo.Business b
    ON LTRIM(RTRIM(LOWER(q.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName)))
WHERE q.BusinessId IS NULL;

UPDATE q
SET q.UserId = r.Id
FROM dbo.Queue q
INNER JOIN dbo.Register r
    ON LTRIM(RTRIM(LOWER(q.CustomerName))) = LTRIM(RTRIM(LOWER(r.Name)))
WHERE q.UserId IS NULL;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Queue_Business')
    ALTER TABLE dbo.Queue WITH NOCHECK ADD CONSTRAINT FK_Queue_Business FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Queue_Register')
    ALTER TABLE dbo.Queue WITH NOCHECK ADD CONSTRAINT FK_Queue_Register FOREIGN KEY (UserId) REFERENCES dbo.Register(Id);
GO

-- 8. Crowd, Review, Complaint, Favorites Foreign Keys & Constraints
IF COL_LENGTH('dbo.Crowd', 'BusinessId') IS NULL
    ALTER TABLE dbo.Crowd ADD BusinessId INT NULL;
GO
UPDATE cr
SET cr.BusinessId = b.Id
FROM dbo.Crowd cr
INNER JOIN dbo.Business b
    ON LTRIM(RTRIM(LOWER(cr.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName)))
WHERE cr.BusinessId IS NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Crowd_Business')
    ALTER TABLE dbo.Crowd WITH NOCHECK ADD CONSTRAINT FK_Crowd_Business FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id);
GO

IF COL_LENGTH('dbo.Review', 'BusinessId') IS NULL
    ALTER TABLE dbo.Review ADD BusinessId INT NULL;
IF COL_LENGTH('dbo.Review', 'UserId') IS NULL
    ALTER TABLE dbo.Review ADD UserId INT NULL;
GO
UPDATE rv
SET rv.BusinessId = b.Id
FROM dbo.Review rv
INNER JOIN dbo.Business b
    ON LTRIM(RTRIM(LOWER(rv.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName)))
WHERE rv.BusinessId IS NULL;
UPDATE rv
SET rv.UserId = r.Id
FROM dbo.Review rv
INNER JOIN dbo.Register r
    ON LTRIM(RTRIM(LOWER(rv.UserName))) = LTRIM(RTRIM(LOWER(r.Name)))
WHERE rv.UserId IS NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Review_Business')
    ALTER TABLE dbo.Review WITH NOCHECK ADD CONSTRAINT FK_Review_Business FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Review_Register')
    ALTER TABLE dbo.Review WITH NOCHECK ADD CONSTRAINT FK_Review_Register FOREIGN KEY (UserId) REFERENCES dbo.Register(Id);
GO

IF COL_LENGTH('dbo.Complaint', 'BusinessId') IS NULL
    ALTER TABLE dbo.Complaint ADD BusinessId INT NULL;
IF COL_LENGTH('dbo.Complaint', 'UserId') IS NULL
    ALTER TABLE dbo.Complaint ADD UserId INT NULL;
GO
UPDATE cmp
SET cmp.BusinessId = b.Id
FROM dbo.Complaint cmp
INNER JOIN dbo.Business b
    ON LTRIM(RTRIM(LOWER(cmp.Venue))) = LTRIM(RTRIM(LOWER(b.BusinessName)))
WHERE cmp.BusinessId IS NULL;
UPDATE cmp
SET cmp.UserId = r.Id
FROM dbo.Complaint cmp
INNER JOIN dbo.Register r
    ON LTRIM(RTRIM(LOWER(cmp.Complainant))) = LTRIM(RTRIM(LOWER(r.Name)))
WHERE cmp.UserId IS NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Complaint_Business')
    ALTER TABLE dbo.Complaint WITH NOCHECK ADD CONSTRAINT FK_Complaint_Business FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Complaint_Register')
    ALTER TABLE dbo.Complaint WITH NOCHECK ADD CONSTRAINT FK_Complaint_Register FOREIGN KEY (UserId) REFERENCES dbo.Register(Id);
GO

IF COL_LENGTH('dbo.Favorites', 'UserId') IS NULL
    ALTER TABLE dbo.Favorites ADD UserId INT NULL;
GO
UPDATE f
SET f.UserId = r.Id
FROM dbo.Favorites f
INNER JOIN dbo.Register r
    ON LTRIM(RTRIM(LOWER(f.UserEmail))) = LTRIM(RTRIM(LOWER(r.Email)))
WHERE f.UserId IS NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Favorites_Business')
    ALTER TABLE dbo.Favorites WITH NOCHECK ADD CONSTRAINT FK_Favorites_Business FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Favorites_Register')
    ALTER TABLE dbo.Favorites WITH NOCHECK ADD CONSTRAINT FK_Favorites_Register FOREIGN KEY (UserId) REFERENCES dbo.Register(Id);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Favorites_Email_Biz' AND object_id = OBJECT_ID('dbo.Favorites'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_Favorites_Email_Biz ON dbo.Favorites(UserEmail, BusinessId);
GO

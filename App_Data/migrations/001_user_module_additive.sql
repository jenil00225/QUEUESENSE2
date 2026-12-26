-- ============================================================================
-- QueueSense Additive & Backward-Compatible Migration
-- File: App_Data/migrations/001_user_module_additive.sql
-- Scope: User / Customer module, Auth, Forgot/Reset Password, Demo Isolation,
--        Online/Walk-In Queue Support, Queue Pause/Resume, Email Logging
--
-- IMPORTANT:
--   1. Take a verified backup of App_Data/QueueSense.mdf and QueueSense_log.ldf
--      BEFORE running this script.
--   2. This script is IDEMPOTENT and runs safely as a single batch (SSMS, VS,
--      sqlcmd, or ADO.NET SqlCommand.ExecuteNonQuery).
--   3. It does NOT drop or rename any existing columns or delete any records.
--   4. Coordinate with Admin and Business teammates before replacing the MDF
--      file tracked in Git.
--   5. Never hardcode Admin passwords in SQL; set QUEUESENSE_ADMIN_INIT_PASSWORD
--      and run the app/setup helper to seed AdminAccounts with PBKDF2 hash.
-- ============================================================================

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- ----------------------------------------------------------------------------
-- 1. Register table: additive status, demo isolation, and audit columns
-- ----------------------------------------------------------------------------
IF COL_LENGTH('dbo.Register', 'AccountStatus') IS NULL
    ALTER TABLE dbo.Register ADD AccountStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Register_AccountStatus DEFAULT ('Active');

IF COL_LENGTH('dbo.Register', 'IsDemo') IS NULL
    ALTER TABLE dbo.Register ADD IsDemo BIT NOT NULL CONSTRAINT DF_Register_IsDemo DEFAULT (0);

IF COL_LENGTH('dbo.Register', 'ExternalSource') IS NULL
    ALTER TABLE dbo.Register ADD ExternalSource NVARCHAR(50) NULL;

IF COL_LENGTH('dbo.Register', 'ExternalId') IS NULL
    ALTER TABLE dbo.Register ADD ExternalId NVARCHAR(50) NULL;

IF COL_LENGTH('dbo.Register', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Register ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Register_CreatedAt DEFAULT (GETDATE());

IF COL_LENGTH('dbo.Register', 'UpdatedAt') IS NULL
    ALTER TABLE dbo.Register ADD UpdatedAt DATETIME NULL;

-- Backfill existing DummyJSON accounts (e.g. commit aaea0b9 seeded 20 @x.dummyjson.com rows)
EXEC sp_executesql N'
UPDATE dbo.Register
SET IsDemo = 1,
    ExternalSource = ISNULL(ExternalSource, ''DummyJSON''),
    UpdatedAt = ISNULL(UpdatedAt, GETDATE())
WHERE LOWER(Email) LIKE ''%@x.dummyjson.com''
   OR LOWER(Email) LIKE ''%@dummyjson.com'';';

-- ----------------------------------------------------------------------------
-- 2. Business table: widen Password for PBKDF2 hashes + queue pause/resume
-- ----------------------------------------------------------------------------
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Business'
      AND COLUMN_NAME = 'Password' AND CHARACTER_MAXIMUM_LENGTH < 255 AND CHARACTER_MAXIMUM_LENGTH > 0
)
    ALTER TABLE dbo.Business ALTER COLUMN Password NVARCHAR(255) NULL;

IF COL_LENGTH('dbo.Business', 'IsQueuePaused') IS NULL
    ALTER TABLE dbo.Business ADD IsQueuePaused BIT NOT NULL CONSTRAINT DF_Business_IsQueuePaused DEFAULT (0);

IF COL_LENGTH('dbo.Business', 'QueuePausedReason') IS NULL
    ALTER TABLE dbo.Business ADD QueuePausedReason NVARCHAR(250) NULL;

IF COL_LENGTH('dbo.Business', 'QueuePausedAt') IS NULL
    ALTER TABLE dbo.Business ADD QueuePausedAt DATETIME NULL;

IF COL_LENGTH('dbo.Business', 'QueueUpdatedAt') IS NULL
    ALTER TABLE dbo.Business ADD QueueUpdatedAt DATETIME NULL;

-- ----------------------------------------------------------------------------
-- 3. Queue table: additive linkage, walk-in, cancel/complete, demo isolation
-- ----------------------------------------------------------------------------
IF COL_LENGTH('dbo.Queue', 'UserId') IS NULL
    ALTER TABLE dbo.Queue ADD UserId INT NULL;

IF COL_LENGTH('dbo.Queue', 'UserEmail') IS NULL
    ALTER TABLE dbo.Queue ADD UserEmail NVARCHAR(150) NULL;

IF COL_LENGTH('dbo.Queue', 'BusinessId') IS NULL
    ALTER TABLE dbo.Queue ADD BusinessId INT NULL;

IF COL_LENGTH('dbo.Queue', 'TokenSource') IS NULL
    ALTER TABLE dbo.Queue ADD TokenSource NVARCHAR(20) NOT NULL CONSTRAINT DF_Queue_TokenSource DEFAULT ('Online');

IF COL_LENGTH('dbo.Queue', 'IsDemo') IS NULL
    ALTER TABLE dbo.Queue ADD IsDemo BIT NOT NULL CONSTRAINT DF_Queue_IsDemo DEFAULT (0);

IF COL_LENGTH('dbo.Queue', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Queue ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Queue_CreatedAt DEFAULT (GETDATE());

IF COL_LENGTH('dbo.Queue', 'CompletedAt') IS NULL
    ALTER TABLE dbo.Queue ADD CompletedAt DATETIME NULL;

IF COL_LENGTH('dbo.Queue', 'CancelledAt') IS NULL
    ALTER TABLE dbo.Queue ADD CancelledAt DATETIME NULL;

IF COL_LENGTH('dbo.Queue', 'CancelReason') IS NULL
    ALTER TABLE dbo.Queue ADD CancelReason NVARCHAR(250) NULL;

IF COL_LENGTH('dbo.Queue', 'CreatedByRole') IS NULL
    ALTER TABLE dbo.Queue ADD CreatedByRole NVARCHAR(20) NOT NULL CONSTRAINT DF_Queue_CreatedByRole DEFAULT ('user');

IF COL_LENGTH('dbo.Queue', 'LastNotifiedPosition') IS NULL
    ALTER TABLE dbo.Queue ADD LastNotifiedPosition INT NULL;

EXEC sp_executesql N'
UPDATE q
SET q.BusinessId = b.Id
FROM dbo.Queue q
INNER JOIN dbo.Business b
    ON LTRIM(RTRIM(LOWER(q.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName)))
WHERE q.BusinessId IS NULL;

;WITH UniqueNames AS (
    SELECT LTRIM(RTRIM(LOWER(Name))) AS NormName, MIN(Id) AS RegId
    FROM dbo.Register
    GROUP BY LTRIM(RTRIM(LOWER(Name)))
    HAVING COUNT(*) = 1
)
UPDATE q
SET q.UserId = r.Id,
    q.UserEmail = r.Email,
    q.IsDemo = r.IsDemo
FROM dbo.Queue q
INNER JOIN UniqueNames u
    ON LTRIM(RTRIM(LOWER(q.CustomerName))) = u.NormName
INNER JOIN dbo.Register r ON r.Id = u.RegId
WHERE q.UserId IS NULL;';

-- ----------------------------------------------------------------------------
-- 4. Notifications, Review, Complaint: additive UserId / UserEmail linkage
-- ----------------------------------------------------------------------------
IF COL_LENGTH('dbo.Notifications', 'UserEmail') IS NULL
    ALTER TABLE dbo.Notifications ADD UserEmail NVARCHAR(150) NULL;

EXEC sp_executesql N'
UPDATE n
SET n.UserEmail = r.Email
FROM dbo.Notifications n
INNER JOIN dbo.Register r
    ON LTRIM(RTRIM(LOWER(n.Recipient))) = LTRIM(RTRIM(LOWER(r.Email)))
WHERE LOWER(n.Role) = ''user'' AND n.UserEmail IS NULL;

;WITH UniqueNotifNames AS (
    SELECT LTRIM(RTRIM(LOWER(Name))) AS NormName, MIN(Id) AS RegId
    FROM dbo.Register
    GROUP BY LTRIM(RTRIM(LOWER(Name)))
    HAVING COUNT(*) = 1
)
UPDATE n
SET n.UserEmail = r.Email
FROM dbo.Notifications n
INNER JOIN UniqueNotifNames u
    ON LTRIM(RTRIM(LOWER(n.Recipient))) = u.NormName
INNER JOIN dbo.Register r ON r.Id = u.RegId
WHERE LOWER(n.Role) = ''user'' AND n.UserEmail IS NULL;';

IF COL_LENGTH('dbo.Review', 'UserId') IS NULL
    ALTER TABLE dbo.Review ADD UserId INT NULL;

IF COL_LENGTH('dbo.Review', 'UserEmail') IS NULL
    ALTER TABLE dbo.Review ADD UserEmail NVARCHAR(150) NULL;

IF COL_LENGTH('dbo.Review', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Review ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Review_CreatedAt DEFAULT (GETDATE());

IF COL_LENGTH('dbo.Complaint', 'UserId') IS NULL
    ALTER TABLE dbo.Complaint ADD UserId INT NULL;

IF COL_LENGTH('dbo.Complaint', 'UserEmail') IS NULL
    ALTER TABLE dbo.Complaint ADD UserEmail NVARCHAR(150) NULL;

IF COL_LENGTH('dbo.Complaint', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Complaint ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Complaint_CreatedAt DEFAULT (GETDATE());

EXEC sp_executesql N'
;WITH UniqueNamesRev AS (
    SELECT LTRIM(RTRIM(LOWER(Name))) AS NormName, MIN(Id) AS RegId
    FROM dbo.Register
    GROUP BY LTRIM(RTRIM(LOWER(Name)))
    HAVING COUNT(*) = 1
)
UPDATE rv
SET rv.UserId = r.Id, rv.UserEmail = r.Email
FROM dbo.Review rv
INNER JOIN UniqueNamesRev u ON LTRIM(RTRIM(LOWER(rv.UserName))) = u.NormName
INNER JOIN dbo.Register r ON r.Id = u.RegId
WHERE rv.UserId IS NULL;

;WITH UniqueNamesCmp AS (
    SELECT LTRIM(RTRIM(LOWER(Name))) AS NormName, MIN(Id) AS RegId
    FROM dbo.Register
    GROUP BY LTRIM(RTRIM(LOWER(Name)))
    HAVING COUNT(*) = 1
)
UPDATE cm
SET cm.UserId = r.Id, cm.UserEmail = r.Email
FROM dbo.Complaint cm
INNER JOIN UniqueNamesCmp u ON LTRIM(RTRIM(LOWER(cm.Complainant))) = u.NormName
INNER JOIN dbo.Register r ON r.Id = u.RegId
WHERE cm.UserId IS NULL;';

-- ----------------------------------------------------------------------------
-- 5. New Tables
-- ----------------------------------------------------------------------------
IF OBJECT_ID('dbo.AdminAccounts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AdminAccounts (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL CONSTRAINT UQ_AdminAccounts_Email UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        AccountStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_AdminAccounts_Status DEFAULT ('Active'),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_AdminAccounts_CreatedAt DEFAULT (GETDATE()),
        UpdatedAt DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.PasswordResetTokens', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetTokens (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        AccountRole VARCHAR(20) NOT NULL,
        AccountId INT NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        TokenHash NVARCHAR(128) NOT NULL CONSTRAINT UQ_PasswordResetTokens_Hash UNIQUE,
        ExpiresAt DATETIME NOT NULL,
        UsedAt DATETIME NULL,
        RequestedIp NVARCHAR(64) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_PasswordResetTokens_CreatedAt DEFAULT (GETDATE())
    );
    CREATE INDEX IX_PasswordResetTokens_Email ON dbo.PasswordResetTokens(Email, CreatedAt);
END;

IF OBJECT_ID('dbo.PasswordResetAttempts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetAttempts (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Email NVARCHAR(150) NOT NULL,
        RequestedIp NVARCHAR(64) NULL,
        AttemptedAt DATETIME NOT NULL CONSTRAINT DF_PasswordResetAttempts_At DEFAULT (GETDATE())
    );
    CREATE INDEX IX_PasswordResetAttempts_Lookup ON dbo.PasswordResetAttempts(Email, RequestedIp, AttemptedAt);
END;

IF OBJECT_ID('dbo.QueueTokenSequence', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.QueueTokenSequence (
        BusinessId INT NOT NULL,
        QueueDate DATE NOT NULL,
        LastNumber INT NOT NULL,
        CONSTRAINT PK_QueueTokenSequence PRIMARY KEY (BusinessId, QueueDate),
        CONSTRAINT FK_QueueTokenSequence_Business FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id)
    );
END;

IF OBJECT_ID('dbo.EmailLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmailLogs (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RecipientEmail NVARCHAR(150) NOT NULL,
        Subject NVARCHAR(200) NOT NULL,
        EventType VARCHAR(50) NOT NULL,
        Status VARCHAR(30) NOT NULL,
        ErrorMessage NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_EmailLogs_CreatedAt DEFAULT (GETDATE())
    );
    CREATE INDEX IX_EmailLogs_CreatedAt ON dbo.EmailLogs(CreatedAt);
END;

-- ----------------------------------------------------------------------------
-- 6. Safe Foreign Keys (only added after verifying zero orphan references)
--    NOTE: Counter and Crowd contain legacy orphan BusinessName rows, so no
--    strict FK is added on Counter.BusinessName or Crowd.BusinessName.
-- ----------------------------------------------------------------------------
EXEC sp_executesql N'
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = ''FK_Queue_Register_UserId'')
   AND NOT EXISTS (SELECT 1 FROM dbo.Queue q WHERE q.UserId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Register r WHERE r.Id = q.UserId))
    ALTER TABLE dbo.Queue ADD CONSTRAINT FK_Queue_Register_UserId FOREIGN KEY (UserId) REFERENCES dbo.Register(Id);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = ''FK_Queue_Business_BusinessId'')
   AND NOT EXISTS (SELECT 1 FROM dbo.Queue q WHERE q.BusinessId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Business b WHERE b.Id = q.BusinessId))
    ALTER TABLE dbo.Queue ADD CONSTRAINT FK_Queue_Business_BusinessId FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = ''FK_Favorites_Business_BusinessId'')
   AND NOT EXISTS (SELECT 1 FROM dbo.Favorites f WHERE NOT EXISTS (SELECT 1 FROM dbo.Business b WHERE b.Id = f.BusinessId))
    ALTER TABLE dbo.Favorites ADD CONSTRAINT FK_Favorites_Business_BusinessId FOREIGN KEY (BusinessId) REFERENCES dbo.Business(Id);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = ''FK_Review_Register_UserId'')
   AND NOT EXISTS (SELECT 1 FROM dbo.Review rv WHERE rv.UserId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Register r WHERE r.Id = rv.UserId))
    ALTER TABLE dbo.Review ADD CONSTRAINT FK_Review_Register_UserId FOREIGN KEY (UserId) REFERENCES dbo.Register(Id);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = ''FK_Complaint_Register_UserId'')
   AND NOT EXISTS (SELECT 1 FROM dbo.Complaint cm WHERE cm.UserId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Register r WHERE r.Id = cm.UserId))
    ALTER TABLE dbo.Complaint ADD CONSTRAINT FK_Complaint_Register_UserId FOREIGN KEY (UserId) REFERENCES dbo.Register(Id);';

-- ----------------------------------------------------------------------------
-- 7. Helpful Lookup Indexes
-- ----------------------------------------------------------------------------
EXEC sp_executesql N'
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Queue_Biz_Status'' AND object_id = OBJECT_ID(''dbo.Queue''))
    CREATE INDEX IX_Queue_Biz_Status ON dbo.Queue(BusinessId, Status, IsDemo, Id);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Queue_UserId'' AND object_id = OBJECT_ID(''dbo.Queue''))
    CREATE INDEX IX_Queue_UserId ON dbo.Queue(UserId, Status, Id);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Favorites_UserBiz'' AND object_id = OBJECT_ID(''dbo.Favorites''))
    CREATE INDEX IX_Favorites_UserBiz ON dbo.Favorites(UserEmail, BusinessId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Notifications_UserEmail'' AND object_id = OBJECT_ID(''dbo.Notifications''))
    CREATE INDEX IX_Notifications_UserEmail ON dbo.Notifications(Role, UserEmail, IsRead, Id);';

COMMIT TRANSACTION;

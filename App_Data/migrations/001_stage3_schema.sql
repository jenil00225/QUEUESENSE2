-- QueueSense Stage 3 Idempotent Schema Migration

IF COL_LENGTH('dbo.Business', 'Description') IS NULL
    ALTER TABLE dbo.Business ADD Description NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.Business', 'IsQueuePaused') IS NULL
    ALTER TABLE dbo.Business ADD IsQueuePaused BIT NOT NULL CONSTRAINT DF_Business_IsQueuePaused DEFAULT(0);

IF COL_LENGTH('dbo.Business', 'PasswordHash') IS NULL
    ALTER TABLE dbo.Business ADD PasswordHash NVARCHAR(255) NULL;

IF COL_LENGTH('dbo.Counter', 'CategoryId') IS NULL
    ALTER TABLE dbo.Counter ADD CategoryId INT NULL;

IF COL_LENGTH('dbo.Counter', 'IsAvailable') IS NULL
    ALTER TABLE dbo.Counter ADD IsAvailable BIT NOT NULL CONSTRAINT DF_Counter_IsAvailable DEFAULT(1);

IF COL_LENGTH('dbo.Counter', 'Description') IS NULL
    ALTER TABLE dbo.Counter ADD Description NVARCHAR(300) NULL;

IF COL_LENGTH('dbo.Queue', 'BusinessId') IS NULL
    ALTER TABLE dbo.Queue ADD BusinessId INT NULL;

IF COL_LENGTH('dbo.Queue', 'UserId') IS NULL
    ALTER TABLE dbo.Queue ADD UserId INT NULL;

IF COL_LENGTH('dbo.Queue', 'TokenSource') IS NULL
    ALTER TABLE dbo.Queue ADD TokenSource VARCHAR(20) NOT NULL CONSTRAINT DF_Queue_TokenSource DEFAULT('Online');

IF COL_LENGTH('dbo.Queue', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Queue ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Queue_CreatedAt DEFAULT(GETDATE());

IF COL_LENGTH('dbo.Queue', 'CalledAt') IS NULL
    ALTER TABLE dbo.Queue ADD CalledAt DATETIME NULL;

IF COL_LENGTH('dbo.Queue', 'CompletedAt') IS NULL
    ALTER TABLE dbo.Queue ADD CompletedAt DATETIME NULL;

IF COL_LENGTH('dbo.Queue', 'WaitMinutes') IS NULL
    ALTER TABLE dbo.Queue ADD WaitMinutes INT NULL;

IF COL_LENGTH('dbo.Queue', 'ServiceMinutes') IS NULL
    ALTER TABLE dbo.Queue ADD ServiceMinutes INT NULL;

IF COL_LENGTH('dbo.Register', 'IsDemoUser') IS NULL
    ALTER TABLE dbo.Register ADD IsDemoUser BIT NOT NULL CONSTRAINT DF_Register_IsDemoUser DEFAULT(0);

IF COL_LENGTH('dbo.Register', 'PasswordHash') IS NULL
    ALTER TABLE dbo.Register ADD PasswordHash NVARCHAR(255) NULL;

IF OBJECT_ID('dbo.PasswordResetTokens', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetTokens (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Role VARCHAR(20) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        TokenHash NVARCHAR(128) NOT NULL,
        ExpiresAt DATETIME NOT NULL,
        IsUsed BIT NOT NULL CONSTRAINT DF_PasswordResetTokens_IsUsed DEFAULT(0),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_PasswordResetTokens_CreatedAt DEFAULT(GETDATE()),
        RequestIp VARCHAR(50) NULL
    );
END

IF OBJECT_ID('dbo.QueueAuditLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.QueueAuditLog (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        BusinessId INT NULL,
        TokenId INT NULL,
        Action VARCHAR(50) NOT NULL,
        ActorEmail NVARCHAR(150) NULL,
        Details NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_QueueAuditLog_CreatedAt DEFAULT(GETDATE())
    );
END

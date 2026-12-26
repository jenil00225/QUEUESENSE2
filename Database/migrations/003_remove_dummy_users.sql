-- ============================================================================
-- QueueSense Database Migration 003: Remove Dummy Users & IsDemo Artifacts
-- ============================================================================

-- 1. Remove any DummyJSON sample accounts (and any orphan password reset tokens / audit logs)
DELETE FROM dbo.PasswordResetTokens
WHERE AccountRole = 'user'
  AND AccountId IN (
      SELECT Id FROM dbo.Register
      WHERE ISNULL(IsDemo, 0) = 1 OR LOWER(Email) LIKE '%dummyjson.com'
  );

DELETE FROM dbo.Register
WHERE ISNULL(IsDemo, 0) = 1 OR LOWER(Email) LIKE '%dummyjson.com';

DELETE FROM dbo.AuditLogs
WHERE Action = 'ImportDummyJsonUsers';
GO

-- 2. Drop DF_Register_IsDemo default constraint and IsDemo column cleanly if present
DECLARE @dfName NVARCHAR(200);
SELECT @dfName = dc.name
FROM sys.default_constraints dc
INNER JOIN sys.columns col
    ON dc.parent_object_id = col.object_id AND dc.parent_column_id = col.column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.Register')
  AND col.name = 'IsDemo';

IF @dfName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE dbo.Register DROP CONSTRAINT [' + @dfName + ']');
END;

IF COL_LENGTH('dbo.Register', 'IsDemo') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Register DROP COLUMN IsDemo;
END;
GO

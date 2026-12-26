-- ============================================================================
-- QueueSense Database Migration 002: Seed Additional Active Categories
-- Idempotent seed script for App_Data\QueueSense.mdf
-- ============================================================================

INSERT INTO dbo.Category (CategoryName, Icon, Capacity, Image, Status)
SELECT v.CategoryName, '', v.Capacity, '', 'Active'
FROM (VALUES
    (N'Diagnostic & Pathology Labs', '35'),
    (N'Passport & Visa Centers', '60'),
    (N'University & Admissions', '50'),
    (N'Telecom & Utility Support', '30'),
    (N'Restaurants & Cafes', '45'),
    (N'Pharmacy & Dispensary', '20'),
    (N'Legal & Notary Services', '15')
) AS v(CategoryName, Capacity)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Category c
    WHERE LOWER(LTRIM(RTRIM(c.CategoryName))) = LOWER(LTRIM(RTRIM(v.CategoryName)))
);
GO

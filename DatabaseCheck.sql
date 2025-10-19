-- Quick Database Check Script
-- Run this in SQL Server Management Studio to check if everything exists

-- Check if database exists
SELECT name FROM sys.databases WHERE name = 'CmsASPDb';

-- Check if tables exist
USE CmsASPDb;
GO

-- Check TblPatient table
SELECT COUNT(*) as PatientCount FROM TblPatient;

-- Check TblMembership table  
SELECT COUNT(*) as MembershipCount FROM TblMembership;

-- Check TblDoctor table
SELECT COUNT(*) as DoctorCount FROM TblDoctor;

-- Show table structure
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'TblPatient';

-- Show sample data
SELECT TOP 5 * FROM TblPatient;
SELECT TOP 5 * FROM TblMembership;
SELECT TOP 5 * FROM TblDoctor;



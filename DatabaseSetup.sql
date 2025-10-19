-- Database Setup Script for Clinic Management System
-- Run this script in your SQL Server Management Studio

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CmsASPDb')
BEGIN
    CREATE DATABASE CmsASPDb;
END
GO

USE CmsASPDb;
GO

-- Create TblPatient table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TblPatient' AND xtype='U')
BEGIN
    CREATE TABLE TblPatient (
        PatientId int IDENTITY(1,1) PRIMARY KEY,
        MMRNumber nvarchar(50) NOT NULL,
        FullName nvarchar(100) NOT NULL,
        Gender nvarchar(10) NOT NULL,
        Phone nvarchar(15) NOT NULL,
        Address nvarchar(250),
        MembershipId int,
        DOB date,
        IsActive bit DEFAULT 1,
        IsVisited bit DEFAULT 0
    );
END
GO

-- Create TblMembership table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TblMembership' AND xtype='U')
BEGIN
    CREATE TABLE TblMembership (
        MembershipId int IDENTITY(1,1) PRIMARY KEY,
        MembershipType nvarchar(50) NOT NULL,
        IsActive bit DEFAULT 1
    );
    
    -- Insert sample memberships
    INSERT INTO TblMembership (MembershipType) VALUES 
    ('Basic'),
    ('Premium'),
    ('Gold'),
    ('Platinum');
END
GO

-- Create TblDoctor table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TblDoctor' AND xtype='U')
BEGIN
    CREATE TABLE TblDoctor (
        DoctorId int IDENTITY(1,1) PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        Specialization nvarchar(100) NOT NULL,
        Phone nvarchar(15) NOT NULL,
        Address nvarchar(250),
        ConsultationFee decimal(10,2) NOT NULL,
        IsActive bit DEFAULT 1
    );
    
    -- Insert sample doctors
    INSERT INTO TblDoctor (Name, Specialization, Phone, Address, ConsultationFee) VALUES
    ('Dr. John Smith', 'General Medicine', '9876543210', '123 Medical Center, City', 500.00),
    ('Dr. Sarah Johnson', 'Cardiology', '9876543211', '456 Heart Clinic, City', 800.00),
    ('Dr. Michael Brown', 'Orthopedics', '9876543212', '789 Bone Center, City', 700.00),
    ('Dr. Emily Davis', 'Pediatrics', '9876543213', '321 Children Hospital, City', 600.00),
    ('Dr. Robert Wilson', 'Dermatology', '9876543214', '654 Skin Clinic, City', 550.00);
END
GO

-- Create TblAppointment table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TblAppointment' AND xtype='U')
BEGIN
    CREATE TABLE TblAppointment (
        AppointmentId int IDENTITY(1,1) PRIMARY KEY,
        PatientId int NOT NULL,
        PatientName nvarchar(100),
        PatientMMR nvarchar(50),
        AppointmentDate date NOT NULL,
        TimeSlot nvarchar(50) NOT NULL,
        ConsultationType nvarchar(50),
        DoctorName nvarchar(100),
        ConsultationFee decimal(10,2) DEFAULT 0,
        UserId int DEFAULT 1,
        TokenNo int NOT NULL,
        IsVisited bit DEFAULT 0,
        IsActive bit DEFAULT 1,
        FOREIGN KEY (PatientId) REFERENCES TblPatient(PatientId)
    );
END
GO

PRINT 'Database setup completed successfully!';



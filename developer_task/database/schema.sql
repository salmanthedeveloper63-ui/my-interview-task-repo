-- MyApp Database Schema
-- SQL Server

-- Create Database
CREATE DATABASE MyAppDb;
GO

USE MyAppDb;
GO

-- Users Table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Name NVARCHAR(100) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    INDEX IX_Users_Email (Email)
);
GO

-- Items Table  
CREATE TABLE Items (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Price DECIMAL(18,2) NOT NULL DEFAULT 0,
    Quantity INT NOT NULL DEFAULT 0,
    UserId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_Items_Users FOREIGN KEY (UserId) 
        REFERENCES Users(Id) ON DELETE CASCADE,
    INDEX IX_Items_UserId (UserId),
    INDEX IX_Items_CreatedAt (CreatedAt DESC)
);
GO

-- Sample Data (Optional for testing)
-- INSERT INTO Users (Email, PasswordHash, Name, CreatedAt)
-- VALUES ('test@example.com', '$2a$11$...', 'Test User', GETDATE());
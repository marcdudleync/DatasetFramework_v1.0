-- Database Setup for Dataset Framework Example
-- Execute these scripts in your SQL Server instance to set up the example database

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ExampleDb')
BEGIN
    CREATE DATABASE ExampleDb;
END
GO

USE ExampleDb;
GO

-- Create Customers Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers')
BEGIN
    CREATE TABLE Customers (
        CustomerId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Stored Procedure: Get Customer By ID
CREATE OR ALTER PROCEDURE usp_GetCustomerById
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CustomerId, 
        Name, 
        Email, 
        CreatedDate
    FROM Customers
    WHERE CustomerId = @CustomerId;
END
GO

-- Stored Procedure: Get All Customers
CREATE OR ALTER PROCEDURE usp_GetAllCustomers
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CustomerId, 
        Name, 
        Email, 
        CreatedDate
    FROM Customers
    ORDER BY CreatedDate DESC;
END
GO

-- Stored Procedure: Create Customer
CREATE OR ALTER PROCEDURE usp_CreateCustomer
    @Name NVARCHAR(100),
    @Email NVARCHAR(100),
    @CreatedDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @CreatedDate IS NULL
        SET @CreatedDate = GETDATE();
    
    INSERT INTO Customers (Name, Email, CreatedDate)
    VALUES (@Name, @Email, @CreatedDate);
    
    -- Return the newly created customer
    SELECT 
        CustomerId, 
        Name, 
        Email, 
        CreatedDate
    FROM Customers
    WHERE CustomerId = SCOPE_IDENTITY();
END
GO

-- Stored Procedure: Update Customer
CREATE OR ALTER PROCEDURE usp_UpdateCustomer
    @CustomerId INT,
    @Name NVARCHAR(100),
    @Email NVARCHAR(100),
    @CreatedDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Customers
    SET 
        Name = @Name,
        Email = @Email,
        CreatedDate = @CreatedDate
    WHERE CustomerId = @CustomerId;
    
    -- Return the updated customer
    SELECT 
        CustomerId, 
        Name, 
        Email, 
        CreatedDate
    FROM Customers
    WHERE CustomerId = @CustomerId;
END
GO

-- Stored Procedure: Delete Customer
CREATE OR ALTER PROCEDURE usp_DeleteCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Customers
    WHERE CustomerId = @CustomerId;
    
    -- Return number of rows affected
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

-- Stored Procedure: Search Customers (Example of custom query)
CREATE OR ALTER PROCEDURE usp_SearchCustomers
    @SearchTerm NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CustomerId, 
        Name, 
        Email, 
        CreatedDate
    FROM Customers
    WHERE 
        Name LIKE '%' + @SearchTerm + '%' 
        OR Email LIKE '%' + @SearchTerm + '%'
    ORDER BY CreatedDate DESC;
END
GO

-- Insert Sample Data
INSERT INTO Customers (Name, Email, CreatedDate) VALUES
    ('John Doe', 'john.doe@example.com', GETDATE()),
    ('Jane Smith', 'jane.smith@example.com', GETDATE()),
    ('Bob Johnson', 'bob.johnson@example.com', GETDATE());
GO

PRINT 'Database setup complete!';
PRINT 'Sample data has been inserted.';
GO

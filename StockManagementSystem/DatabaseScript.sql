--1
CREATE DATABASE StockERPDB;
GO

USE StockERPDB;
GO

CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(50) NOT NULL
);

CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(100) NOT NULL,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    UnitPrice DECIMAL(18, 2) NOT NULL,
    StockQuantity INT DEFAULT 0, -- Burası elle değişmeyecek, Trigger ile değişecek
    IsActive BIT DEFAULT 1
);

CREATE TABLE StockMovements (
    MovementID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    MovementType CHAR(3) NOT NULL, -- 'IN' (Giriş) veya 'OUT' (Çıkış)
    Quantity INT NOT NULL,
    MovementDate DATETIME DEFAULT GETDATE(),
    Description NVARCHAR(255)
);

CREATE TABLE ProductPriceLogs (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT,
    OldPrice DECIMAL(18,2),
    NewPrice DECIMAL(18,2),
    ChangeDate DATETIME DEFAULT GETDATE()
);

--2
USE StockERPDB;
GO


CREATE TRIGGER trg_UpdateStock
ON StockMovements
AFTER INSERT
AS
BEGIN
    DECLARE @ProdID INT;
    DECLARE @Qty INT;
    DECLARE @Type CHAR(3);

    SELECT @ProdID = ProductID, @Qty = Quantity, @Type = MovementType FROM inserted;

    IF (@Type = 'IN')
    BEGIN
        UPDATE Products SET StockQuantity = StockQuantity + @Qty WHERE ProductID = @ProdID;
    END
    ELSE IF (@Type = 'OUT')
    BEGIN
        
        DECLARE @CurrentStock INT;
        SELECT @CurrentStock = StockQuantity FROM Products WHERE ProductID = @ProdID;

        IF (@CurrentStock < @Qty)
        BEGIN
            RAISERROR ('Yetersiz Stok! İşlem iptal edildi.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductID = @ProdID;
    END
END;
GO

CREATE TRIGGER trg_AuditPriceChange
ON Products
AFTER UPDATE
AS
BEGIN
    IF UPDATE(UnitPrice)
    BEGIN
        INSERT INTO ProductPriceLogs (ProductID, OldPrice, NewPrice)
        SELECT d.ProductID, d.UnitPrice, i.UnitPrice
        FROM deleted d
        INNER JOIN inserted i ON d.ProductID = i.ProductID
        WHERE d.UnitPrice <> i.UnitPrice;
    END
END;
GO

CREATE PROCEDURE sp_GetProductStockReport
AS
BEGIN
    SELECT 
        p.ProductName,
        c.CategoryName,
        p.StockQuantity,
        p.UnitPrice,
        (p.StockQuantity * p.UnitPrice) AS TotalValue
    FROM Products p
    INNER JOIN Categories c ON p.CategoryID = c.CategoryID
END;
GO

--3
USE StockERPDB;

INSERT INTO Categories (CategoryName) VALUES ('Bilgisayar');
INSERT INTO Products (ProductName, CategoryID, UnitPrice) VALUES ('MacBook Pro', 1, 50000);

INSERT INTO StockMovements (ProductID, MovementType, Quantity, Description)
VALUES (1, 'IN', 10, 'İlk Stok Girişi');

SELECT * FROM Products; 
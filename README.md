Smart Stock Management System (ERP Module)

A robust Stock Management & Inventory System built with C# (Windows Forms) and MS SQL Server.
Unlike standard CRUD applications, this project emphasizes Database-Level Business Logic. It utilizes Triggers, Stored Procedures, and Transactions to ensure data integrity, prevent negative stock levels, and maintain audit logs automatically without relying on the application layer.
Key Features
-Data Integrity via SQL Triggers: Stock quantities in the main table (Products) are read-only for the user. They are automatically updated only when a transaction is recorded in the StockMovements table.
-Prevention of Negative Stock: The database automatically rejects sales transactions if the stock is insufficient, utilizing ROLLBACK TRANSACTION within the trigger.
-Automated Audit Trail: Any change in product price is automatically logged into a separate history table (ProductPriceLogs) to track price fluctuations over time.
-High Performance Reporting: Complex reports (Joins, Aggregations) are handled via Stored Procedures rather than C# LINQ, ensuring better performance and security.
-Secure Database Architecture: Direct table manipulation is minimized; logic is encapsulated within the database engine.
Technology Stack
Language: C# (Windows Forms / .NET)
Database: Microsoft SQL Server 2022 (Express)
Data Access: ADO.NET (Chosen over Entity Framework to demonstrate raw SQL Query Writing and Stored Procedure execution skills).
Tools: Visual Studio 2022, SSMS.
Database Logic & Architecture
This is the core of the project. The logic resides in the database to ensure ACID properties.
1. Database Schema
Categories: Product categories.
Products: Master data (Stock quantity is managed here).
StockMovements: Transaction table (IN/OUT entries).
ProductPriceLogs: Audit table for historical data.
2. Advanced SQL Implementation
A. Automated Stock Update & Validation (Trigger)
When a record is inserted into StockMovements, this trigger fires. If it's a sale ('OUT'), it checks availability. If stock is low, it throws an error to the C# application.
code
SQL
CREATE TRIGGER trg_UpdateStock
ON StockMovements
AFTER INSERT
AS
BEGIN
    -- ... (Variables declaration)
    IF (@Type = 'OUT')
    BEGIN
        -- Check current stock before deducting
        IF (@CurrentStock < @Qty)
        BEGIN
            RAISERROR ('Insufficient Stock! Transaction Cancelled.', 16, 1);
            ROLLBACK TRANSACTION; -- Critical: Reverts the operation
            RETURN;
        END
        -- Update Logic
    END
END;
B. Price Change Auditing (Trigger)
Tracks changes in UnitPrice and logs the old vs. new price automatically.
code
SQL
CREATE TRIGGER trg_AuditPriceChange
ON Products
AFTER UPDATE
AS
BEGIN
    IF UPDATE(UnitPrice)
    BEGIN
        INSERT INTO ProductPriceLogs (ProductID, OldPrice, NewPrice)
        SELECT d.ProductID, d.UnitPrice, i.UnitPrice
        FROM deleted d INNER JOIN inserted i ON d.ProductID = i.ProductID
    END
END;
Screenshot
1. The Dashboard
<img width="2050" height="1389" alt="image" src="https://github.com/user-attachments/assets/7461cc10-25f5-4729-919c-55f02429a4c1" />

Installation & Setup
Clone the repository
code
Bash
git clone https://github.com/yourusername/Stock-Management-System.git
Setup Database
Open SQL Server Management Studio (SSMS).
Open the file DatabaseScript.sql (located in the /SQL folder).
Execute the script to create the Database, Tables, Triggers, and Stored Procedures.
Configure Connection
Open the solution in Visual Studio.
Go to Form1.cs and update the connectionString variable:
code
C#
string connectionString = @"Server=.\SQLEXPRESS;Database=StockERPDB;Trusted_Connection=True;TrustServerCertificate=True;";
Run the application!
👨‍💻 Author
[Adın Soyadın]
LinkedIn: [Linkedin Profil Linkin]
Portfolio: [Varsa Website Linkin]

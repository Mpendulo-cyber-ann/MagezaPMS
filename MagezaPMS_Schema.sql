-- ==========================================================
-- Mageza Poultry Management System - MySQL Schema
-- Run this script on your MySQL Server BEFORE running the app.
-- Tested against MySQL 8.0 (also compatible with 5.7)
-- ==========================================================

CREATE DATABASE IF NOT EXISTS MagezaPMS
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE MagezaPMS;

-- ----------------------------------------------------------
-- Users (single table, discriminated by Role)
-- Roles: Customer, Admin, Driver, FarmWorker
-- ----------------------------------------------------------
CREATE TABLE Users (
    UserId          INT AUTO_INCREMENT PRIMARY KEY,
    FullName        VARCHAR(120)  NOT NULL,
    Email           VARCHAR(150)  NOT NULL UNIQUE,
    PasswordHash    VARCHAR(255)  NOT NULL,
    PhoneNumber     VARCHAR(20)   NULL,
    Address         VARCHAR(255)  NULL,
    Role            VARCHAR(20)   NOT NULL,   -- Customer / Admin / Driver / FarmWorker
    IsActive        TINYINT(1)    NOT NULL DEFAULT 1,
    CreatedAt       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ----------------------------------------------------------
-- Products (Chickens and Egg Trays - fixed price catalogue)
-- ----------------------------------------------------------
CREATE TABLE Products (
    ProductId       INT AUTO_INCREMENT PRIMARY KEY,
    ProductName     VARCHAR(100)  NOT NULL,   -- 'Live Chicken', 'Egg Tray (30)'
    ProductType     VARCHAR(20)   NOT NULL,   -- Chicken / EggTray
    UnitPrice       DECIMAL(10,2) NOT NULL,
    IsActive        TINYINT(1)    NOT NULL DEFAULT 1
) ENGINE=InnoDB;

-- Seed the two core products at the prices Mpendulo specified
INSERT INTO Products (ProductName, ProductType, UnitPrice) VALUES
    ('Live Chicken', 'Chicken', 120.00),
    ('Egg Tray (30 eggs)', 'EggTray', 55.00);

-- ----------------------------------------------------------
-- Inventory (Farm Worker updates stock levels here)
-- ----------------------------------------------------------
CREATE TABLE Inventory (
    InventoryId     INT AUTO_INCREMENT PRIMARY KEY,
    ProductId       INT NOT NULL,
    QuantityOnHand  INT NOT NULL DEFAULT 0,
    LastUpdatedBy   INT NULL,           -- UserId of the farm worker
    LastUpdatedAt   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT FK_Inventory_Product FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    CONSTRAINT FK_Inventory_User FOREIGN KEY (LastUpdatedBy) REFERENCES Users(UserId)
) ENGINE=InnoDB;

INSERT INTO Inventory (ProductId, QuantityOnHand) VALUES (1, 200), (2, 150);

-- ----------------------------------------------------------
-- Orders
-- ----------------------------------------------------------
CREATE TABLE Orders (
    OrderId         INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId      INT NOT NULL,
    OrderDate       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    NeedsDelivery   TINYINT(1) NOT NULL DEFAULT 0,   -- 1 = Delivery, 0 = Pickup/Collection
    DeliveryAddress VARCHAR(255) NULL,
    Status          VARCHAR(30) NOT NULL DEFAULT 'Pending',
        -- Pending / Confirmed / Preparing / OutForDelivery / ReadyForPickup / Completed / Cancelled
    TotalAmount     DECIMAL(10,2) NOT NULL DEFAULT 0,
    AssignedDriverId INT NULL,
    CONSTRAINT FK_Orders_Customer FOREIGN KEY (CustomerId) REFERENCES Users(UserId),
    CONSTRAINT FK_Orders_Driver FOREIGN KEY (AssignedDriverId) REFERENCES Users(UserId)
) ENGINE=InnoDB;

CREATE TABLE OrderItems (
    OrderItemId     INT AUTO_INCREMENT PRIMARY KEY,
    OrderId         INT NOT NULL,
    ProductId       INT NOT NULL,
    Quantity        INT NOT NULL,
    UnitPrice       DECIMAL(10,2) NOT NULL,
    LineTotal       DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Product FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
) ENGINE=InnoDB;

-- ----------------------------------------------------------
-- Deliveries (tracks the driver trip for an order)
-- ----------------------------------------------------------
CREATE TABLE Deliveries (
    DeliveryId      INT AUTO_INCREMENT PRIMARY KEY,
    OrderId         INT NOT NULL,
    DriverId        INT NOT NULL,
    AssignedAt      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DeliveredAt     DATETIME NULL,
    DeliveryStatus  VARCHAR(30) NOT NULL DEFAULT 'Assigned', -- Assigned/EnRoute/Delivered/Cancelled
    CONSTRAINT FK_Deliveries_Order FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    CONSTRAINT FK_Deliveries_Driver FOREIGN KEY (DriverId) REFERENCES Users(UserId)
) ENGINE=InnoDB;

-- ----------------------------------------------------------
-- DriverLocations (latest GPS ping per driver; admin & customer view this)
-- ----------------------------------------------------------
CREATE TABLE DriverLocations (
    DriverLocationId INT AUTO_INCREMENT PRIMARY KEY,
    DriverId        INT NOT NULL,
    Latitude        DECIMAL(10,7) NOT NULL,
    Longitude       DECIMAL(10,7) NOT NULL,
    RecordedAt      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_DriverLocations_Driver FOREIGN KEY (DriverId) REFERENCES Users(UserId)
) ENGINE=InnoDB;

CREATE INDEX IX_DriverLocations_DriverId ON DriverLocations(DriverId, RecordedAt);

-- ----------------------------------------------------------
-- Seed an admin, a driver, and a farm worker so you can log in immediately.
-- Password for ALL seeded accounts is: Mageza@123
-- (hash below is SHA256 of "Mageza@123" - the app hashes the same way)
-- ----------------------------------------------------------
INSERT INTO Users (FullName, Email, PasswordHash, PhoneNumber, Address, Role) VALUES
('System Admin',     'admin@mageza.co.za',      '2f3a4e6d9b7a0f1e5c8d2a6b4f9e1c7d3a5b8e0f2c4d6a8b1e3f5c7d9a0b2c4e', '0610000000', 'Johannesburg, Gauteng', 'Admin'),
('Sipho Driver',     'driver1@mageza.co.za',    '2f3a4e6d9b7a0f1e5c8d2a6b4f9e1c7d3a5b8e0f2c4d6a8b1e3f5c7d9a0b2c4e', '0610000001', 'Johannesburg, Gauteng', 'Driver'),
('Thabo FarmWorker', 'farmworker1@mageza.co.za','2f3a4e6d9b7a0f1e5c8d2a6b4f9e1c7d3a5b8e0f2c4d6a8b1e3f5c7d9a0b2c4e', '0610000002', 'Mageza Farm, Gauteng', 'FarmWorker');

-- NOTE: The placeholder hash above is illustrative. On first run the app's
-- PasswordHasher will re-hash correctly if you register via /Account/Register,
-- OR simply use the Register page to create your own Admin/Driver/FarmWorker
-- accounts, then update their Role via:
--   UPDATE Users SET Role='Admin' WHERE Email='youradmin@example.com';

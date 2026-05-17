-- ============================================================
--  Office Supply Request System — MySQL Database Setup Script
--  Run this in phpMyAdmin, MySQL Workbench, or CLI:
--      mysql -u root -p < database_setup.sql
-- ============================================================

CREATE DATABASE IF NOT EXISTS office_supply_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_general_ci;

USE office_supply_db;

-- ── Users ────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS Users (
    UserID   INT          AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50)  NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    Role     VARCHAR(10)  NOT NULL DEFAULT 'User'
);

-- ── Items ────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS Items (
    ItemID      INT          AUTO_INCREMENT PRIMARY KEY,
    UserID      INT          NOT NULL,
    ItemName    VARCHAR(100) NOT NULL,
    Quantity    INT          NOT NULL DEFAULT 1,
    Description TEXT,
    FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);

-- ── Requests ─────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS Requests (
    RequestID INT         AUTO_INCREMENT PRIMARY KEY,
    UserID    INT         NOT NULL,
    ItemID    INT         NOT NULL,
    Status    VARCHAR(20) NOT NULL DEFAULT 'Pending',
    FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE,
    FOREIGN KEY (ItemID) REFERENCES Items(ItemID)  ON DELETE CASCADE
);

-- ── Seed default accounts ─────────────────────────────────────
INSERT IGNORE INTO Users (Username, Password, Role)
VALUES
    ('admin',  'admin123', 'Admin'),
    ('user1',  'user123',  'User'),
    ('user2',  'user123',  'User');

-- ── Sample items (owned by user1, UserID = 2) ─────────────────
-- (Run AFTER the users are inserted; adjust UserID if needed)
INSERT IGNORE INTO Items (UserID, ItemName, Quantity, Description)
VALUES
    (2, 'Ballpen (Blue)', 50, 'Standard blue ballpoint pen'),
    (2, 'A4 Bond Paper',  10, '500-sheet ream, 80gsm'),
    (2, 'Stapler',         2, 'Heavy duty, half-strip');

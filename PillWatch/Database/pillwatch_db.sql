-- =========================================
-- Project: PillWatch
-- Database: pillwatch_db
-- Database Engine: MySQL / MariaDB
-- =========================================

CREATE DATABASE IF NOT EXISTS pillwatch_db
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE pillwatch_db;

CREATE TABLE IF NOT EXISTS medicines (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    category VARCHAR(100),
    quantity INT NOT NULL,
    expiry_date DATE NOT NULL,
    storage_location VARCHAR(150),
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CHECK (quantity > 0)
);

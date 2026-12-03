# PillWatch

## Project Overview

PillWatch is a Windows Forms desktop application designed
to help households record, organize and manage their
medicines in a centralized inventory.

The application allows users to record medicine details,
including names, categories, quantities, expiry dates,
storage locations and additional inventory notes.

PillWatch is strictly intended for inventory management.
It does not provide medical advice, dosage recommendations,
diagnoses or medicine-selling services.

## Features

- Add new medicines.
- View registered medicines.
- Edit existing medicine information.
- Remove medicines with confirmation.
- Record and display expiry dates.
- Automatically load medicine records on startup.
- Refresh the medicine inventory.
- Validate user input.
- Permanently store records in a database.
- Handle database connection errors.

## Technologies Used

- C#
- Windows Forms (WinForms)
- .NET
- Visual Studio
- MySQL / MariaDB
- XAMPP
- phpMyAdmin
- MySqlConnector
- Git and GitHub

## Software Architecture

The application follows the MVC
(Model-View-Controller) architecture.

### Model

Represents medicine data and manages database operations.

- Medicine.cs
- MedicineRepository.cs

### View

Provides the graphical user interface.

- Form1.cs
- MedicineForm.cs

### Controller

Manages application logic, validates user input
and connects the View to the Model.

- MedicineController.cs

### Data

Manages the database connection.

- DatabaseConnection.cs

## Database

Database name: pillwatch_db

Table name: medicines

The database supports the four CRUD operations:

- CREATE: Add medicine records.
- READ: Retrieve medicine records.
- UPDATE: Modify medicine records.
- DELETE: Remove medicine records.

The database creation script is provided in
the Database folder.

## Installation and Setup

1. Clone or download this repository.
2. Install Visual Studio with the .NET desktop
   development workload.
3. Install XAMPP.
4. Start Apache and MySQL in XAMPP.
5. Open phpMyAdmin at http://localhost/phpmyadmin/.
6. Import or execute Database/pillwatch_db.sql.
7. Open the PillWatch solution in Visual Studio.
8. Restore the NuGet packages.
9. Check the database connection settings in
   DatabaseConnection.cs.
10. Build and run the application.

## Default Local Database Configuration

- Server: 127.0.0.1
- Port: 3306
- Database: pillwatch_db

Configure the username and password according
to your local database installation.

## Future Improvements

- Automatic expiry reminders.
- Color-coded expiry status indicators.
- Advanced inventory filtering.
- Dashboard statistics.
- Improved user interface.
- Medicine disposal history.

## Developer

GitHub: Gisubizo1005200

## Academic Purpose

This project was developed as a personal academic
project for Lab 3, demonstrating Windows Forms
development, database integration, CRUD operations
and MVC architecture.

## Disclaimer

PillWatch is an inventory management application.
It is not a medical application and does not determine
whether a medicine is safe to consume.

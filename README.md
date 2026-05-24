# Library Management System

Welcome to the Library Management System. This application is built using C# WinForms and SQL Server.

## ⚠️ Important: Initial Setup Required

The application will **not** work until the database is set up correctly. Follow these steps before running the `.exe` file:

### 1. Database Setup
1. Open **SQL Server Management Studio (SSMS)**.
2. Open the file `DatabaseSchema.sql` located in this project folder.
3. Execute the script (Press **F5**). This will:
   - Create the `library` database.
   - Create all necessary tables (Books, Customers, Borrowing, etc.).
   - Insert sample data to get you started.

### 2. Connection Check
The application connects to `(local)` SQL Server using Windows Authentication by default.
- If your SQL Server instance has a different name, you must update the connection string in `Database/ConnectionHelper.cs` and rebuild the project.

---
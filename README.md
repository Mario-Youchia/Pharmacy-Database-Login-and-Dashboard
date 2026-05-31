# Pharmacy Database Login and Dashboard

Pharmacy Database Login and Dashboard is a C# Windows Forms desktop application connected to a SQL Server database. The project includes a login interface, password reset flow, manager dashboard, SQL schema/sample data, database connection/query handling, and custom validation/error dialogs.

## Preview

![Pharmacy login screen](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-login-screen.png)

The login screen allows a user to enter account credentials and access the dashboard.

![Pharmacy manager dashboard](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-manager-dashboard.png)

The manager dashboard shows customer and pharmacist counts, product status visualization, sales chart area, date/time display, and navigation tabs for products, pharmacists, suppliers, and reports.

![Pharmacy manager dashboard account menu](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-manager-dashboard-account-menu.png)

The dashboard also includes an account dropdown with profile and logout options.

## Password Reset Flow

![Reset password form](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-reset-password-form.png)

The reset-password form collects account-related information before allowing a password reset.

![New password form](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-new-password-form.png)

After account information is verified, the user can enter and confirm a new password.

![Password changed dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-password-changed-dialog.png)

A confirmation dialog is shown after the password is changed successfully.

## Validation and Error Dialogs

![Empty credentials dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-login-error-empty-credentials-dialog.png)

The application handles missing username/password input.

![Invalid credentials dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-login-error-invalid-credentials-dialog.png)

The application also handles invalid login credentials and directs the user toward password reset.

![Reset password error dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-reset-password-error-dialog.png)

The reset-password flow displays an error dialog when the entered account information does not match the database.

![New password error dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-new-password-error-dialog.png)

The new-password form validates matching password entries.

![Database connection error dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-database-connection-error-dialog.png)

The interface includes a custom dialog for database connection errors.

![Closing connection error dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-closing-connection-error-dialog.png)

The project also includes handling for connection-closing errors.

![Query error dialog](public/images/projects/pharmacy-database-login-and-dashboard/pharmacy-query-error-dialog.png)

SQL query execution errors are handled through a separate dialog.

## Main Features

* Login interface connected to a SQL Server database
* Password reset flow with account information validation
* New-password form with password confirmation
* Manager dashboard with customer/pharmacist counts
* Product-status chart and sales-chart area
* Account dropdown with profile/logout options
* Custom validation and error dialogs
* SQL schema and sample data for accounts, customers, suppliers, products, login history, and sales
* Cleaned local paths and generic database connection string for public use

## Technical Overview

The project is implemented in C# using Windows Forms. The GUI is divided into separate forms for login, password reset, new password entry, manager dashboard, success messages, and error dialogs.

Database access is handled through `DatabaseManager`, while `Controller` provides higher-level methods used by the interface. The SQL script creates the main database tables used by the application:

```text
Accounts
Customers
Suppliers
Products
LoginHistory
Sales
```

The manager dashboard reads data from the database to display customer and pharmacist counts, product status values, and sales-related chart data.

## How to Run

1. Open the project in Visual Studio.
2. Run the SQL script in the `SQL` folder to create and populate the `PharmacyManagementSystem` database.
3. Open `GUI/DatabaseManager.cs`.
4. Check the connection string:

```csharp
string Connection_String = @"Data Source=localhost;Initial Catalog=PharmacyManagementSystem;Integrated Security=True";
```

5. Change `localhost` only if your SQL Server instance uses a different local server name.
6. Build and run the Windows Forms project.

Demo accounts from the simplified SQL data:

```text
manager_demo / demo123
pharmacist_demo / demo123
staff_demo / demo123
```

## Limitations

The project focuses on the login, password-reset, manager-dashboard, database-query, and validation-dialog parts of a pharmacy database interface. The dashboard contains navigation buttons for products, pharmacists, suppliers, and reports, but those sections were not completed as full management modules.

The application depends on Windows Forms and SQL Server, so it is intended to run on Windows with Visual Studio and a local SQL Server setup.

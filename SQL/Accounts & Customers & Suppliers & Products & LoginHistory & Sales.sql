IF DB_ID('PharmacyManagementSystem') IS NULL
BEGIN
    CREATE DATABASE PharmacyManagementSystem;
END
GO

USE PharmacyManagementSystem;
GO

DROP TABLE IF EXISTS Sales;
DROP TABLE IF EXISTS LoginHistory;
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Suppliers;
DROP TABLE IF EXISTS Customers;
DROP TABLE IF EXISTS Accounts;
GO

CREATE TABLE Accounts
(
    ID int not null,
    Username varchar(18) not null,
    Password varchar(18) not null,
    FirstName varchar(10),
    LastName varchar(10),
    PhoneNumber bigint,
    EmailAddress varchar(100),
    Position varchar(20),
    HireDate date,
    Bdate date,
    NationalId bigint,
    Present bit, -- true if present, otherwise false
    Salary float,
    Gender bit, -- 0 for male and 1 for female
    PRIMARY KEY(ID)
);

INSERT INTO Accounts
(
    ID, Username, Password, FirstName, LastName, PhoneNumber,
    EmailAddress, Position, HireDate, Bdate, NationalId, Present, Salary, Gender
)
VALUES
(
    1001, 'manager_demo', 'demo123', 'Manager', 'Demo', 1000000001,
    'manager.demo@example.com', 'Manager', '2020-01-01', '1985-01-01',
    10000000000001, 0, 8000, 0
);

INSERT INTO Accounts
(
    ID, Username, Password, FirstName, LastName, PhoneNumber,
    EmailAddress, Position, HireDate, Bdate, NationalId, Present, Salary, Gender
)
VALUES
(
    1002, 'pharmacist_demo', 'demo123', 'Pharma', 'Demo', 1000000002,
    'pharmacist.demo@example.com', 'Pharmacist', '2020-02-01', '1990-02-01',
    10000000000002, 0, 5000, 1
);

INSERT INTO Accounts
(
    ID, Username, Password, FirstName, LastName, PhoneNumber,
    EmailAddress, Position, HireDate, Bdate, NationalId, Present, Salary, Gender
)
VALUES
(
    1003, 'staff_demo', 'demo123', 'Staff', 'Demo', 1000000003,
    'staff.demo@example.com', 'Pharmacist', '2021-01-15', '1992-03-10',
    10000000000003, 0, 4500, 0
);

CREATE TABLE Customers
(
    ID int not null,
    FirstName varchar(10),
    LastName varchar(10),
    RegisterationDate date not null,
    PhoneNumber bigint,
    Gender bit, -- 0 for male and 1 for female
    PRIMARY KEY(ID)
);

INSERT INTO Customers
(
    ID, FirstName, LastName, RegisterationDate, PhoneNumber, Gender
)
VALUES
(2001, 'Customer', 'One', '2021-01-10', 2000000001, 0);

INSERT INTO Customers
(
    ID, FirstName, LastName, RegisterationDate, PhoneNumber, Gender
)
VALUES
(2002, 'Customer', 'Two', '2021-02-12', 2000000002, 1);

INSERT INTO Customers
(
    ID, FirstName, LastName, RegisterationDate, PhoneNumber, Gender
)
VALUES
(2003, 'Customer', 'Three', '2021-03-19', 2000000003, 0);

INSERT INTO Customers
(
    ID, FirstName, LastName, RegisterationDate, PhoneNumber, Gender
)
VALUES
(2004, 'Customer', 'Four', '2021-04-20', 2000000004, 1);

CREATE TABLE Suppliers
(
    ID int not null,
    Name varchar(50) not null,
    PhoneNumber bigint,
    IsAvailable bit not null,
    RegisterationDate date,
    PRIMARY KEY(ID)
);

INSERT INTO Suppliers
(
    ID, Name, PhoneNumber, IsAvailable, RegisterationDate
)
VALUES
(1, 'Demo Supplier 1', 3000000001, 1, '2020-01-01');

INSERT INTO Suppliers
(
    ID, Name, PhoneNumber, IsAvailable, RegisterationDate
)
VALUES
(2, 'Demo Supplier 2', 3000000002, 1, '2020-02-01');

INSERT INTO Suppliers
(
    ID, Name, PhoneNumber, IsAvailable, RegisterationDate
)
VALUES
(3, 'Demo Supplier 3', 3000000003, 1, '2020-03-01');

INSERT INTO Suppliers
(
    ID, Name, PhoneNumber, IsAvailable, RegisterationDate
)
VALUES
(4, 'Demo Supplier 4', 3000000004, 1, '2020-04-01');

CREATE TABLE Products
(
    ID int not null,
    ProductName varchar(100) not null,
    Category varchar(50),
    Quantity int not null,
    SupplierID int,
    RegisterationDate date not null,
    ProductionDate date,
    ExpiryDate date not null,
    PricePerUnit float not null,
    InitialPrice float not null,
    PRIMARY KEY(ID),
    FOREIGN KEY(SupplierID) REFERENCES Suppliers(ID)
);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(1, 'Demo Product 1', 'tablets', 500, 1, '2021-01-01', '2020-12-01', '2024-12-01', 50, 40);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(2, 'Demo Product 2', 'tablets', 250, 1, '2021-01-05', '2020-12-05', '2024-12-05', 25, 18);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(3, 'Demo Product 3', 'syrup', 100, 2, '2021-02-01', '2021-01-01', '2024-01-01', 35, 25);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(4, 'Demo Product 4', 'cream', 80, 2, '2021-02-10', '2021-01-10', '2024-01-10', 60, 45);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(5, 'Demo Product 5', 'tablets', 0, 3, '2021-03-01', '2021-02-01', '2024-02-01', 15, 10);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(6, 'Demo Product 6', 'capsules', 150, 3, '2021-03-15', '2021-02-15', '2024-02-15', 80, 65);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(7, 'Demo Product 7', 'drops', 120, 4, '2021-04-01', '2021-03-01', '2024-03-01', 30, 20);

INSERT INTO Products
(
    ID, ProductName, Category, Quantity, SupplierID,
    RegisterationDate, ProductionDate, ExpiryDate, PricePerUnit, InitialPrice
)
VALUES
(8, 'Demo Product 8', 'tablets', 300, 4, '2021-04-15', '2021-03-15', '2024-03-15', 45, 32);

CREATE TABLE LoginHistory
(
    ID int not null,
    LogIn datetime not null,
    Duration float not null,
    LogOut datetime not null,
    PRIMARY KEY(ID, LogIn),
    FOREIGN KEY(ID) REFERENCES Accounts(ID)
);

INSERT INTO LoginHistory
(
    ID, LogIn, Duration, LogOut
)
VALUES
(1001, '2021-06-01 09:00:00', 2.5, '2021-06-01 11:30:00');

INSERT INTO LoginHistory
(
    ID, LogIn, Duration, LogOut
)
VALUES
(1002, '2021-06-01 12:00:00', 3.0, '2021-06-01 15:00:00');

CREATE TABLE Sales
(
    AccountID int not null,
    CustomerID int not null,
    ProductID int not null,
    Quantity int not null,
    SaleDate datetime not null,
    PRIMARY KEY(SaleDate),
    FOREIGN KEY(AccountID) REFERENCES Accounts(ID),
    FOREIGN KEY(CustomerID) REFERENCES Customers(ID),
    FOREIGN KEY(ProductID) REFERENCES Products(ID)
);

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1002, 2001, 1, 2, '2021-06-01 09:30:00');

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1002, 2002, 2, 1, '2021-06-01 10:00:00');

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1003, 2003, 3, 2, '2021-06-02 11:15:00');

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1003, 2004, 4, 1, '2021-06-02 12:45:00');

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1002, 2001, 6, 1, '2021-06-03 13:20:00');

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1002, 2002, 7, 3, '2021-06-04 14:10:00');

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1003, 2003, 8, 2, '2021-06-05 15:30:00');

INSERT INTO Sales
(
    AccountID, CustomerID, ProductID, Quantity, SaleDate
)
VALUES
(1001, 2004, 1, 1, '2021-06-06 16:00:00');

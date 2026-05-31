using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_Implementation
{
    class Controller
    {
        DatabaseManager databaseManager;
        public Controller()
        {
            databaseManager = new DatabaseManager();
        }

        public object Login(string username, string password)
        {
            string Query = "SELECT Position FROM Accounts WHERE Username = '" + username + "' AND Password = '" + password + "'";
            return databaseManager.ExecuteScalar(Query);
        }

        public object GetName(string username, string password)
        {
            string Query = "SELECT FirstName FROM Accounts WHERE Username = '" + username + "' AND Password = '" + password + "'";
            return databaseManager.ExecuteScalar(Query);
        }

        public void TerminateConnection()
        {
            databaseManager.CloseConnection();
        }

        public int CountPharmacists()
        {
            string Query = "SELECT COUNT(ID) FROM Accounts WHERE Position = 'Pharmacist'";
            return (int)databaseManager.ExecuteScalar(Query);
        }
        public int CountCustomers()
        {
            string Query = "SELECT COUNT(ID) FROM Customers;";
            return (int)databaseManager.ExecuteScalar(Query);
        }
        public int CountNewCustomers()
        {
            DateTime StartDate = DateTime.Today.AddDays(-7);
            DateTime EndDate = DateTime.Today;
            string From = StartDate.GetDateTimeFormats('d')[5];
            string To = EndDate.GetDateTimeFormats('d')[5];
            string Query = "SELECT Count(ID) FROM Customers WHERE RegisterationDate >= '" + From + "' AND RegisterationDate <=  '" + To + "'";
            return (int)databaseManager.ExecuteScalar(Query);
        }

        public int CountAvailableProducts()
        {
            string Today = DateTime.Today.GetDateTimeFormats('d')[5];
            string Query = "SELECT COUNT(ID) FROM Products WHERE Quantity > 0 AND ExpiryDate > '" + Today + "'";
            return (int)databaseManager.ExecuteScalar(Query);
        }

        public int CountExpiredProducts()
        {
            string Today = DateTime.Today.GetDateTimeFormats('d')[5];
            string Query = "SELECT COUNT(ID) FROM Products WHERE Quantity > 0 AND ExpiryDate <= '" + Today + "'";
            return (int)databaseManager.ExecuteScalar(Query);
        }

        public int CountOutOfStockProducts()
        {
            string Query = "SELECT COUNT(ID) FROM Products WHERE Quantity = 0";
            return (int)databaseManager.ExecuteScalar(Query);
        }
        
        public void RegisterLoginHistory(string username, string password, DateTime login, DateTime logout)
        {
            string TempQuery = "SELECT ID FROM Accounts WHERE Username = '" + username + "' AND Password = '" + password + "'";
            string ID = databaseManager.ExecuteScalar(TempQuery).ToString();
            double Duration = (logout - login).TotalHours;
            string Query = "INSERT INTO LoginHistory (ID, LogIn, Duration, LogOut) VALUES (" + ID + ", '" + login + "', " + Duration + ", '" + logout + "')";
            databaseManager.ExecuteNonQuery(Query);
        }

        public DataTable Sales()
        {
            DateTime StartDate = DateTime.Today.AddDays(-30);
            DateTime EndDate = DateTime.Today;
            string From = StartDate.GetDateTimeFormats('d')[5];
            string To = EndDate.GetDateTimeFormats('d')[5];
            string Query = "SELECT CAST(SaleDate AS DATE) AS [SaleDate], SUM(Sales.Quantity * Products.PricePerUnit) AS [SalesPerDay] FROM Sales JOIN Products ON Sales.ProductID = Products.ID WHERE SaleDate > '" + From + "' AND SaleDate < '" + To + "' GROUP BY CAST(SaleDate AS DATE)";
            return databaseManager.ExecuteReader(Query);
        }

        public DataTable ValidateInformation(string ID)
        {
            string Query = "SELECT * FROM Accounts WHERE ID = '" + ID + "'";
            return databaseManager.ExecuteReader(Query);
        }

        public void ChangePassword(string username, string password)
        {
            string Query = "UPDATE Accounts SET Password = '" + password + "' WHERE Username = '" + username + "'";
            databaseManager.ExecuteNonQuery(Query);
        }
        /*public int DeleteSupplier(string snum)
        {
            string query = "DELETE FROM S WHERE S#='" + snum + "';";
            return dbMan.ExecuteNonQuery(query);
        }


*/
    }
}

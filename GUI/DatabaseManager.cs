using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Media;
using System.Windows.Forms;


namespace GUI_Implementation
{
    class DatabaseManager
    {
        string Connection_String = @"Data Source=localhost;Initial Catalog=PharmacyManagementSystem;Integrated Security=True";
        SqlConnection myConnection;

        public DatabaseManager()
        {
            myConnection = new SqlConnection(Connection_String);
            try
            {
                myConnection.Open();
            }
            catch (Exception)
            {
                AppSounds.PlayError();
                ConnectionError error = new ConnectionError();
                error.TopMost = true;
                error.Show();
            }
        }

        public int ExecuteNonQuery(string query)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                return myCommand.ExecuteNonQuery();
            }
            catch (Exception)
            {
                AppSounds.PlayError();
                QuerryError error = new QuerryError();
                error.TopMost = true;
                error.Show();
                return 0;
            }
        }

        public object ExecuteScalar(string query)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                return myCommand.ExecuteScalar();
            }
            catch (Exception)
            {
                AppSounds.PlayError();
                QuerryError error = new QuerryError();
                error.TopMost = true;
                error.Show();
                return 0;
            }
        }

        public DataTable ExecuteReader(string Query)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand(Query, myConnection);
                SqlDataReader reader = myCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    reader.Close();
                    return dt;
                }
                else
                {
                    reader.Close();
                    return null;
                }
            }
            catch (Exception)
            {
                AppSounds.PlayError();
                QuerryError error = new QuerryError();
                error.TopMost = true;
                error.Show();
                return null;
            }
        }
        
        public void CloseConnection()
        {
            try
            {
                myConnection.Close();
            }
            catch (Exception)
            {
                AppSounds.PlayError();
                ClosingConnectionError error = new ClosingConnectionError();
                error.TopMost = true;
                error.Show();
            }
        }
    }
};
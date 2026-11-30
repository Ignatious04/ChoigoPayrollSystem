using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ChoigoPayrollSystem.Data_Access_Layer
{
    public class AdminRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public AdminRepository()
        {
            _dbConnection = new DatabaseConnection();
        }

        public void CreateAdmin(string username, string password)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO TBL_Admins (Username, Password, IsDeleted)
                    VALUES (@username, @password, 'No');", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ReadAdmin(int adminID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"SELECT Username, Password FROM TBL_Admins WHERE AdminID = @adminID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@adminID", adminID);
                    
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            AdminEntity.Username = reader["Username"].ToString();
                            AdminEntity.Password = reader["Password"].ToString();
                        }
                    }
                }
            }
        }

        public void UpdateAdmin(int adminID, string password)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"UPDATE TBL_Admins SET Password = @password WHERE AdminID = @adminID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@adminID", adminID);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteAdmin(int adminID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"UPDATE TBL_Admins SET IsDeleted = 'Yes' WHERE AdminID = @adminID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@adminID", adminID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetAdmins()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT AdminID, Username, Password FROM TBL_Admins WHERE IsDeleted = 'No';", sqlConnection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
            }
        }

        public bool CheckAccount(string username)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"SELECT * FROM TBL_Admins WHERE username = @username;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return true;
                        }

                        return false;
                    }
                }
            }
        }

        public bool CheckCredentials(string username, string password)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TBL_Admins WHERE Username = @username AND Password = @password AND IsDeleted = 'No'", sqlConnection))
                {

                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return true;
                        }

                        return false;
                    }
                }
            }
        }
    }
}

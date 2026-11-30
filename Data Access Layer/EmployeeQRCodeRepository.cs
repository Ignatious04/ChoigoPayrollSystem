using ChoigoPayrollSystem.Classes;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Employee
{
    public class EmployeeQRCodeRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public EmployeeQRCodeRepository()
        {
            _dbConnection = new DatabaseConnection();
        }

        public void CreateQRCode(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO TBL_EmployeeQRCodes (EmployeeID, QRCodeData, DateIssued) VALUES (@employeeID, @qrCodeData, GETDATE())", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@qrCodeData", EmployeeEntity.QRCodeData);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateQRCode(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open(); 

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_EmployeeQRCodes SET QRCodeData = @qrCodeData, DateIssued = GETDATE() WHERE EmployeeID = @employeeID", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@qrCodeData", EmployeeEntity.QRCodeData);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool CheckQRCodeByID(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT QRCodeData FROM TBL_EmployeeQRCodes WHERE EmployeeID = @employeeID", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);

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

        public int CheckQRCode(string qrCodeData)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT EmployeeID FROM TBL_EmployeeQRCodes WHERE QRCodeData = @qrCodeData", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@qrCodeData", qrCodeData);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Convert.ToInt32(reader["EmployeeID"]);
                        }

                        return 0;
                    }
                }
            }
        }
    }
}

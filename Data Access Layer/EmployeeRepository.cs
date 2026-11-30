using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Attendance;
using ChoigoPayrollSystem.Entities;
using ChoigoPayrollSystem.Employee;

namespace ChoigoPayrollSystem.Data_Access_Layer
{
    public class EmployeeRepository
    {
        private readonly DatabaseConnection _dbConnection;
        private readonly EmployeeQRCodeRepository _employeeQRCodeRepository;

        public EmployeeRepository()
        {
            _dbConnection = new DatabaseConnection();
            _employeeQRCodeRepository = new EmployeeQRCodeRepository();
        }

        public int CreateEmployee(string firstName, string middleName, string lastName, string gender, string contactNumber, string address, string email, string picturePath, int positionID, int shiftID, int rateID)
        {
            int employeeID = 0;

            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("INSERT INTO TBL_Employees (FirstName, MiddleName, LastName, Gender, ContactNumber, Address, Email, PicturePath, HireDate, IsDeleted) VALUES (@firstName, @middleName, @lastName, @gender, @contactNumber, @address, @email, @picturePath, GETDATE(), 'No'); SELECT SCOPE_IDENTITY();", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@firstName", firstName);
                    cmd.Parameters.AddWithValue("@middleName", middleName);
                    cmd.Parameters.AddWithValue("@lastName", lastName);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@contactNumber", contactNumber);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@picturePath", picturePath);

                    employeeID = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmdRate = new SqlCommand("INSERT INTO TBL_EmployeeRates (EmployeeID, RateID) VALUES (@employeeID, @rateID);", sqlConnection))
                {
                    cmdRate.Parameters.AddWithValue("@employeeID", employeeID);
                    cmdRate.Parameters.AddWithValue("@rateID", rateID);
                    cmdRate.ExecuteNonQuery();
                }

                using (SqlCommand cmdSchedule = new SqlCommand("INSERT INTO TBL_EmployeeShifts(EmployeeID, ShiftID) VALUES (@employeeID, @shiftID);", sqlConnection))
                {
                    cmdSchedule.Parameters.AddWithValue("@employeeID", employeeID);
                    cmdSchedule.Parameters.AddWithValue("@shiftID", shiftID);
                    cmdSchedule.ExecuteNonQuery();
                }

                using (SqlCommand cmdSchedule = new SqlCommand("INSERT INTO TBL_EmployeePositions(EmployeeID, PositionID) VALUES (@employeeID, @positionID);", sqlConnection))
                {
                    cmdSchedule.Parameters.AddWithValue("@employeeID", employeeID);
                    cmdSchedule.Parameters.AddWithValue("@positionID", positionID);
                    cmdSchedule.ExecuteNonQuery();
                }
            }

            return employeeID;
        }

        public void ReadEmployee(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT e.EmployeeID, FirstName, MiddleName, LastName, Gender, ContactNumber, Address, Email, HireDate, PicturePath, QRCodeData, sh.ShiftID, er.RateID, ep.PositionID
                    FROM TBL_Employees e 
                    FULL JOIN TBL_EmployeeQRCodes qr ON e.EmployeeID = qr.employeeID 
                    INNER JOIN TBL_EmployeeShifts s ON e.EmployeeID = s.EmployeeID 
                    INNER JOIN TBL_Shifts sh ON s.ShiftID = sh.ShiftID 
                    INNER JOIN TBL_EmployeeRates er ON er.EmployeeID = s.EmployeeID 
                    INNER JOIN TBL_Rates r ON r.RateID = er.RateID
                    INNER JOIN TBL_EmployeePositions ep ON ep.EmployeeID = e.EmployeeID
                    INNER JOIN TBL_Positions p ON p.PositionID = ep.PositionID
                    WHERE e.EmployeeID = @employeeID;", sqlConnection))
                {
                    sqlConnection.Open();
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            EmployeeEntity.EmployeeID = employeeID;
                            EmployeeEntity.FirstName = reader["FirstName"].ToString();
                            EmployeeEntity.MiddleName = reader["MiddleName"].ToString();
                            EmployeeEntity.LastName = reader["LastName"].ToString();
                            EmployeeEntity.Gender = reader["Gender"].ToString();
                            EmployeeEntity.ContactNumber = reader["ContactNumber"].ToString();
                            EmployeeEntity.Address = reader["Address"].ToString();
                            EmployeeEntity.Email = reader["Email"].ToString();
                            EmployeeEntity.HireDate = Convert.ToDateTime(reader["HireDate"]);
                            EmployeeEntity.PicturePath = reader["PicturePath"].ToString();
                            EmployeeEntity.QRCodeData = reader["QRCodeData"].ToString();
                            EmployeeEntity.ShiftID = Convert.ToInt32(reader["ShiftID"]);
                            EmployeeEntity.RateID = Convert.ToInt32(reader["RateID"]);
                            EmployeeEntity.PositionID = Convert.ToInt32(reader["PositionID"]);
                        }
                    }
                }
            }
        }

        public void UpdateEmployee(int employeeID, string firstName, string middleName, string lastName, string gender, string contactNumber, string address, string email, int positionID, int shiftID, int rateID, string relativePath)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_Employees SET FirstName = @firstName, MiddleName = @middleName, LastName = @LastName, Gender = @gender, ContactNumber = @contactNumber, Address = @address, Email = @email, PicturePath = @picturePath WHERE EmployeeID = @employeeID", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@firstName", firstName);
                    cmd.Parameters.AddWithValue("@middleName", middleName);
                    cmd.Parameters.AddWithValue("@lastName", lastName);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@contactNumber", contactNumber);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@picturePath", relativePath);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_EmployeeShifts SET ShiftID = @shiftID WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@shiftID", shiftID);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_EmployeeRates SET RateID = @rateID WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@rateID", rateID);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_EmployeePositions SET PositionID = @positionID WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@positionID", positionID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteEmployee(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(
                "UPDATE TBL_Employees SET IsDeleted = 'Yes' WHERE EmployeeID = @employeeID", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM TBL_EmployeeShifts WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM TBL_EmployeeRates WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM TBL_EmployeePositions WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM TBL_EmployeeQRCodes WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool GetEmployeeData(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(
                "SELECT FirstName, LastName FROM TBL_Employees WHERE IsDeleted = 'No' AND EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            EmployeeEntity.FirstName = reader["FirstName"].ToString();
                            EmployeeEntity.LastName = reader["LastName"].ToString();
                            return true;
                        }

                        return false;
                    }
                }
            }
        }

        public DataTable GetEmployees()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT e.EmployeeID, FirstName, LastName, p.Description, HourlyRate 
                    FROM TBL_Employees e 
                    INNER JOIN TBL_EmployeeRates er ON e.EmployeeID = er.EmployeeID 
                    INNER JOIN TBL_Rates r ON er.RateID = r.RateID 
                    INNER JOIN TBL_EmployeePositions ep ON ep.EmployeeID = e.EmployeeID
                    INNER JOIN TBL_Positions p ON p.PositionID = ep.PositionID
                    WHERE IsDeleted = 'No';", sqlConnection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        return dataTable;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public void GetEmployeeShifts(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT RequiredTimeIn, RequiredTimeOut FROM TBL_Shifts es INNER JOIN TBL_EmployeeShifts esch ON es.ShiftID = esch.ShiftID INNER JOIN TBL_Employees e ON e.EmployeeID = esch.EmployeeID WHERE IsDeleted = 'No' AND e.EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            EmployeeEntity.EmployeeTimeIn = Convert.ToDateTime(reader["RequiredTimeIn"]);
                            EmployeeEntity.EmployeeTimeOut = Convert.ToDateTime(reader["RequiredTimeOut"]);
                        }
                    }
                }
            }
        }

        public double GetEmployeeRate(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT HourlyRate FROM TBL_Rates r INNER JOIN TBL_EmployeeRates er ON r.RateID = er.RateID WHERE EmployeeID = employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    return Convert.ToDouble(cmd.ExecuteScalar());
                }
            }
        }

        public DataTable SearchEmployees(string searchText)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT e.EmployeeID, FirstName, LastName, HourlyRate FROM TBL_Employees e FULL JOIN TBL_EmployeeRates er ON e.EmployeeID = er.EmployeeID FULL JOIN TBL_Rates r ON er.RateID = r.RateID WHERE e.IsDeleted = 'No' AND (FirstName LIKE '%' + @search + '%' OR LastName LIKE '%' + @search + '%')", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@search", searchText);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable GetPositions()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT PositionID, Description FROM TBL_Positions;", sqlConnection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        return dataTable;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }
    }
}
    

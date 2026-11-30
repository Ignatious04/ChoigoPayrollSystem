using ChoigoPayrollSystem.Attendance;
using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Data_Access_Layer;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ChoigoPayrollSystem.Classes
{
    public class AttendanceRepository
    {
        private readonly DatabaseConnection _dbConnection;
        private readonly EmployeeRepository _employeeRepository;

        public AttendanceRepository()
        {
            _dbConnection = new DatabaseConnection();
            _employeeRepository = new EmployeeRepository();
        }

        public void CreateAttendance(int employeeID, DateTime scanDate, DateTime timeIn, DateTime timeOut, double hoursWorked, double minutesLate, double overtimeHours, bool isAbsent)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("INSERT INTO TBL_Attendance (EmployeeID, ScanDate, TimeIn, TimeOut, HoursWorked, MinutesLate, OvertimeHours, Status, Remarks, DayType) VALUES (@employeeID, @scanDate, @timeIn, @timeOut, @hoursWorked, @minutesLate, @overtimeHours, @status, @remarks, 'Normal');", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@scanDate", scanDate);

                    if (isAbsent)
                    {
                        cmd.Parameters.AddWithValue("@timeIn", DBNull.Value);
                        cmd.Parameters.AddWithValue("@timeOut", DBNull.Value);
                        cmd.Parameters.AddWithValue("@hoursWorked", hoursWorked);
                        cmd.Parameters.AddWithValue("@minutesLate", minutesLate);
                        cmd.Parameters.AddWithValue("@overtimeHours", overtimeHours);
                        cmd.Parameters.AddWithValue("@status", "Absent");
                        cmd.Parameters.AddWithValue("@remarks", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@timeIn", timeIn);
                        cmd.Parameters.AddWithValue("@timeOut", timeOut);
                        cmd.Parameters.AddWithValue("@hoursWorked", hoursWorked);
                        cmd.Parameters.AddWithValue("@minutesLate", minutesLate);
                        cmd.Parameters.AddWithValue("@overtimeHours", overtimeHours);
                        cmd.Parameters.AddWithValue("@status", "Present");

                        if (minutesLate > 0)
                        {
                            cmd.Parameters.AddWithValue("@remarks", "Late");
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@remarks", "On Time");
                        }
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ReadAttendance(int attendanceID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT e.EmployeeID, LastName, FirstName, ScanDate, HoursWorked, TimeIn, TimeOut, OvertimeHours FROM TBL_Attendance a FULL JOIN TBL_Employees e ON a.EmployeeID = e.EmployeeID WHERE AttendanceID = @attendanceID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@attendanceID", attendanceID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            AttendanceEntity.AttendanceID = attendanceID;
                            EmployeeEntity.EmployeeID = Convert.ToInt32(reader["EmployeeID"]);
                            EmployeeEntity.LastName = reader["LastName"].ToString();
                            EmployeeEntity.FirstName = reader["FirstName"].ToString();
                            AttendanceEntity.ScanDate = DateTime.Parse(reader["ScanDate"].ToString());
                            AttendanceEntity.HoursWorked = Convert.ToDouble(reader["HoursWorked"]);

                            if (reader["TimeIn"] == DBNull.Value)
                            {
                                AttendanceEntity.TimeIn = DateTime.Now;
                            }
                            else
                            {
                                AttendanceEntity.TimeIn = Convert.ToDateTime(reader["TimeIn"]);
                            }
                            

                            if (reader["TimeOut"] == DBNull.Value)
                            {
                                AttendanceEntity.TimeOut = DateTime.Now;
                            }
                            else
                            {
                                AttendanceEntity.TimeOut = Convert.ToDateTime(reader["TimeOut"]);
                            }

                            AttendanceEntity.OvertimeHours = Convert.ToDouble(reader["OvertimeHours"]);
                        }
                    }
                }
            }
        }

        public void UpdateAttendance(int attendanceID, DateTime timeIn, DateTime timeOut, double hoursWorked, double minutesLate, double overtimeHours, bool isAbsent)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_Attendance SET TimeIn = @timeIn, TimeOut = @timeOut, HoursWorked = @hoursWorked, MinutesLate = @minutesLate, OvertimeHours = @overtimeHours, Remarks = @remarks, Status = @status WHERE AttendanceID = @attendanceID", sqlConnection))
                {
                    if (isAbsent)
                    {
                        cmd.Parameters.AddWithValue("@attendanceID", attendanceID);
                        cmd.Parameters.AddWithValue("@timeIn", DBNull.Value);
                        cmd.Parameters.AddWithValue("@timeOut", DBNull.Value);
                        cmd.Parameters.AddWithValue("@hoursWorked", 0);
                        cmd.Parameters.AddWithValue("@minutesLate", 0);
                        cmd.Parameters.AddWithValue("@overtimeHours", 0);
                        cmd.Parameters.AddWithValue("@status", "Absent");
                        cmd.Parameters.AddWithValue("@remarks", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@attendanceID", attendanceID);
                        cmd.Parameters.AddWithValue("@timeIn", timeIn);
                        cmd.Parameters.AddWithValue("@timeOut", timeOut);
                        cmd.Parameters.AddWithValue("@hoursWorked", hoursWorked);
                        cmd.Parameters.AddWithValue("@minutesLate", minutesLate);
                        cmd.Parameters.AddWithValue("@overtimeHours", overtimeHours);
                        cmd.Parameters.AddWithValue("@status", "Present");

                        if (minutesLate > 0)
                        {
                            cmd.Parameters.AddWithValue("@remarks", "Late");
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@remarks", "On Time");
                        }
                    }

                    cmd.ExecuteNonQuery();
                }
            }

        }

        public void DeleteAttendance(int attendanceID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM TBL_Attendance WHERE AttendanceID = @attendanceID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@attendanceID", attendanceID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetAllAttendance()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT AttendanceID, LastName, FirstName, ScanDate, FORMAT(TimeIn, 'hh:mm tt') AS TimeIn, FORMAT(TimeOut, 'hh:mm tt') AS TimeOut, MinutesLate, HoursWorked, OvertimeHours, Status, Remarks, DayType FROM TBL_Attendance a INNER JOIN TBL_Employees e ON a.EmployeeID = e.EmployeeID WHERE IsDeleted = 'No';", sqlConnection))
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

        public void RecordTimeInAttendance(int employeeID, double minutesLate)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("INSERT INTO TBL_Attendance (EmployeeID, ScanDate, TimeIn, TimeOut, MinutesLate, HoursWorked, OvertimeHours, Status, Remarks, DayType) VALUES (@employeeID, GETDATE(), GETDATE(), @timeOut, @minutesLate, @hoursWorked, @overtimeHours, 'Present', @remarks, 'Normal')", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@timeOut", DBNull.Value);
                    
                    cmd.Parameters.AddWithValue("@minutesLate", minutesLate);
                    cmd.Parameters.AddWithValue("@hoursWorked", 0);
                    cmd.Parameters.AddWithValue("@overtimeHours", 0);

                    if (minutesLate > 0)
                    {
                        cmd.Parameters.AddWithValue("@remarks", "Late");
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@remarks", "On Time");
                    }
                    
                    cmd.ExecuteNonQuery();
                }
            }

            RetrieveLatestAttendance("Time In");
        }

        public void RecordTimeOutAttendance(int employeeID, double overtimeHours)
        {
            int attendanceID = 0;

            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT AttendanceID FROM TBL_Attendance WHERE EmployeeID = @employeeID AND ScanDate = FORMAT(GETDATE(), 'yyyy-MM-dd');", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    attendanceID = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_Attendance SET TimeOut = GETDATE(), HoursWorked = (SELECT DATEDIFF(MINUTE, CONVERT(TIME(0), TimeIn), CONVERT(TIME(0), GETDATE()))) / 60, OvertimeHours = @overtimeHours WHERE AttendanceID = @attendanceID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@attendanceID", attendanceID);
                    cmd.Parameters.AddWithValue("@overtimeHours", overtimeHours);
                    cmd.ExecuteNonQuery();
                }
            }

            RetrieveLatestAttendance("Time Out");
        }

        public void RetrieveLatestAttendance(string scanType)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                if (scanType.Equals("Time In"))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 FirstName, MiddleName, LastName, PicturePath, TimeIn, MinutesLate, ScanDate, a.Remarks FROM TBL_Employees e INNER JOIN TBL_Attendance a ON e.EmployeeID = a.EmployeeID ORDER BY AttendanceID DESC;", sqlConnection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                AttendanceEntity.ScanType = scanType;
                                AttendanceEntity.TimeIn = (DateTime)reader["TimeIn"]; ;
                                AttendanceEntity.MinutesLate = Convert.ToDouble(reader["MinutesLate"]);
                                AttendanceEntity.PicturePath = reader["PicturePath"].ToString();
                                AttendanceEntity.EmployeeName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                                AttendanceEntity.ScanDate = (DateTime)reader["ScanDate"];
                                AttendanceEntity.Remarks = reader["Remarks"].ToString();
                            }
                        }
                    }
                }
                else if (scanType.Equals("Time Out"))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 FirstName, MiddleName, LastName, PicturePath, TimeOut, OvertimeHours, ScanDate FROM TBL_Employees e INNER JOIN TBL_Attendance a ON e.EmployeeID = a.EmployeeID ORDER BY AttendanceID DESC;", sqlConnection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                AttendanceEntity.ScanType = scanType;
                                AttendanceEntity.TimeOut = (DateTime)reader["TimeOut"]; ;
                                AttendanceEntity.OvertimeHours = Convert.ToDouble(reader["OvertimeHours"]);
                                AttendanceEntity.PicturePath = reader["PicturePath"].ToString();
                                AttendanceEntity.EmployeeName = reader["FirstName"].ToString() + " " + reader["MiddleName"].ToString() + " " + reader["LastName"].ToString();
                                AttendanceEntity.ScanDate = (DateTime)reader["ScanDate"]; ;
                            }
                        }
                    }
                }
            }
        }

        public bool CheckTimeIn(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TBL_Attendance WHERE ScanDate = FORMAT(GETDATE(), 'yyyy-MM-dd') AND TimeIn IS NOT NULL AND TimeOut IS NULL AND EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }

        public bool CheckTimeLog(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TBL_Attendance WHERE ScanDate = FORMAT(GETDATE(), 'yyyy-MM-dd') AND TimeIn IS NOT NULL AND TimeOut IS NOT NULL AND EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }

        public bool CheckExistingTimeLog(int employeeID, DateTime scanDate)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TBL_Attendance WHERE ScanDate = @scanDate AND TimeIn IS NOT NULL AND EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);
                    cmd.Parameters.AddWithValue("@scanDate", scanDate);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }

        public DataTable GetAttendance(DateTime fromDate, DateTime toDate)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT AttendanceID, LastName, FirstName, ScanDate, FORMAT(TimeIn, 'hh:mm tt') AS TimeIn, FORMAT(TimeOut, 'hh:mm tt') AS TimeOut, MinutesLate, HoursWorked, OvertimeHours, a.Status, Remarks, DayType FROM TBL_Attendance a INNER JOIN TBL_Employees e ON a.EmployeeID = e.EmployeeID WHERE ScanDate BETWEEN @FromDate AND @ToDate AND isDeleted = 'No';", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Date);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable SearchAttendance(string searchText)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT a.AttendanceID, e.LastName, e.FirstName, a.ScanDate, FORMAT(a.TimeIn, 'hh:mm tt') AS TimeIn, FORMAT(a.TimeOut, 'hh:mm tt') AS TimeOut, a.MinutesLate, a.HoursWorked, a.OvertimeHours, a.Status FROM TBL_Attendance a FULL JOIN TBL_Employees e ON a.EmployeeID = e.EmployeeID WHERE e.IsDeleted = 'No' AND (e.FirstName LIKE '%' + @Search + '%' OR e.LastName LIKE '%' + @Search + '%')",
                    sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Search", searchText);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DateTime GetTime()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT GETDATE();", sqlConnection))
                {
                    return Convert.ToDateTime(cmd.ExecuteScalar());
                }
            }
        }

        public DataTable GetAttendanceSummaryByID(int employeeID, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT ScanDate, FORMAT(TimeIn, 'hh:mm tt') AS TimeIn, FORMAT(TimeOut, 'hh:mm tt') AS TimeOut, MinutesLate, HoursWorked, OvertimeHours, Status, Remarks, DayType
                    FROM TBL_Attendance
                    WHERE EmployeeID = @employeeID
                    AND ScanDate BETWEEN @startDate AND @endDate
                    GROUP BY EmployeeID, ScanDate, TimeIn, TimeOut, MinutesLate, HoursWorked, OvertimeHours, Status, Remarks, DayType;", sqlConnection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.SelectCommand.Parameters.AddWithValue("@employeeID", employeeID);
                    adapter.SelectCommand.Parameters.AddWithValue("@startDate", startDate);
                    adapter.SelectCommand.Parameters.AddWithValue("@endDate", endDate);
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

        public void UpdateDayType(DateTime date, string dayType)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_Attendance SET DayType = @dayType WHERE ScanDate = @date", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@dayType", dayType);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool CheckEmployeeID(int employeeID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT EmployeeID FROM TBL_Employees WHERE EmployeeID = @employeeID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", employeeID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }
    }
}

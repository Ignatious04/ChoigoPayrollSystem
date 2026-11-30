using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Data_Access_Layer
{
    public class PayrollRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public PayrollRepository()
        {
            _dbConnection = new DatabaseConnection();
        }

        public void CreatePayroll(PayrollEntity payrollEntity)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO TBL_Payroll (EmployeeID, PayrollPeriodID, TotalRegularHours, TotalOvertimeHours, GrossPay, TotalOvertimePay, SSS, PhilHealth, PagIBIG, TotalLateDeductions, TotalDeductions, NetPay)
                    VALUES (@employeeID, @payrollPeriodID, @totalRegularHours, @totalOvertimeHours, @grossPay, @totalOvertimePay, @sss, @philHealth, @pagIBIG, @totalLateDeductions, @totalDeductions, @netPay);", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", payrollEntity.EmployeeID);
                    cmd.Parameters.AddWithValue("@payrollPeriodID", payrollEntity.PayrollPeriodID);
                    cmd.Parameters.AddWithValue("@totalRegularHours", payrollEntity.TotalRegularHours);
                    cmd.Parameters.AddWithValue("@totalOvertimeHours", payrollEntity.TotalOvertimeHours);
                    cmd.Parameters.AddWithValue("@grossPay", payrollEntity.GrossPay);
                    cmd.Parameters.AddWithValue("@totalOvertimePay", payrollEntity.TotalOvertimePay);
                    cmd.Parameters.AddWithValue("@sss", payrollEntity.SSS);
                    cmd.Parameters.AddWithValue("@philHealth", payrollEntity.PhilHealth);
                    cmd.Parameters.AddWithValue("@pagIBIG", payrollEntity.PagIBIG);
                    cmd.Parameters.AddWithValue("@totalLateDeductions", payrollEntity.TotalLateDeductions);
                    cmd.Parameters.AddWithValue("@totalDeductions", payrollEntity.TotalDeductions);
                    cmd.Parameters.AddWithValue("@netPay", payrollEntity.NetPay);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public PayslipEntity GetPayslipData(int payrollID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT e.EmployeeID, pp.PayrollPeriodID,
                    (FirstName + ' ' + LastName) AS EmployeeName, p.Description, StartDate, EndDate, PayDate, HourlyRate,
                    TotalRegularHours, TotalOvertimeHours, GrossPay, TotalOvertimePay, SSS, PhilHealth, PagIBIG, TotalLateDeductions, TotalDeductions, NetPay
                    FROM TBL_Payroll pr
                    INNER JOIN TBL_Employees e ON e.EmployeeID = pr.EmployeeID
                    INNER JOIN TBL_PayrollPeriods pp ON pp.PayrollPeriodID = pr.PayrollPeriodID
                    INNER JOIN TBL_EmployeeRates er ON er.EmployeeID = e.EmployeeID
                    INNER JOIN TBL_Rates r ON r.RateID = er.RateID
                    INNER JOIN TBL_EmployeePositions ep ON ep.EmployeeID = e.EmployeeID
                    INNER JOIN TBL_Positions p ON p.PositionID = ep.PositionID
                    WHERE PayrollID = @payrollID;", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@payrollID", payrollID);
                    
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            return new PayslipEntity
                            {
                                EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                                PayrollPeriodID = Convert.ToInt32(reader["PayrollPeriodID"]),
                                EmployeeName = reader["EmployeeName"].ToString(),
                                Position = reader["Description"].ToString(),
                                StartDate = Convert.ToDateTime(reader["StartDate"]),
                                EndDate = Convert.ToDateTime(reader["EndDate"]),
                                PayDate = Convert.ToDateTime(reader["PayDate"]),
                                HourlyRate = Convert.ToDouble(reader["HourlyRate"]),
                                TotalRegularHours = Convert.ToDouble(reader["TotalRegularHours"]),
                                TotalOvertimeHours = Convert.ToDouble(reader["TotalOvertimeHours"]),
                                GrossPay = Convert.ToDouble(reader["GrossPay"]),
                                TotalOvertimePay = Convert.ToDouble(reader["TotalOvertimePay"]),
                                SSS = Convert.ToDouble(reader["SSS"]),
                                PhilHealth = Convert.ToDouble(reader["PhilHealth"]),
                                PagIBIG = Convert.ToDouble(reader["PagIBIG"]),
                                TotalLateDeductions = Convert.ToDouble(reader["TotalLateDeductions"]),
                                TotalDeductions = Convert.ToDouble(reader["TotalDeductions"]),
                                NetPay = Convert.ToDouble(reader["NetPay"])
                            };
                        }

                        return null;
                    }
                }
            }
        }

        public DataTable GetPayroll(int payrollPeriodID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(@"SELECT PayrollID, EmployeeID, PayrollPeriodID, TotalRegularHours, TotalOvertimeHours, GrossPay, TotalOvertimePay, SSS, PhilHealth, PagIBIG, TotalLateDeductions, TotalDeductions, NetPay FROM TBL_Payroll WHERE PayrollPeriodID = @payrollPeriodID", sqlConnection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@payrollPeriodID", payrollPeriodID);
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

        public DataTable GetTemporaryPayroll(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT e.EmployeeID, FirstName + ' ' + LastName AS EmployeeName, HourlyRate, SUM(HoursWorked) AS TotalRegularHours, SUM(OvertimeHours) AS TotalOvertimeHours, COUNT(CASE WHEN a.Status = 'Present' THEN 1 END) AS DaysPresent, COUNT(CASE WHEN a.Status = 'Absent' THEN 1 END) AS Absences, SUM(MinutesLate) AS TotalMinutesLate 
                    FROM TBL_Attendance a 
                    INNER JOIN TBL_Employees e ON e.EmployeeID = a.EmployeeID 
                    INNER JOIN TBL_EmployeeRates er ON e.EmployeeID = er.EmployeeID 
                    INNER JOIN TBL_Rates r ON er.RateID = r.RateID
                    WHERE ScanDate BETWEEN @startDate AND @endDate
                    AND isDeleted = 'No'
                    GROUP BY e.EmployeeID, FirstName, LastName, HourlyRate;", sqlConnection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@startDate", startDate);
                    adapter.SelectCommand.Parameters.AddWithValue("@endDate", endDate);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        return dataTable;
                    }
                    else
                    {
                        return dataTable;
                    }
                }
            }
        }
    }
}

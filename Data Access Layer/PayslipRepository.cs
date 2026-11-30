using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Data_Access_Layer
{
    public class PayslipRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public PayslipRepository()
        {
            _dbConnection = new DatabaseConnection();
        }

        public void CreatePayslips(PayslipEntity payslipEntity, string filePath)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO TBL_EmployeePayslips (EmployeeID, PayrollPeriodID, FilePath)
                    VALUES (@employeeID, @payrollPeriodID, @filePath);", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@employeeID", payslipEntity.EmployeeID);
                    cmd.Parameters.AddWithValue("@payrollPeriodID", payslipEntity.PayrollPeriodID);
                    cmd.Parameters.AddWithValue("@filePath", filePath);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ReadPayslips(int payrollPeriodID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT EmployeeID, (FORMAT(StartDate, 'MM-dd-yy') + ' to ' + FORMAT(EndDate,  'MM-dd-yy')) AS Period, FilePath
                    FROM TBL_EmployeePayslips ep
                    INNER JOIN TBL_PayrollPeriods p ON p.PayrollPeriodID = ep.PayrollPeriodID
                    WHERE ep.PayrollPeriodID = @payrollPeriodID;", sqlConnection))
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
    }
}

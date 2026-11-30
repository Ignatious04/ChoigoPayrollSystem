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
    public class PayrollPeriodRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public PayrollPeriodRepository()
        {
            _dbConnection = new DatabaseConnection();
        }

        public void CreatePayrollPeriods(PayrollPeriodEntity payrollPeriodEntity)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("INSERT INTO TBL_PayrollPeriods (StartDate, EndDate, PayDate, Status) VALUES (@startDate, @endDate, @payDate, @status);", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@startDate", payrollPeriodEntity.StartDate);
                    cmd.Parameters.AddWithValue("@endDate", payrollPeriodEntity.EndDate);
                    cmd.Parameters.AddWithValue("@payDate", payrollPeriodEntity.PayDate);
                    cmd.Parameters.AddWithValue("@status", "Not Finalized");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ReadPayrollPeriods()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT PayrollPeriodID, (FORMAT(StartDate, 'MM-dd-yyyy')) AS StartDate, (FORMAT(EndDate, 'MM-dd-yyyy')) AS EndDate, PayDate, Status, DateProcessed FROM TBL_PayrollPeriods;", sqlConnection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
            }
        }

        public void UpdatePayrollPeriod(int payrollPeriodID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_PayrollPeriods SET Status = 'Locked', DateProcessed = GETDATE() WHERE PayrollPeriodID = @payrollPeriodID", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@payrollPeriodID", payrollPeriodID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public PayrollPeriodEntity GetPayrollDataByID(int payrollPeriodID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT StartDate, EndDate, PayDate, Status FROM TBL_PayrollPeriods WHERE PayrollPeriodID = @payrollPeriodID", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@payrollPeriodID", payrollPeriodID);
                    
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new PayrollPeriodEntity
                            {
                                StartDate = Convert.ToDateTime(reader["StartDate"]),
                                EndDate = Convert.ToDateTime(reader["EndDate"]),
                                PayDate = Convert.ToDateTime(reader["PayDate"]),
                                Status = reader["Status"].ToString()
                            };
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
}

using ChoigoPayrollSystem.Attendance;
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
    public class GlobalSettingsRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public GlobalSettingsRepository() 
        {
            _dbConnection = new DatabaseConnection();
        }

        public DataTable GetRates()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT RateID, Description, HourlyRate FROM TBL_Rates;", sqlConnection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
            }
        }

        public void GetSettings()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT SSS, PhilHealth, PagIBIG, OvertimeRate, LateDeductionRate, LateGracePeriod FROM TBL_GlobalSettings", sqlConnection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            GlobalSettingsEntity.SSS = Convert.ToDouble(reader["SSS"]);
                            GlobalSettingsEntity.PhilHealth = Convert.ToDouble(reader["PhilHealth"]);
                            GlobalSettingsEntity.PagIBIG = Convert.ToDouble(reader["PagIBIG"]);
                            GlobalSettingsEntity.OvertimeRate = Convert.ToDouble(reader["OvertimeRate"]);
                            GlobalSettingsEntity.LateDeductionRate = Convert.ToDouble(reader["LateDeductionRate"]);
                            GlobalSettingsEntity.LateGracePeriod = Convert.ToInt32(reader["LateGracePeriod"]);
                        }
                    }
                }
            }
        }

        public DataTable GetShifts()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT ShiftID, Description, FORMAT(RequiredTimeIn, 'hh:mm tt') AS RequiredTimeIn, FORMAT(RequiredTimeOut, 'hh:mm tt') AS RequiredTimeOut FROM TBL_Shifts;", sqlConnection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
            }
        }

        public void GetTimeByShiftID(int shiftID)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT FORMAT(RequiredTimeIn, 'hh:mm tt') AS RequiredTimeIn, FORMAT(RequiredTimeOut, 'hh:mm tt') AS RequiredTimeOut FROM TBL_Shifts WHERE ShiftID = @shiftID", sqlConnection))
                {

                    cmd.Parameters.AddWithValue("@shiftID", shiftID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            GlobalSettingsEntity.RequiredTimeIn = Convert.ToDateTime(reader["RequiredTimeIn"]);
                            GlobalSettingsEntity.RequiredTimeOut = Convert.ToDateTime(reader["RequiredTimeOut"]);
                        }
                    }
                }
            }
        }

        public void UpdateSettings(int shiftID, DateTime requiredTimeIn, DateTime requiredTimeOut, int lateGracePeriod, double sss, double philHealth, double pagIBIG, double overtimeRate, double lateDeductionRate)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_Shifts SET RequiredTimeIn = @requiredTimeIn, RequiredTimeOut = @requiredTimeOut WHERE ShiftID = @shiftID;", sqlConnection))
                {

                    cmd.Parameters.AddWithValue("@shiftID", shiftID);
                    cmd.Parameters.AddWithValue("@requiredTimeIn", requiredTimeIn);
                    cmd.Parameters.AddWithValue("@requiredTimeOut", requiredTimeOut);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("UPDATE TBL_GlobalSettings SET LateGracePeriod = @lateGracePeriod, SSS = @sss, PhilHealth = @philHealth, PagIBIG = @pagIBIG, OvertimeRate = @overtimeRate, LateDeductionRate = @lateDeductionRate;", sqlConnection))
                {

                    cmd.Parameters.AddWithValue("@lateGracePeriod", lateGracePeriod);
                    cmd.Parameters.AddWithValue("@sss", sss);
                    cmd.Parameters.AddWithValue("@philHealth", philHealth);
                    cmd.Parameters.AddWithValue("@pagIBIG", pagIBIG);
                    cmd.Parameters.AddWithValue("@overtimeRate", overtimeRate);
                    cmd.Parameters.AddWithValue("@lateDeductionRate", lateDeductionRate);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

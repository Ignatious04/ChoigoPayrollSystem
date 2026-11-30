using ChoigoPayrollSystem.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Data_Access_Layer
{
    public class HolidayRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public HolidayRepository() 
        {
            _dbConnection = new DatabaseConnection();
        }

        public DataTable GetHolidays()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(@"SELECT HolidayID, Type FROM TBL_Holidays;", sqlConnection))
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

        public double GetHolidayMultiplier(string dayType)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_dbConnection.getConnectionString()))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = new SqlCommand(@"SELECT Multiplier FROM TBL_Holidays WHERE Type = @dayType", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@dayType", dayType);
                    return Convert.ToDouble(cmd.ExecuteScalar());
                }
            }
        }
    }
}

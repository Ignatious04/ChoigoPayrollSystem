using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Classes
{
    public class DatabaseConnection
    {
        private string _connectionString = "Server=IGNACIO\\SQLEXPRESS;Database=DB_Choigo;Integrated Security=True;";

        public string getConnectionString()
        {
            return _connectionString;
        }
    }
}

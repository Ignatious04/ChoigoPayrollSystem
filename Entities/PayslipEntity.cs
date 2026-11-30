using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Entities
{
    public class PayslipEntity
    {
        public int EmployeeID { get; set; }

        public int PayrollPeriodID { get; set; }

        public string EmployeeName { get; set; }

        public string Position { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime PayDate { get; set; }

        public double HourlyRate { get; set; }

        public double TotalRegularHours { get; set; }

        public double TotalOvertimeHours { get; set; }

        public double GrossPay { get; set; }

        public double TotalOvertimePay { get; set; }

        public double SSS { get; set; }

        public double PhilHealth { get; set; }

        public double PagIBIG { get; set; }

        public double TotalLateDeductions { get; set; }

        public double TotalDeductions { get; set; }

        public double NetPay { get; set; }
    }
}

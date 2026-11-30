using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Attendance
{
    public static class AttendanceEntity
    {

        public static int AttendanceID { get; set; }    

        public static string ScanType { get; set; }

        public static DateTime TimeIn { get; set; }


        public static DateTime TimeOut { get; set; }

        public static double MinutesLate { get; set; }

        public static double HoursWorked { get; set; }

        public static double OvertimeHours { get; set; }

        public static string PicturePath { get; set; }

        public static string EmployeeName { get; set; }

        public static DateTime ScanDate { get; set; }

        public static string Remarks { get; set; }
    }
}

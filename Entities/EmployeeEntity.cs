using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Classes
{
    public static class EmployeeEntity
    {
        public static int EmployeeID { get; set; }
        public static string FirstName { get; set; }
        public static string MiddleName { get; set; }
        public static string LastName { get; set; }
        public static string Gender { get; set; }
        public static string ContactNumber { get; set; }
        public static string Address { get; set; }
        public static string Email { get; set; }
        public static DateTime HireDate { get; set; }
        public static string PicturePath { get; set; }
        public static string QRCodeData { get; set; }
        public static int ShiftID { get; set; }
        public static int RateID { get; set; }
        public static int PositionID { get; set; }
        public static DateTime EmployeeTimeIn { get; set; }
        public static DateTime EmployeeTimeOut { get; set; }
    }
}

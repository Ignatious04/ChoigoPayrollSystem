using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Entities
{
    public static class GlobalSettingsEntity
    {
        public static int ShiftID { get; set; }

        public static DateTime RequiredTimeIn {  get; set; }

        public static DateTime RequiredTimeOut { get; set; }

        public static double SSS { get; set; }

        public static double PhilHealth { get; set; }

        public static double PagIBIG { get; set; }

        public static double OvertimeRate { get; set; }

        public static double LateDeductionRate { get; set; }

        public static int LateGracePeriod { get; set; }
    }
}

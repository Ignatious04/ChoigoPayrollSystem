using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Entities
{
    public class PayrollPeriodEntity
    {
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime PayDate { get; set; }

        public string Status { get; set; }

        public string DateProcessed { get; set; }
    }
}

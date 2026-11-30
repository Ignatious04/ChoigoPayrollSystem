using ChoigoPayrollSystem.Data_Access_Layer;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Classes
{
    public class GlobalSettingsService
    {
        private readonly PayrollPeriodRepository _payrollPeriodRepository;
        private readonly GlobalSettingsRepository _globalSettingsRepository;
        private readonly AdminRepository _adminRepository;

        public GlobalSettingsService()
        {
            _payrollPeriodRepository = new PayrollPeriodRepository();
            _globalSettingsRepository = new GlobalSettingsRepository();
            _adminRepository = new AdminRepository();
        }

        public void GeneratePayrollPeriods(DateTime start, DateTime end)
        {
            // Find the first Monday after or on the start date
            DateTime current = start;
            
            while (current.DayOfWeek != DayOfWeek.Monday)
            {
                current = current.AddDays(1);
            }
               
            int weekNumber = 1;

            while (current <= end)
            {
                DateTime weekStart = current;
                DateTime weekEnd = current.AddDays(6); // Sunday

                if (weekEnd > end)
                {
                    weekEnd = end;
                }

                PayrollPeriodEntity payrollPeriodEntity = new PayrollPeriodEntity
                {
                    StartDate = weekStart,
                    EndDate = weekEnd,
                    PayDate = weekEnd.AddDays(5) // pay every Friday after the week ends
                };

                _payrollPeriodRepository.CreatePayrollPeriods(payrollPeriodEntity);
                weekNumber++;
                current = current.AddDays(7); // move to next Monday
            }
        }

        public void LoadSettings()
        {
            _globalSettingsRepository.GetSettings();
        }

        public void SaveSettings(int shiftID, DateTime requiredTimeIn, DateTime requiredTimeOut, int lateGracePeriod, double sss, double philHealth, double pagIBIG, double overtimeRate, double lateDeductionRate)
        {
            _globalSettingsRepository.UpdateSettings(shiftID, requiredTimeIn, requiredTimeOut, lateGracePeriod, sss, philHealth, pagIBIG, overtimeRate, lateDeductionRate);
        }

        public DataTable LoadPayrollPeriods()
        {
            return _payrollPeriodRepository.ReadPayrollPeriods();
        }

        public DataTable LoadShifts()
        {
            DataTable dataTable = _globalSettingsRepository.GetShifts();

            foreach (DataRow row in dataTable.Rows)
            {
                row["Description"] = row["Description"].ToString();
            }

            return dataTable;
        }

        public void LoadTimeByShiftID(int shiftID)
        {
            _globalSettingsRepository.GetTimeByShiftID(shiftID);
        }

        public DataTable LoadAdmins()
        {
            return _adminRepository.GetAdmins();
        }

        public void RemoveAdmin(int adminID)
        {
            _adminRepository.DeleteAdmin(adminID);
        }

    }
}

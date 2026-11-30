using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Data_Access_Layer;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace ChoigoPayrollSystem.Business_Logic_Layer
{
    public class PayrollService
    {
        private readonly PayrollRepository _payrollRepository;
        private readonly GlobalSettingsRepository _globalSettingsRepository;
        private readonly AttendanceRepository _attendanceRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly PayrollPeriodRepository _payrollPeriodRepository;
        private readonly HolidayRepository _holidayRepository;
        private double _minutesLate = 0;
        private double _overtimeHours = 0;
        private double _totalLateDeductions = 0;
        private double _totalOvertimePay = 0;
        private double _totalPayrollAmount = 0;
        private double _multiplier = 1;
        private double _hourlyRate = 0;
        private double _holidayPay = 0;

        public PayrollService()
        {
            _payrollRepository = new PayrollRepository();
            _globalSettingsRepository = new GlobalSettingsRepository();
            _attendanceRepository = new AttendanceRepository();
            _employeeRepository = new EmployeeRepository();
            _payrollPeriodRepository = new PayrollPeriodRepository();
            _holidayRepository = new HolidayRepository();
        }

        public DataTable LoadPayrollPeriods()
        {
            DataTable dataTable = _payrollPeriodRepository.ReadPayrollPeriods();

            dataTable.Columns.Add("DisplayText", typeof(string));

            foreach (DataRow row in dataTable.Rows)
            {
                row["DisplayText"] = row["StartDate"].ToString() + " to " + row["EndDate"].ToString();
            }

            return dataTable;
        }

        public PayrollPeriodEntity LoadPayrollDataByID(int payrollPeriodID)
        {
            return _payrollPeriodRepository.GetPayrollDataByID(payrollPeriodID);
        }

        public DataTable LoadEmployeeAttendanceSummary(int employeeID, int payrollPeriodID)
        {
            PayrollPeriodEntity payrollPeriodEntity = LoadPayrollDataByID(payrollPeriodID);
            return _attendanceRepository.GetAttendanceSummaryByID(employeeID, payrollPeriodEntity.StartDate, payrollPeriodEntity.EndDate);
        }

        public void LoadAttendanceSummary(int employeeID, DateTime startDate, DateTime endDate)
        {
            _totalOvertimePay = 0;
            _totalLateDeductions = 0;
            _holidayPay = 0;
            
            DataTable dataTable = _attendanceRepository.GetAttendanceSummaryByID(employeeID, startDate, endDate);
            _hourlyRate = _employeeRepository.GetEmployeeRate(employeeID);

            if (dataTable != null)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    _minutesLate = Convert.ToDouble(row["MinutesLate"]);
                    _overtimeHours += Convert.ToDouble(row["OvertimeHours"]);
                    string dayType = row["DayType"].ToString();

                    if (_minutesLate >= GlobalSettingsEntity.LateGracePeriod)
                    {
                        _totalLateDeductions += _hourlyRate * GlobalSettingsEntity.LateDeductionRate;
                    }


                    if (dayType.Equals("Normal"))
                    {
                        _multiplier = 0;
                    }
                    else
                    {
                        _multiplier = _holidayRepository.GetHolidayMultiplier(dayType);
                    }

                    _holidayPay += _hourlyRate * _multiplier;
                }   
            }
        }

        public double CalculateTotalPayrollAmount(List<PayrollEntity> temporaryPayrollList)
        {
            _totalPayrollAmount = 0;
            foreach (PayrollEntity payrollEntity in temporaryPayrollList)
            {
                _totalPayrollAmount += payrollEntity.NetPay;
            }
            return _totalPayrollAmount;
        }

        public double GetTotalPayrollAmount()
        {
            return _totalPayrollAmount;
        }

        public List<PayrollEntity> LoadTemporaryPayroll(int payrollPeriodID)
        {
            double totalRegularHours = 0;
            PayrollPeriodEntity payrollPeriodEntity = LoadPayrollDataByID(payrollPeriodID);
            DataTable dataTable = _payrollRepository.GetTemporaryPayroll(payrollPeriodEntity.StartDate, payrollPeriodEntity.EndDate);
            _globalSettingsRepository.GetSettings();
            List<PayrollEntity> temporaryPayrollList = new List<PayrollEntity>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    LoadAttendanceSummary(Convert.ToInt32(row["EmployeeID"]), payrollPeriodEntity.StartDate, payrollPeriodEntity.EndDate);

                    double hourlyRate = Convert.ToDouble(row["HourlyRate"]);
                    totalRegularHours = Convert.ToDouble(row["TotalRegularHours"]) - _overtimeHours;
                    double grossPay = (totalRegularHours * hourlyRate) + _holidayPay;

                    if (_overtimeHours > 0)
                    {
                        _totalOvertimePay += _hourlyRate * GlobalSettingsEntity.OvertimeRate * _overtimeHours;
                    }

                    double expectedMonthly = grossPay * 4.333;
                    double sss = Math.Round((17500 * GlobalSettingsEntity.SSS) / 4.333, 2);
                    double philHealth;

                    if (expectedMonthly > 10000)
                    {
                        philHealth = Math.Round((expectedMonthly * GlobalSettingsEntity.PhilHealth) / 4.333, 2);
                    }
                    else
                    {
                        philHealth = Math.Round((10000 * GlobalSettingsEntity.PhilHealth) / 4.333, 2);
                    }

                    double pagIBIG;

                    if (expectedMonthly > 10000)
                    {
                        pagIBIG = Math.Round((10000 * GlobalSettingsEntity.PagIBIG) / 4.333, 2);
                    }
                    else if (expectedMonthly > 1500 && expectedMonthly <= 10000)
                    {
                        pagIBIG = Math.Round((expectedMonthly * GlobalSettingsEntity.PagIBIG) / 4.333, 2);
                    }
                    else
                    {
                        pagIBIG = Math.Round((expectedMonthly * 0.01) / 4.333, 2);
                    }

                    double totalDeductions = sss + philHealth + pagIBIG + _totalLateDeductions;
                    double netPay = (grossPay + _totalOvertimePay) - totalDeductions;

                    temporaryPayrollList.Add(new PayrollEntity
                    {
                        EmployeeID = Convert.ToInt32(row["EmployeeID"]),
                        PayrollPeriodID = payrollPeriodID,
                        EmployeeName = row["EmployeeName"].ToString(),
                        HourlyRate = hourlyRate,
                        TotalRegularHours = totalRegularHours,
                        TotalOvertimeHours = Convert.ToDouble(row["TotalOvertimeHours"]),
                        DaysPresent = Convert.ToInt32(row["DaysPresent"]),
                        Absences = Convert.ToInt32(row["Absences"]),
                        TotalMinutesLate = Convert.ToInt32(row["TotalMinutesLate"]),
                        GrossPay = grossPay,
                        TotalOvertimePay = _totalOvertimePay,
                        SSS = sss,
                        PhilHealth = philHealth,
                        PagIBIG = pagIBIG,
                        TotalLateDeductions = _totalLateDeductions,
                        TotalDeductions = Math.Round(totalDeductions, 2),
                        NetPay = netPay
                    });
                }

                CalculateTotalPayrollAmount(temporaryPayrollList);
                return temporaryPayrollList;
            }
            else
            {
                return new List<PayrollEntity>();
            }
        }

        public void FinalizePayroll(PayrollEntity payrollEntity, int payrollPeriodID)
        {
            _payrollRepository.CreatePayroll(payrollEntity);
            _payrollPeriodRepository.UpdatePayrollPeriod(payrollPeriodID);
        }
    }
}

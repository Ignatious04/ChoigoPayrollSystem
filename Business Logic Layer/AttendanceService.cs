using ChoigoPayrollSystem.Attendance;
using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Data_Access_Layer;
using ChoigoPayrollSystem.Employee;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.Business_Logic_Layer
{
    public class AttendanceService
    {
        private readonly AttendanceRepository _attendanceRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly EmployeeQRCodeRepository _employeeQRCodeRepository;
        private readonly HolidayRepository _holidayRepository;

        public AttendanceService()
        {
            _attendanceRepository = new AttendanceRepository();
            _employeeRepository = new EmployeeRepository();
            _employeeQRCodeRepository = new EmployeeQRCodeRepository();
            _holidayRepository = new HolidayRepository();
        }

        public int ValidateQRCode(string decoded)
        {
            int employeeID = _employeeQRCodeRepository.CheckQRCode(decoded);

            if (employeeID != 0)
            {
                return employeeID;
            }

            return 0;
        }

        public bool ValidateAttendance(int employeeID)
        {
            _employeeRepository.GetEmployeeShifts(employeeID);
            if (_attendanceRepository.CheckTimeLog(employeeID))
            {
                if (_attendanceRepository.CheckTimeIn(employeeID))
                {
                    _attendanceRepository.RecordTimeInAttendance(employeeID, CalculateMinutesLate(_attendanceRepository.GetTime()));
                    return true;
                }
                else
                {
                    _attendanceRepository.RecordTimeOutAttendance(employeeID, CalculateOvertimeHours(_attendanceRepository.GetTime()));
                    return true;
                }
            }
            else
            {
                return false;
            }

        }

        public bool ValidateEmployeeID(int employeeID)
        {
            return _attendanceRepository.CheckEmployeeID(employeeID);
        }

        public DataTable LoadHolidays()
        {
            return _holidayRepository.GetHolidays();
        }

        public void SaveDayType(DateTime date, string dayType)
        {
            _attendanceRepository.UpdateDayType(date, dayType);
        }

        public DataTable LoadAttendance(DateTime timeIn, DateTime timeOut)
        {
            return _attendanceRepository.GetAttendance(timeIn, timeOut);
        }

        public DataTable LoadAllAttendance()
        {
            return _attendanceRepository.GetAllAttendance();
        }

        public void LoadAttendanceRecord(int attendanceID)
        {
            _attendanceRepository.ReadAttendance(attendanceID);
        }

        public void SaveAttendance(string task, int attendanceID, int employeeID, DateTime scanDate, DateTime timeIn, DateTime timeOut, double hoursWorked, bool isAbsent)
        {
            if (task == "Add")
            {
                if (isAbsent)
                {
                    _attendanceRepository.CreateAttendance(employeeID, scanDate, timeIn, timeOut, 0, CalculateMinutesLate(timeIn), CalculateOvertimeHours(timeOut), true);
                }
                else
                {
                    _attendanceRepository.CreateAttendance(employeeID, scanDate, timeIn, timeOut, hoursWorked, CalculateMinutesLate(timeIn), CalculateOvertimeHours(timeOut), false);
                }
            }
            else
            {
                if (isAbsent)
                {
                    _attendanceRepository.UpdateAttendance(attendanceID, timeIn, timeOut, hoursWorked, CalculateMinutesLate(timeIn), CalculateOvertimeHours(timeOut), true);
                }
                else
                {
                    _attendanceRepository.UpdateAttendance(attendanceID, timeIn, timeOut, hoursWorked, CalculateMinutesLate(timeIn), CalculateOvertimeHours(timeOut), false);
                }

            }
        }

        public double CalculateHoursWorked(DateTime timeIn, DateTime timeOut)
        {
            if (timeOut == timeIn)
            {
                return 0;
            }
            else if (timeOut < timeIn)
            {
                timeOut = timeOut.AddDays(1);
            }

            TimeSpan actualTimeIn = timeIn.TimeOfDay;
            TimeSpan requiredActualTimeIn = EmployeeEntity.EmployeeTimeIn.TimeOfDay;
            TimeSpan actualTimeOUt = timeOut.TimeOfDay;

            if (actualTimeIn < requiredActualTimeIn)
            {
                actualTimeIn = requiredActualTimeIn;
            }

            return (actualTimeOUt - actualTimeIn).TotalMinutes / 60;
        }

        public double CalculateMinutesLate(DateTime timeIn)
        {
            TimeSpan actualTimeIn = timeIn.TimeOfDay;
            TimeSpan requiredActualTimeIn = EmployeeEntity.EmployeeTimeIn.TimeOfDay;

            if (actualTimeIn > requiredActualTimeIn)
            {
                return (actualTimeIn - requiredActualTimeIn).TotalMinutes;
            }
            else
            {
                return 0;
            }
        }

        public double CalculateOvertimeHours(DateTime timeOut)
        {
            if (timeOut == EmployeeEntity.EmployeeTimeOut)
            {
                return 0;
            }
            else if (timeOut < EmployeeEntity.EmployeeTimeOut)
            {
                timeOut = timeOut.AddDays(1);
            }

            TimeSpan actualTimeOut = timeOut.TimeOfDay;
            TimeSpan requiredActualTimeOut = EmployeeEntity.EmployeeTimeOut.TimeOfDay;
            return (actualTimeOut - requiredActualTimeOut).TotalHours;
        }

        public DataTable SearchAttendance(string searchText)
        {
            return _attendanceRepository.SearchAttendance(searchText);
        }

        public void LoadEmployeeShifts(int employeeID)
        {
            _employeeRepository.GetEmployeeShifts(employeeID);
        }

        public bool LoadEmployeeData(int employeeID)
        {
            return _employeeRepository.GetEmployeeData(employeeID);
        }

        public void RemoveAttendance(int attendanceID)
        {
            _attendanceRepository.DeleteAttendance(attendanceID);
        }

        public bool ValidateTimeLog(int employeeID, DateTime scanDate)
        {
            return _attendanceRepository.CheckExistingTimeLog(employeeID, scanDate);
        }
    }
}

using ChoigoPayrollSystem.Business_Logic_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.User_Interface_Layer
{
    public partial class AttendanceSummaryForm : Form
    {
        private readonly PayrollService _payrollService;
        private int _employeeID, _payrollPeriodID;

        public AttendanceSummaryForm(int employeeID, int payrollPeriodID)
        {
            InitializeComponent();
            _payrollService = new PayrollService();
            _employeeID = employeeID;
            _payrollPeriodID = payrollPeriodID;

            dgvAttendance.AutoGenerateColumns = false;

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Scan Date",
                DataPropertyName = "ScanDate",
                Name = "ScanDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Time In",
                DataPropertyName = "TimeIn",
                Name = "TimeIn",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Time Out",
                DataPropertyName = "TimeOut",
                Name = "TimeOut",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Minutes Late",
                DataPropertyName = "MinutesLate",
                Name = "MinutesLate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Hours Worked",
                DataPropertyName = "HoursWorked",
                Name = "HoursWorked",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Overtime Hours",
                DataPropertyName = "OvertimeHours",
                Name = "OvertimeHours",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                DataPropertyName = "Status",
                Name = "Status",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Remarks",
                DataPropertyName = "Remarks",
                Name = "Remarks",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Day Type",
                DataPropertyName = "DayType",
                Name = "DayType",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void AttendanceSummaryForm_Load(object sender, EventArgs e)
        {
            dgvAttendance.DataSource = _payrollService.LoadEmployeeAttendanceSummary(_employeeID, _payrollPeriodID);
        }
    }
}

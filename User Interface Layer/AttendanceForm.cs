using ChoigoPayrollSystem.Attendance;
using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Employee;
using ChoigoPayrollSystem.User_Interface_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem
{
    public partial class AttendanceForm : Form
    {
        private readonly AttendanceService _attendanceService;
        private string _dayType;

        public AttendanceForm()
        {
            InitializeComponent();
            LogoutValidation.SetIsSwitchingForm(false);
            _attendanceService = new AttendanceService();

            dgvAttendance.AutoGenerateColumns = false;

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Attendance ID",
                DataPropertyName = "AttendanceID",
                Name = "AttendanceID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Last Name",
                DataPropertyName = "LastName",
                Name = "LastName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "First Name",
                DataPropertyName = "FirstName",
                Name = "FirstName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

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

            dtpFrom.Value = DateTime.Now;
            dtpTo.Value = DateTime.Now.AddDays(1);
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;

            cmbHolidays.DisplayMember = "Type";
            cmbHolidays.ValueMember = "HolidayID";
            cmbHolidays.DataSource = _attendanceService.LoadHolidays();
            ReloadAttendance();

            btnAttendance.BackColor = Color.FromArgb(255, 153, 51);
            btnAttendance.ForeColor = Color.White;
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            return;
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            LogoutValidation.SetIsSwitchingForm(true);
            this.Close();
            EmployeeForm employeeForm = new EmployeeForm();
            employeeForm.Show();
        }

        private void btnPayroll_Click(object sender, EventArgs e)
        {
            LogoutValidation.SetIsSwitchingForm(true);
            this.Close();
            PayrollForm payrollForm = new PayrollForm();
            payrollForm.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            LogoutValidation.SetIsSwitchingForm(true);
            this.Close();
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.Show();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            LogoutValidation.SetIsSwitchingForm(true);
            this.Close();
            GlobalSettingsForm globalSettingsForm = new GlobalSettingsForm();
            globalSettingsForm.Show();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AttendanceRecordForm attendanceRecordForm = new AttendanceRecordForm("Add", this);
            attendanceRecordForm.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if(dgvAttendance.Rows.Count == 0)
            {
                MessageBox.Show("There are no exising records to be edited.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AttendanceRecordForm attendanceRecordForm = new AttendanceRecordForm("Update", Convert.ToInt32(dgvAttendance.CurrentRow.Cells["AttendanceID"].Value), dgvAttendance.CurrentRow.Cells["Status"].Value.ToString(), this);
            attendanceRecordForm.ShowDialog();
        }

        private void cboxShowAll_CheckedChanged(object sender, EventArgs e)
        {
            if (cboxShowAll.Checked)
            {
                dgvAttendance.DataSource = _attendanceService.LoadAllAttendance();
            }
            else
            {
                dgvAttendance.DataSource = _attendanceService.LoadAttendance(dtpFrom.Value, dtpTo.Value);
            }
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            cboxShowAll.Checked = false;
            dgvAttendance.DataSource = _attendanceService.LoadAttendance(dtpFrom.Value, dtpTo.Value);
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            cboxShowAll.Checked = false;
            dgvAttendance.DataSource = _attendanceService.LoadAttendance(dtpFrom.Value, dtpTo.Value);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                ReloadAttendance();
            }
            else
            {
                dgvAttendance.DataSource = _attendanceService.SearchAttendance(txtSearch.Text);
            }
        }

        private void rbtnNormal_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnNormal.Checked)
            {
                _dayType = "Normal";
                cmbHolidays.Enabled = false;
            }
            else
            {
                cmbHolidays.Enabled = true;
                _dayType = "Regular Holiday";
            }
        }

        private void cmbHolidays_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dayType = cmbHolidays.Text;
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.Rows.Count == 0)
            {
                MessageBox.Show("There are no records to be set.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to set " + dtpDate.Value.ToString("MM-dd-yy") + " as " + _dayType, "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _attendanceService.SaveDayType(dtpDate.Value, _dayType);
                MessageBox.Show("Day type updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadAttendance();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(dgvAttendance.Rows.Count == 0)
            {
                MessageBox.Show("There are no records to be deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this attendance record? ", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _attendanceService.RemoveAttendance(Convert.ToInt32(dgvAttendance.CurrentRow.Cells["AttendanceID"].Value));
                MessageBox.Show("Attendance deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadAttendance();
            }
        }

        public void ReloadAttendance()
        {
            rbtnNormal.Checked = true;
            dgvAttendance.DataSource = null;
            dgvAttendance.Rows.Clear();

            if (cboxShowAll.Checked)
            {
                dgvAttendance.DataSource = _attendanceService.LoadAllAttendance();
                return;
            }

            DataTable dataTable = _attendanceService.LoadAttendance(dtpFrom.Value, dtpTo.Value);

            if (dataTable.Rows.Count > 0)
            {
                dgvAttendance.DataSource = dataTable;
            }
            else
            {
                MessageBox.Show("No attendance records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            dgvAttendance.Refresh();
        }

        private void AttendanceForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!LogoutValidation.IsSwitchingForm() && e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Exiting this form will automatically log you out, proceed?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    LogoutValidation.ValidateLogout(true);
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }
    }
}

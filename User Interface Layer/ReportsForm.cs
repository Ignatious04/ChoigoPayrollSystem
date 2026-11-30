using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.User_Interface_Layer
{
    public partial class ReportsForm : Form
    {
        private readonly ReportsService _reportsService;

        public ReportsForm()
        {
            InitializeComponent();
            LogoutValidation.SetIsSwitchingForm(false);
            _reportsService = new ReportsService();

            dgvReports.AutoGenerateColumns = false;
            dgvPayslips.AutoGenerateColumns = false;

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Payroll ID",
                DataPropertyName = "PayrollID",
                Name = "PayrollID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Employee ID",
                DataPropertyName = "EmployeeID",
                Name = "EmployeeID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Payroll Period ID",
                DataPropertyName = "PayrollPeriodID",
                Name = "PayrollPeriodID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Regular Hours",
                DataPropertyName = "TotalRegularHours",
                Name = "TotalRegularHours",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Overtime Hours",
                DataPropertyName = "TotalOvertimeHours",
                Name = "TotalOvertimeHours",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Gross Pay",
                DataPropertyName = "GrossPay",
                Name = "GrossPay",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });           

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Overtime Pay",
                DataPropertyName = "TotalOvertimePay",
                Name = "TotalOvertimePay",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "SSS",
                DataPropertyName = "SSS",
                Name = "SSS",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "PhilHealth",
                DataPropertyName = "PhilHealth",
                Name = "PhilHealth",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Pag-IBIG",
                DataPropertyName = "PagIBIG",
                Name = "PagIBIG",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Late Deductions",
                DataPropertyName = "TotalLateDeductions",
                Name = "TotalLateDeductions",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Deductions",
                DataPropertyName = "TotalDeductions",
                Name = "TotalDeductions",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Net Pay",
                DataPropertyName = "NetPay",
                Name = "NetPay",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayslips.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Employee ID",
                DataPropertyName = "EmployeeID",
                Name = "EmployeeID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayslips.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Period",
                DataPropertyName = "Period",
                Name = "Period",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayslips.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "File Path",
                DataPropertyName = "FilePath",
                Name = "FilePath",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            cmbCutoffs.SelectedIndexChanged -= cmbCutoffs_SelectedIndexChanged;
            cmbCutoffs.DisplayMember = "DisplayText";
            cmbCutoffs.ValueMember = "PayrollPeriodID";
            DataTable dataTable = _reportsService.LoadPayrollPeriods();
            cmbCutoffs.DataSource = dataTable;
            

            DateTime today = DateTime.Today;

            foreach (DataRow row in dataTable.Rows)
            {
                DateTime start = Convert.ToDateTime(row["StartDate"]);
                DateTime end = Convert.ToDateTime(row["EndDate"]);

                if (today >= start && today <= end)
                {
                    cmbCutoffs.SelectedIndex = dataTable.Rows.IndexOf(row);
                    break;
                }
            }

            ReloadPayslips();
            cmbCutoffs.SelectedIndexChanged += cmbCutoffs_SelectedIndexChanged;
            btnReports.BackColor = Color.FromArgb(255, 153, 51);
            btnReports.ForeColor = Color.White;
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            LogoutValidation.SetIsSwitchingForm(true);
            this.Close();
            AttendanceForm attendanceForm = new AttendanceForm();
            attendanceForm.Show();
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
            return;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            LogoutValidation.SetIsSwitchingForm(true);
            this.Close();
            GlobalSettingsForm globalSettingsForm = new GlobalSettingsForm();
            globalSettingsForm.Show();
        }

        private void cmbCutoffs_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadPayslips();
        }

        private void btnGeneratePayslips_Click(object sender, EventArgs e)
        {
            if(dgvReports.Rows.Count == 0)
            {
                MessageBox.Show("The data needed does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure to generate payslips for this period?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dgvReports.Rows)
                {
                    _reportsService.LoadPayslipData(Convert.ToInt32(dgvReports.CurrentRow.Cells["PayrollID"].Value));
                }

                dgvPayslips.DataSource = _reportsService.LoadPayslips(Convert.ToInt32(cmbCutoffs.SelectedValue));

                MessageBox.Show("Payslips generated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvPayslips_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            _reportsService.OpenPayslip(dgvPayslips.CurrentRow.Cells["FilePath"].Value.ToString());
        }

        public void ReloadPayslips()
        {
            if (_reportsService.LoadPayroll(Convert.ToInt32(cmbCutoffs.SelectedValue)) != null)
            {
                dgvReports.DataSource = _reportsService.LoadPayroll(Convert.ToInt32(cmbCutoffs.SelectedValue));
            }
            else
            {
                MessageBox.Show("No payroll records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ReportsForm_FormClosing(object sender, FormClosingEventArgs e)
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

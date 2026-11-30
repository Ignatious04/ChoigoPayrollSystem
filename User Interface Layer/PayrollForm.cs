using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Data_Access_Layer;
using ChoigoPayrollSystem.Entities;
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
using ZXing;

namespace ChoigoPayrollSystem
{
    public partial class PayrollForm : Form
    {
        private readonly PayrollService _payrollService;

        public PayrollForm()
        {
            InitializeComponent();
            LogoutValidation.SetIsSwitchingForm(false);
            _payrollService = new PayrollService();

            dgvPayroll.AutoGenerateColumns = false;

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Employee ID",
                DataPropertyName = "EmployeeID",
                Name = "EmployeeID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Payroll Period ID",
                DataPropertyName = "PayrollPeriodID",
                Name = "PayrollPeriodID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Employee Name",
                DataPropertyName = "EmployeeName",
                Name = "EmployeeName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Hourly Rate",
                DataPropertyName = "HourlyRate",
                Name = "HourlyRate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Regular Hours",
                DataPropertyName = "TotalRegularHours",
                Name = "TotalRegularHours",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Overtime Hours",
                DataPropertyName = "TotalOvertimeHours",
                Name = "TotalOvertimeHours",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Days Present",
                DataPropertyName = "DaysPresent",
                Name = "DaysPresent",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Absences",
                DataPropertyName = "Absences",
                Name = "Absences",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Minutes Late",
                DataPropertyName = "TotalMinutesLate",
                Name = "TotalMinutesLate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Gross Pay",
                DataPropertyName = "GrossPay",
                Name = "GrossPay",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Overtime Pay",
                DataPropertyName = "TotalOvertimePay",
                Name = "TotalOvertimePay",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "SSS",
                DataPropertyName = "SSS",
                Name = "SSS",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "PhilHealth",
                DataPropertyName = "PhilHealth",
                Name = "PhilHealth",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Pag-IBIG",
                DataPropertyName = "PagIBIG",
                Name = "PagIBIG",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Late Deductions",
                DataPropertyName = "TotalLateDeductions",
                Name = "TotalLateDeductions",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Deductions",
                DataPropertyName = "TotalDeductions",
                Name = "TotalDeductions",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Net Pay",
                DataPropertyName = "NetPay",
                Name = "NetPay",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
        }

        private void PayrollForm_Load(object sender, EventArgs e)
        {
            cmbCutoffs.SelectedIndexChanged -= cmbCutoffs_SelectedIndexChanged;
            cmbCutoffs.DisplayMember = "DisplayText";
            cmbCutoffs.ValueMember = "PayrollPeriodID";
            DataTable dataTable = _payrollService.LoadPayrollPeriods();
            cmbCutoffs.DataSource = dataTable;
            cmbCutoffs.SelectedIndexChanged += cmbCutoffs_SelectedIndexChanged;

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

            btnPayroll.BackColor = Color.FromArgb(255, 153, 51);
            btnPayroll.ForeColor = Color.White;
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
            return;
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

        private void cmbCutoffs_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadPayroll();
        }

        private void dgvPayroll_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            AttendanceSummaryForm attendanceSummaryForm = new AttendanceSummaryForm(Convert.ToInt32(dgvPayroll.CurrentRow.Cells["EmployeeID"].Value), Convert.ToInt32(cmbCutoffs.SelectedValue));
            attendanceSummaryForm.ShowDialog();
        }

        private void btnFinalize_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.Rows.Count == 0)
            {
                MessageBox.Show("No payroll records to be finalized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lblStatus.Text.Equals("Locked"))
            {
                MessageBox.Show("This payroll period is already finalized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("This payroll period will be locked once finalized, proceed?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dgvPayroll.Rows)
                {
                    PayrollEntity payrollEntity = new PayrollEntity();
                    payrollEntity.EmployeeID = Convert.ToInt32(dgvPayroll.CurrentRow.Cells["EmployeeID"].Value);
                    payrollEntity.PayrollPeriodID = Convert.ToInt32(dgvPayroll.CurrentRow.Cells["PayrollPeriodID"].Value);
                    payrollEntity.TotalRegularHours = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["TotalRegularHours"].Value);
                    payrollEntity.TotalOvertimeHours = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["TotalOvertimeHours"].Value);
                    payrollEntity.GrossPay = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["GrossPay"].Value);
                    payrollEntity.TotalOvertimePay = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["TotalOvertimePay"].Value);
                    payrollEntity.SSS = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["SSS"].Value);
                    payrollEntity.PhilHealth = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["PhilHealth"].Value);
                    payrollEntity.PagIBIG = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["PagIBIG"].Value);
                    payrollEntity.TotalLateDeductions = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["TotalLateDeductions"].Value);
                    payrollEntity.TotalDeductions = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["TotalDeductions"].Value);
                    payrollEntity.NetPay = Convert.ToDouble(dgvPayroll.CurrentRow.Cells["NetPay"].Value);
                    _payrollService.FinalizePayroll(payrollEntity, Convert.ToInt32(cmbCutoffs.SelectedValue));
                }

                MessageBox.Show("Payroll data finalized.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadPayroll();
            }

            
        }

        public void ReloadPayroll()
        {
            dgvPayroll.DataSource = null;
            dgvPayroll.Rows.Clear();
            PayrollPeriodEntity payrollPeriodEntity = _payrollService.LoadPayrollDataByID(Convert.ToInt32(cmbCutoffs.SelectedValue));
            List<PayrollEntity> list = _payrollService.LoadTemporaryPayroll(Convert.ToInt32(cmbCutoffs.SelectedValue));

            if (list.Count > 0)
            {
                dgvPayroll.DataSource = list;
                
            }
            else
            {
                dgvPayroll.DataSource = null;
                MessageBox.Show("No payroll records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            lblStatus.Text = payrollPeriodEntity.Status;
            lblPayDate.Text = payrollPeriodEntity.PayDate.ToString("MM-dd-yyyy");
            lblNumberOfEmployees.Text = dgvPayroll.Rows.Count.ToString();
            _payrollService.CalculateTotalPayrollAmount(list);
            lblTotalPayroll.Text = _payrollService.GetTotalPayrollAmount().ToString();
        }

        private void PayrollForm_FormClosing(object sender, FormClosingEventArgs e)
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

using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Classes;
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

namespace ChoigoPayrollSystem
{
    public partial class GlobalSettingsForm : Form
    {
        private readonly GlobalSettingsService _globalSettingsService;
        private bool _isLoggingOut = false;

        public GlobalSettingsForm()
        {
            InitializeComponent();
            LogoutValidation.SetIsSwitchingForm(false);
            _globalSettingsService = new GlobalSettingsService();

            dgvPayrollPeriods.AutoGenerateColumns = false;

            dgvPayrollPeriods.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Payroll Period ID",
                DataPropertyName = "PayrollPeriodID",
                Name = "PayrollPeriodID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayrollPeriods.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Start Date",
                DataPropertyName = "StartDate",
                Name = "StartDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayrollPeriods.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "End Date",
                DataPropertyName = "EndDate",
                Name = "EndDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayrollPeriods.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Pay Date",
                DataPropertyName = "PayDate",
                Name = "PayDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayrollPeriods.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                DataPropertyName = "Status",
                Name = "Status",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayrollPeriods.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Date Processed",
                DataPropertyName = "DateProcessed",
                Name = "DateProcessed",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAdmins.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Admin ID",
                DataPropertyName = "AdminID",
                Name = "AdminID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAdmins.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Username",
                DataPropertyName = "Username",
                Name = "Username",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAdmins.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Password",
                DataPropertyName = "Password",
                Name = "Password",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void GlobalSettingsForm_Load(object sender, EventArgs e)
        {
            ReloadSettings();

            btnSettings.BackColor = Color.FromArgb(255, 153, 51);
            btnSettings.ForeColor = Color.White;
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
            LogoutValidation.SetIsSwitchingForm(true);
            this.Close();
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.Show();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            return;
        }

        private void btnEditSettings_Click(object sender, EventArgs e)
        {
            if (btnEditSettings.Text.Equals("Edit Settings"))
            {
                cmbShifts.Enabled = true;
                dtpTimeIn.Enabled = true;
                dtpTimeOut.Enabled = true;
                txtLateGracePeriod.Enabled = true;
                txtSSS.Enabled = true;
                txtPhilHealth.Enabled = true;
                txtPagIBIG.Enabled = true;
                txtOvertimeRate.Enabled = true;
                txtLateDeductionRate.Enabled = true;
                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                btnEditSettings.Text = "Save Settings";
            }
            else if (btnEditSettings.Text.Equals("Save Settings"))
            {
                DateTime timeIn = dtpTimeIn.Value;
                DateTime timeOut = dtpTimeOut.Value;
                timeIn = DateTime.Today.Add(timeIn.TimeOfDay);
                timeOut = DateTime.Today.Add(timeOut.TimeOfDay);

                if (timeOut <= timeIn)
                {
                    MessageBox.Show("Time out must be greater than Time in", "Time", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                DialogResult result = MessageBox.Show("Do you wish to save these settings?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _globalSettingsService.SaveSettings(Convert.ToInt32(cmbShifts.SelectedValue), dtpTimeIn.Value, dtpTimeOut.Value, Convert.ToInt32(txtLateGracePeriod.Text), Convert.ToDouble(txtSSS.Text), Convert.ToDouble(txtPhilHealth.Text), Convert.ToDouble(txtPagIBIG.Text), Convert.ToDouble(txtOvertimeRate.Text), Convert.ToDouble(txtLateDeductionRate.Text));
                    cmbShifts.Enabled = false;
                    dtpTimeIn.Enabled = false;
                    dtpTimeOut.Enabled = false;
                    txtLateGracePeriod.Enabled = false;
                    txtSSS.Enabled = false;
                    txtPhilHealth.Enabled = false;
                    txtPagIBIG.Enabled = false;
                    txtOvertimeRate.Enabled = false;
                    txtLateDeductionRate.Enabled = false;
                    btnAdd.Enabled = false;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnEditSettings.Text = "Edit Settings";
                    MessageBox.Show("Global settings saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DateTime startDate = new DateTime(2025, 1, 1);
            DateTime endDate = new DateTime(2025, 12, 31);
            _globalSettingsService.GeneratePayrollPeriods(startDate, endDate);
            MessageBox.Show("Payroll periods generated for the current year.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ReloadPayrollPeriods();
        }

        private void cmbShifts_SelectedIndexChanged(object sender, EventArgs e)
        {
            GlobalSettingsEntity.ShiftID = Convert.ToInt32(cmbShifts.SelectedValue);
            _globalSettingsService.LoadTimeByShiftID(GlobalSettingsEntity.ShiftID);
            dtpTimeIn.Value = GlobalSettingsEntity.RequiredTimeIn;
            dtpTimeOut.Value = GlobalSettingsEntity.RequiredTimeOut;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm("Add", this);
            adminForm.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if(dgvAdmins.Rows.Count == 0)
            {
                MessageBox.Show("No records found!", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            AdminForm adminForm = new AdminForm("Update", Convert.ToInt32(dgvAdmins.CurrentRow.Cells["AdminID"].Value), this);
            adminForm.ShowDialog();
            ReloadAdmins();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAdmins.Rows.Count == 0)
            {
                MessageBox.Show("There are no accounts to be deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (dgvAdmins.Rows.Count == 1)
            {
                MessageBox.Show("There should be at least one account remaining.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

             DialogResult result = MessageBox.Show("Do you wish to remove this admin?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _globalSettingsService.RemoveAdmin(Convert.ToInt32(dgvAdmins.CurrentRow.Cells["AdminID"].Value));
                MessageBox.Show("Admin deleted.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadAdmins();
            }
        }

        public void ReloadSettings()
        {
            if (_globalSettingsService.LoadPayrollPeriods() != null)
            {
                dgvPayrollPeriods.DataSource = _globalSettingsService.LoadPayrollPeriods();
            }
            else
            {
                MessageBox.Show("No payroll periods found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            cmbShifts.DisplayMember = "Description";
            cmbShifts.ValueMember = "ShiftID";
            cmbShifts.DataSource = _globalSettingsService.LoadShifts();
            cmbShifts.SelectedIndex = 0;

            dtpTimeIn.Value = GlobalSettingsEntity.RequiredTimeIn;
            dtpTimeOut.Value = GlobalSettingsEntity.RequiredTimeOut;

            _globalSettingsService.LoadSettings();
            txtLateGracePeriod.Text = GlobalSettingsEntity.LateGracePeriod.ToString();
            txtSSS.Text = GlobalSettingsEntity.SSS.ToString();
            txtPhilHealth.Text = GlobalSettingsEntity.PhilHealth.ToString();
            txtPagIBIG.Text = GlobalSettingsEntity.PagIBIG.ToString();
            txtOvertimeRate.Text = GlobalSettingsEntity.OvertimeRate.ToString();
            txtLateDeductionRate.Text = GlobalSettingsEntity.LateDeductionRate.ToString();

            dgvAdmins.DataSource = _globalSettingsService.LoadAdmins();
        }

        public void ReloadAdmins()
        {
            dgvAdmins.DataSource = _globalSettingsService.LoadAdmins();
        }

        public void ReloadPayrollPeriods()
        {
            if (_globalSettingsService.LoadPayrollPeriods() != null)
            {
                dgvPayrollPeriods.DataSource = _globalSettingsService.LoadPayrollPeriods();
            }
            else
            {
                MessageBox.Show("No payroll periods found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _isLoggingOut = true;
                LogoutValidation.ValidateLogout(true);
                MessageBox.Show("Logged out successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void txtSSS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPhilHealth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPagIBIG_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtOvertimeRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLateDeductionRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLateGracePeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void GlobalSettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!LogoutValidation.IsSwitchingForm() && e.CloseReason == CloseReason.UserClosing && !_isLoggingOut)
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

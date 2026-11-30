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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace ChoigoPayrollSystem
{
    public partial class EmployeeForm : Form
    {
        private readonly EmployeeService _employeeService;

        public EmployeeForm()
        {
            InitializeComponent();
            LogoutValidation.SetIsSwitchingForm(false);
            _employeeService = new EmployeeService();

            dgvEmployees.AutoGenerateColumns = false;

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Employee ID",
                DataPropertyName = "EmployeeID",
                Name = "EmployeeID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "First Name",
                DataPropertyName = "FirstName",
                Name = "FirstName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Last Name",
                DataPropertyName = "LastName",
                Name = "LastName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Position",
                DataPropertyName = "Description",
                Name = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Hourly Rate",
                DataPropertyName = "HourlyRate",
                Name = "HourlyRate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            ReloadEmployees();

            btnEmployees.BackColor = Color.FromArgb(255, 153, 51);
            btnEmployees.ForeColor = Color.White;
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
            return;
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
            EmployeeInfoForm employeeInfoForm = new EmployeeInfoForm(this, "Add");
            employeeInfoForm.ShowDialog();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if(dgvEmployees.Rows.Count == 0)
            {
                MessageBox.Show("No view founds!", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EmployeeInfoForm employeeInfoForm = new EmployeeInfoForm(this, Convert.ToInt32(dgvEmployees.CurrentRow.Cells["EmployeeID"].Value), "Update");
            employeeInfoForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.Rows.Count == 0)
            {
                MessageBox.Show("There is no existing employee to be deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this employee?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _employeeService.RemoveEmployee(Convert.ToInt32(dgvEmployees.CurrentRow.Cells["EmployeeID"].Value));
                MessageBox.Show("Employee deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadEmployees();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                ReloadEmployees();
            }
            else
            {
                dgvEmployees.DataSource = _employeeService.SearchEmployees(txtSearch.Text);
            }
        }

        public void ReloadEmployees()
        {
            dgvEmployees.DataSource = null;
            dgvEmployees.Refresh();

            DataTable dataTable = _employeeService.LoadEmployees();

            if (dataTable != null)
            {
                dgvEmployees.DataSource = dataTable;
            }
            else
            {
                MessageBox.Show("No employee records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EmployeeForm_FormClosing(object sender, FormClosingEventArgs e)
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

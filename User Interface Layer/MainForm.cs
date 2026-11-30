using ChoigoPayrollSystem.User_Interface_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

       

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            AttendanceForm attendanceForm = new AttendanceForm();
            this.Close();
            attendanceForm.Show();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            EmployeeForm employeeForm = new EmployeeForm();
            this.Close();
            employeeForm.Show();
        }

        private void btnPayroll_Click(object sender, EventArgs e)
        {
            PayrollForm payrollForm = new PayrollForm();
            this.Close();
            payrollForm.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            this.Close();
            reportsForm.Show();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            GlobalSettingsForm globalSettingsForm = new GlobalSettingsForm();
            this.Close();
            globalSettingsForm.Show();
        }
        


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}

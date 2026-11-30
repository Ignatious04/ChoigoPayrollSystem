using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Entities;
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
    public partial class AdminForm : Form
    {
        private readonly AdminService _adminService;
        private GlobalSettingsForm _parentForm;
        private int _adminID;
        private string _task;

        public AdminForm(string task, GlobalSettingsForm parentForm)
        {
            InitializeComponent();
            _adminService = new AdminService();
            _task = task;
            _parentForm = parentForm;
        }

        public AdminForm(string task, int AdminID, GlobalSettingsForm parentForm)
        {
            InitializeComponent();
            _adminService = new AdminService();
            _adminID = AdminID;
            _task = task;
            _parentForm = parentForm;
            txtUsername.Enabled = false;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            _adminService.LoadAdmin(_adminID);

            if (!_task.Equals("Add"))
            {
                txtUsername.Text = AdminEntity.Username;
                txtPassword.Text = AdminEntity.Password;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please enter the required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_adminService.ValidateAccount(txtUsername.Text) || _task.Equals("Update"))
            {
                DialogResult result = MessageBox.Show("Do you wish to save this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _adminService.SaveAccount(_adminID, txtUsername.Text, txtPassword.Text, _task);
                    MessageBox.Show("Admin saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _parentForm.ReloadAdmins();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Username already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you wish to cancel?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}

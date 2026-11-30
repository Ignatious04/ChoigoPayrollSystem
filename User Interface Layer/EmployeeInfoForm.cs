using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Employee;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ChoigoPayrollSystem
{
    public partial class EmployeeInfoForm : Form
    {
        private readonly EmployeeService _employeeService;
        private EmployeeForm _parentForm;
        private readonly QRCodeService _qrCode;
        private readonly Picture _picture;
        private Bitmap _qrCodeImage;
        private string _task;
        private int _employeeID;
        private bool _pressed = false;

        public EmployeeInfoForm()
        {
            InitializeComponent();
        }

        public EmployeeInfoForm(EmployeeForm parentForm, string task)
        {
            InitializeComponent();
            _employeeService = new EmployeeService();
            _parentForm = parentForm;
            _qrCode = new QRCodeService();
            _task = task;
            _picture = new Picture();
        }

        public EmployeeInfoForm(EmployeeForm parentForm, int employeeID, string task)
        {
            InitializeComponent();
            _employeeService = new EmployeeService();
            _parentForm = parentForm;
            _employeeID = employeeID;
            _qrCode = new QRCodeService();
            _task = task;
            _picture = new Picture();
        }

        private void EmployeeInfoForm_Load(object sender, EventArgs e)
        {
            txtContactNumber.MaxLength = 11;
            cmbGender.SelectedIndex = 0;

            btnGenerate.Enabled = false;
            cmbPositions.DataSource = _employeeService.LoadEmployeePositions();
            cmbPositions.DisplayMember = "Description";
            cmbPositions.ValueMember = "PositionID";

            cmbShifts.DataSource = _employeeService.LoadEmployeeShifts();
            cmbShifts.DisplayMember = "DisplayText";
            cmbShifts.ValueMember = "ShiftID";

            cmbHourlyRate.DataSource = _employeeService.LoadRates();
            cmbHourlyRate.DisplayMember = "DisplayText";
            cmbHourlyRate.ValueMember = "RateID";

            _employeeService.LoadEmployeeRecord(_employeeID);

            if (!_task.Equals("Add"))
            {
                btnGenerate.Enabled = true;
                txtEmployeeID.Text = EmployeeEntity.EmployeeID.ToString();
                txtFirstName.Text = EmployeeEntity.FirstName;
                txtMiddleName.Text = EmployeeEntity.MiddleName;
                txtLastName.Text = EmployeeEntity.LastName;

                cmbPositions.SelectedValue = EmployeeEntity.PositionID;
                cmbShifts.SelectedValue = EmployeeEntity.ShiftID;
                cmbHourlyRate.SelectedValue = EmployeeEntity.RateID;

                if (EmployeeEntity.Gender.Equals("Male"))
                {
                    cmbGender.SelectedIndex = 0;
                }
                else
                {
                    cmbGender.SelectedIndex = 1;
                }

                cmbGender.Text = EmployeeEntity.Gender;
                txtContactNumber.Text = EmployeeEntity.ContactNumber;
                txtAddress.Text = EmployeeEntity.Address;
                txtEmail.Text = EmployeeEntity.Email;
                txtHireDate.Text = EmployeeEntity.HireDate.ToString("MMMM-dd-yyyy");
                pbProfile.ImageLocation = EmployeeEntity.PicturePath;

                if (EmployeeEntity.QRCodeData.Equals(""))
                {
                    return;
                }
                else
                {
                    BarcodeWriter barcodeWriter = new BarcodeWriter();
                    barcodeWriter.Format = BarcodeFormat.QR_CODE;
                    barcodeWriter.Options.Width = 500;
                    barcodeWriter.Options.Height = 500;
                    barcodeWriter.Options.Margin = 1;
                    Bitmap qrCodeImage = barcodeWriter.Write(EmployeeEntity.QRCodeData);
                    pbQRCode.Image = qrCodeImage;
                }

                lblName.Text = EmployeeEntity.FirstName + " " + EmployeeEntity.LastName;
                lblPosition.Text = cmbPositions.Text;
                lblID.Text = EmployeeEntity.EmployeeID.ToString();
                lblContactNumber.Text = EmployeeEntity.ContactNumber;
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            string imagePath = _picture.getPicture();
            pbProfile.ImageLocation = imagePath;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            lblName.Text = txtFirstName.Text + " " + txtLastName.Text;
            lblID.Text = txtEmployeeID.Text;
            lblContactNumber.Text = txtContactNumber.Text;
            lblPosition.Text = cmbPositions.Text;
            _qrCodeImage = _qrCode.qrCodeGeneration();
            pbQRCode.Image = _qrCodeImage;
            _pressed = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int employeeID;

            if (string.IsNullOrEmpty(txtFirstName.Text)||
                string.IsNullOrEmpty(txtLastName.Text)||
                string.IsNullOrEmpty(txtContactNumber.Text)||
                string.IsNullOrEmpty(txtAddress.Text))
            {
                MessageBox.Show("Please fill the missing fields.", "Error", MessageBoxButtons.OK ,MessageBoxIcon.Error);
                return;
            }

            if(pbProfile.Image == null)
            {
                MessageBox.Show("Please upload a profile picture.", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string pattern = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";

            if (!Regex.IsMatch(txtEmail.Text.Trim(), pattern))
            {
                MessageBox.Show("Invalid email (@gmail.com).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            string contact = txtContactNumber.Text.Trim();

            if(contact.Length > 0 && contact.Length != 11)
            {
                MessageBox.Show("Must be 11 digits!","Reminders",MessageBoxButtons.OK,MessageBoxIcon.Question);
                return;
            }

            string patternC = @"^09\d{9}$";
            if (!Regex.IsMatch(txtContactNumber.Text, patternC))
            {
                MessageBox.Show("Follow the format 09xxxxxxxxx","Format",MessageBoxButtons.OK,MessageBoxIcon.Question);
                txtContactNumber.Focus();
                return;
            }
            
            if (!string.IsNullOrEmpty(txtEmployeeID.Text))
            {
                employeeID = Convert.ToInt32(txtEmployeeID.Text);
            }
            else
            {
                employeeID = 0;
            }

            if (_pressed == true || _task.Equals("Add") || pbQRCode.Image != null)
            {
                DialogResult result = MessageBox.Show("Do you wish to save this employee record?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    _employeeService.SaveEmployee(
                employeeID,
                txtFirstName.Text,
                txtMiddleName.Text,
                txtLastName.Text,
                cmbGender.SelectedItem.ToString(),
                txtContactNumber.Text,
                txtAddress.Text,
                txtEmail.Text,
                Convert.ToInt32(cmbPositions.SelectedValue),
                Convert.ToInt32(cmbShifts.SelectedValue),
                Convert.ToInt32(cmbHourlyRate.SelectedValue),
                EmployeeEntity.PicturePath,
                _pressed,
                _task,
                pID);

                    MessageBox.Show("Employee saved successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    _parentForm.ReloadEmployees();
                    _parentForm.Show();
                }
            }
            else
            {
                MessageBox.Show("Please generate the employee's unique identification card.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to go back to the previous window?", "Nofitication", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
                _parentForm.Show();
            }
        }

        private void txtFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtMiddleName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtContactNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

    }
}

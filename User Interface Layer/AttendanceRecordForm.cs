using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem.Attendance
{
    public partial class AttendanceRecordForm : Form
    {
        private readonly AttendanceService _attendanceService;
        private int _attendanceID;
        private string _task;
        private AttendanceForm _parentForm;
        private string _status;

        public AttendanceRecordForm()
        {
            InitializeComponent();
            _attendanceService = new AttendanceService();
        }

        public AttendanceRecordForm(string task, AttendanceForm parentForm)
        { 
            InitializeComponent();
            _task = task;
            _attendanceService = new AttendanceService();
            _parentForm = parentForm;
        }

        public AttendanceRecordForm(string task, int attendanceID, string dayType, AttendanceForm parentForm)
        {
            InitializeComponent();
            _attendanceService = new AttendanceService();
            _attendanceID = attendanceID;
            _task = task;
            _parentForm = parentForm;
            _status = dayType;
        }

        private void AttendanceRecordForm_Load(object sender, EventArgs e)
        {
            if (_task == "Add")
            {
                txtAttendanceID.Text = "";
                txtEmployeeID.Text = "";
                txtLastName.Text = "";
                txtFirstName.Text = "";
                dtpScanDate.Value = DateTime.Now;
                dtpTimeIn.Value = DateTime.Now;
                dtpTimeOut.Value = DateTime.Now;
                txtHoursWorked.Text = "0";
                txtEmployeeID.Enabled = true;
            }
            else
            {
                _attendanceService.LoadAttendanceRecord(_attendanceID);
                _attendanceService.LoadEmployeeShifts(EmployeeEntity.EmployeeID);
                txtAttendanceID.Text = AttendanceEntity.AttendanceID.ToString();
                txtEmployeeID.Text = EmployeeEntity.EmployeeID.ToString();
                txtLastName.Text = EmployeeEntity.LastName;
                txtFirstName.Text = EmployeeEntity.FirstName;
                dtpScanDate.Value = AttendanceEntity.ScanDate;
                dtpTimeIn.Value = Convert.ToDateTime(AttendanceEntity.TimeIn);
                dtpTimeOut.Value = AttendanceEntity.TimeOut;
                txtHoursWorked.Text = AttendanceEntity.HoursWorked.ToString();
                dtpScanDate.Enabled = false;

                if (_status.Equals("Absent"))
                {
                    cboxAbsent.Checked = true;
                }
            }
        }

        private void txtEmployeeID_TextChanged(object sender, EventArgs e)
        {
            if (_task.Equals("Add"))
            {
                try
                {
                    if (txtEmployeeID.Text.Length > 0)
                    {
                        if (_attendanceService.LoadEmployeeData(Convert.ToInt32(txtEmployeeID.Text)))
                        {
                            _attendanceService.LoadEmployeeShifts(Convert.ToInt32(txtEmployeeID.Text));
                            txtLastName.Text = EmployeeEntity.LastName;
                            txtFirstName.Text = EmployeeEntity.FirstName;

                            DateTime date = DateTime.MinValue;

                            if (EmployeeEntity.EmployeeTimeIn == date && EmployeeEntity.EmployeeTimeOut == date)
                            {
                                dtpTimeIn.Value = DateTime.Now;
                                dtpTimeOut.Value = DateTime.Now;
                            }
                            else
                            {
                                dtpTimeIn.Value = EmployeeEntity.EmployeeTimeIn;
                                dtpTimeOut.Value = EmployeeEntity.EmployeeTimeOut;
                            }
                        }
                        else
                        {
                            EmployeeEntity.FirstName = string.Empty;
                            EmployeeEntity.LastName = string.Empty;
                            txtFirstName.Text = string.Empty;
                            txtLastName.Text = string.Empty;
                        }
                    }
                    else
                    {
                        EmployeeEntity.FirstName = string.Empty;
                        EmployeeEntity.LastName = string.Empty;
                        txtFirstName.Text = string.Empty;
                        txtLastName.Text = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Employee ID is too large of a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void txtEmployeeID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dtpTimeIn_ValueChanged(object sender, EventArgs e)
        {
            txtHoursWorked.Text = _attendanceService.CalculateHoursWorked(dtpTimeIn.Value, dtpTimeOut.Value).ToString();
        }

        private void dtpTimeOut_ValueChanged(object sender, EventArgs e)
        {
            txtHoursWorked.Text = _attendanceService.CalculateHoursWorked(dtpTimeIn.Value, dtpTimeOut.Value).ToString();
        }

        private void cboxAbsent_CheckedChanged(object sender, EventArgs e)
        {
            if (cboxAbsent.Checked)
            {
                dtpTimeIn.Enabled = false;
                dtpTimeOut.Enabled = false;
                txtHoursWorked.Enabled = false;
            }
            else
            {
                dtpTimeIn.Enabled = true;
                dtpTimeOut.Enabled = true;
                txtHoursWorked.Enabled = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtEmployeeID.Text))
                {
                    MessageBox.Show("Please enter the employee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_attendanceService.ValidateEmployeeID(Convert.ToInt32(txtEmployeeID.Text)))
                {
                    if (_attendanceService.ValidateTimeLog(Convert.ToInt32(txtEmployeeID.Text), dtpScanDate.Value.Date) || _task.Equals("Update"))
                    {
                        int attendanceID = 0;

                        if (txtAttendanceID.Text != "")
                        {
                            attendanceID = Convert.ToInt32(txtAttendanceID.Text);
                        }

                        DateTime timeIn = dtpTimeIn.Value;
                        DateTime timeOut = dtpTimeOut.Value;
                        timeIn = DateTime.Today.Add(timeIn.TimeOfDay);
                        timeOut = DateTime.Today.Add(timeOut.TimeOfDay);

                        if (timeOut <= timeIn)
                        {
                            MessageBox.Show("Time out must be greater than time in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (cboxAbsent.Checked == true)
                        {
                            DialogResult result = MessageBox.Show("Mark this as absent?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (result == DialogResult.Yes)
                            {
                                _attendanceService.SaveAttendance(_task, attendanceID, Convert.ToInt32(txtEmployeeID.Text), dtpScanDate.Value, timeIn, timeOut, Convert.ToDouble(txtHoursWorked.Text), true);
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            DialogResult result = MessageBox.Show("Are you sure you want to save this attendance record?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (result == DialogResult.Yes)
                            {
                                _attendanceService.SaveAttendance(_task, attendanceID, Convert.ToInt32(txtEmployeeID.Text), dtpScanDate.Value, timeIn, timeOut, Convert.ToDouble(txtHoursWorked.Text), false);
                            }
                            else
                            {
                                return;
                            }
                        }

                        MessageBox.Show("Attendance saved successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _parentForm.ReloadAttendance();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Employee already has an existing record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Employee does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Employee ID is too large of a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to cancel adding attendance?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}

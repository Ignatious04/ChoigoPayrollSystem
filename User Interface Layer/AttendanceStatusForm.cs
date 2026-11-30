using ChoigoPayrollSystem.Attendance;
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
    public partial class AttendanceStatusForm : Form
    {
        public AttendanceStatusForm()
        {
            InitializeComponent();
        }

        private void AttendanceVerificationForm_Load(object sender, EventArgs e)
        {
            if (AttendanceEntity.ScanType.Equals("Time In"))
            {
                lblTime.Text = AttendanceEntity.ScanType + " recorded successfully at " + AttendanceEntity.TimeIn.ToString("hh:mm tt");
                pbProfile.ImageLocation = AttendanceEntity.PicturePath;
                lblName.Text = "Name: " + AttendanceEntity.EmployeeName;
                lblDate.Text = "Date: " + AttendanceEntity.ScanDate.ToString("MMMM dd, yyyy");
                lblStatus.Text = "Remarks: " + AttendanceEntity.Remarks + " (" + AttendanceEntity.MinutesLate + " minutes)";
            }
            else
            {
                lblTime.Text = AttendanceEntity.ScanType + " recorded successfully at " + AttendanceEntity.TimeOut.ToString("hh:mm tt");
                pbProfile.ImageLocation = AttendanceEntity.PicturePath;
                lblName.Text = "Name: " + AttendanceEntity.EmployeeName;
                lblDate.Text = "Date: " + AttendanceEntity.ScanDate.ToString("MMMM dd, yyyy");
                lblStatus.Text = "Overtime Hours: " + AttendanceEntity.OvertimeHours + " hours";
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            QRScanForm qrScanForm = new QRScanForm();
            this.Close();
            qrScanForm.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

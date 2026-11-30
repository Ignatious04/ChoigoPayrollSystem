using AForge.Imaging;
using AForge.Imaging.Filters;
using AForge.Video;
using AForge.Video.DirectShow;
using ChoigoPayrollSystem.Business_Logic_Layer;
using ChoigoPayrollSystem.Classes;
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
    public partial class QRScanForm : Form
    {
        private readonly Camera _camera;
        private readonly Scanner _scanner;
        private readonly AttendanceService _attendanceService;
        private WelcomeForm _welcomeForm;
        private bool _isClosing = false;

        public QRScanForm()
        {
            InitializeComponent();
            _camera = new Camera();
            _scanner = new Scanner();
            _attendanceService = new AttendanceService();
            _camera.FrameUpdated += OnFrameUpdated;
        }

        public QRScanForm(WelcomeForm parentForm)
        {
            InitializeComponent();
            _camera = new Camera();
            _scanner = new Scanner();
            _attendanceService = new AttendanceService();
            _camera.FrameUpdated += OnFrameUpdated;
            _welcomeForm = parentForm;
        }

        private void QRScanWindow_Load(object sender, EventArgs e)
        {
            cmbCaptureDevices.SelectedIndexChanged -= cmbCaptureDevices_SelectedIndexChanged;

            foreach (FilterInfo device in _camera.Devices)
            {
                cmbCaptureDevices.Items.Add(device.Name);
            }

            cmbCaptureDevices.SelectedIndex = 0;
            cmbCaptureDevices.SelectedIndexChanged += cmbCaptureDevices_SelectedIndexChanged;
            _camera.Start(0);
            timerScan.Start();
        }

        private void timerScan_Tick(object sender, EventArgs e)
        {
            lblHeader.Text = "Please show your employee QR code to the camera...";
            Bitmap frame = _camera.CurrentFrame;
            string decoded = _scanner.Scan(frame);

            if (!string.IsNullOrEmpty(decoded))
            {
                timerScan.Stop();
                int isQRCodeValid = _attendanceService.ValidateQRCode(decoded);

                if (isQRCodeValid != 0)
                {
                    if (_attendanceService.ValidateAttendance(isQRCodeValid))
                    {
                        AttendanceStatusForm attendanceStatusForm = new AttendanceStatusForm();
                        //_camera.Stop();
                        this.Close();
                        attendanceStatusForm.Owner = _welcomeForm;
                        attendanceStatusForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("QR Code has been used for the day.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblHeader.Text = "Please show your employee QR code to the camera...";
                        timerScan.Stop();
                        timerScan.Start();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid QR Code. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblHeader.Text = "Please show your employee QR code to the camera...";
                    timerScan.Stop();
                    timerScan.Start();
                }
            }
            else
            {
                lblMessage.Text = "Scanning for QR Code...";
            }
        }

        private void cmbCaptureDevices_SelectedIndexChanged(object sender, EventArgs e)
        {
            _camera.Stop();
            _camera.Start(cmbCaptureDevices.SelectedIndex);
            lblHeader.Text = "Camera changed.";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (btnCancel.Text.Equals("Go Back"))
            {
                DialogResult result = MessageBox.Show("Do you want to go back to the previous window?", "Warning!", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    _camera.Stop();
                    this.Close();
                }
            }
            else if (btnCancel.Text.Equals("Cancel"))
            {
                DialogResult result = MessageBox.Show("Do you want to cancel the attendance process?", "Warning!", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    _camera.Stop();
                }
            }
        }

        private void OnFrameUpdated(Bitmap frame)
        {
            if (_isClosing)
            {
                frame.Dispose();
                return;
            }

            if (pbCamera.InvokeRequired)
            {
                pbCamera.Invoke(new Action(() => pbCamera.Image = frame));
            }
            else
            {
                pbCamera.Image = frame;
            }
        }

        private void QRScanWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isClosing = true;
            _camera.FrameUpdated -= OnFrameUpdated;

            if (pbCamera.Image != null)
            {
                pbCamera.Image.Dispose();
                pbCamera.Image = null;
            }

            _camera.Stop();
        }
    }
}

using ChoigoPayrollSystem.Business_Logic_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace ChoigoPayrollSystem
{
    public partial class WelcomeForm : Form
    {
        
        public WelcomeForm()
        {
            InitializeComponent();
            
        }

        private void MakeRounded(Button btn, int radius)
        {
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                GraphicsPath path = new GraphicsPath();
                path.StartFigure();
                path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
                path.AddArc(new Rectangle(btn.Width - radius, 0, radius, radius), 270, 90);
                path.AddArc(new Rectangle(btn.Width - radius, btn.Height - radius, radius, radius), 0, 90);
                path.AddArc(new Rectangle(0, btn.Height - radius, radius, radius), 90, 90);
                path.CloseFigure();

                btn.Region = new Region(path);
            };
        }

       
        private void btnAttendanceWindow_Click(object sender, EventArgs e)
        {
            QRScanForm qrScanForm = new QRScanForm(this);
            qrScanForm.ShowDialog();
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginWindow = new LoginForm(this);
            loginWindow.ShowDialog();
        }

        public void EnableAdminLoginButton()
        {
            btnAdminLogin.Enabled = true;
        }

        public void DisableAdminLoginButton()
        {
            btnAdminLogin.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (LogoutValidation.IsLoggedout())
            {
                EnableAdminLoginButton();
            }
        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {
            timer1.Start();

            // Rounded buttons
            MakeRounded(btnAttendanceScan, 88);
            MakeRounded(btnAdminLogin, 88);

           
         

            
           

        }
    }
}

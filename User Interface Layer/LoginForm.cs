using ChoigoPayrollSystem.Classes;
using ChoigoPayrollSystem.Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChoigoPayrollSystem
{
    public partial class LoginForm : Form
    {
        private WelcomeForm _parentForm;
        private readonly LoginValidation _loginValidation;

        public LoginForm()
        {
            InitializeComponent();


        }
        private void MakeRoundedBtn(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(btn.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(btn.Width - radius, btn.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, btn.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();
            btn.Region = new Region(path);
        }
        
        public LoginForm(WelcomeForm parentForm)
        {
            InitializeComponent();
            _loginValidation = new LoginValidation();
            _parentForm = parentForm;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _parentForm.Show();
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            bool isValid = _loginValidation.ValidateCredentials(txtUsername.Text, txtPassword.Text);
            //bool isValid = true;
            if (isValid)
            {
                MessageBox.Show("Logged in successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MainForm mainForm = new MainForm();
                mainForm.Owner = _parentForm;
                mainForm.Show();
                _parentForm.DisableAdminLoginButton();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Credentials. Please try again.");
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
           
            MakeRoundedBtn(btnLogin, 30);
        }
    }
}

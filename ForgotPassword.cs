using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ForgotPassword : Form
    {
        private readonly PasswordResetService _service =
            new PasswordResetService(@"Data Source=146.230.177.46;Initial Catalog=GroupWst20;User ID=GroupWst20;Password=62kqq;");

        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void ForgotPassword_Load(object sender, EventArgs e)
        {
        }

        private void btnSendCode_Click(object sender, EventArgs e)
        {
            string input = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                ShowMessage("Please enter your email or phone number.", Color.Red);
                return;
            }

            btnSendCode.Enabled = false;
            ShowMessage("Sending...", Color.Gray);

            var (success, message) = _service.RequestReset(input);

            if (success)
            {
                //ShowMessage(message, Color.Green);
                //ResetPassword resetForm = new ResetPassword(input);
                //resetForm.MdiParent = this.MdiParent;
                //resetForm.WindowState = FormWindowState.Maximized;
                //resetForm.Show();
                var mainForm = this.MdiParent as Form1;
                if (mainForm != null)
                {
                    mainForm.OpenForm(new ResetPassword(input));
                }
            }
            else
            {
                ShowMessage(message, Color.Red);
                btnSendCode.Enabled = true;
            }
        }

        private void ShowMessage(string msg, Color color)
        {
            lblMessage.ForeColor = color;
            lblMessage.Text = msg;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            //Login login = new Login();
            //login.MdiParent = this.MdiParent;
            //login.WindowState = FormWindowState.Maximized;
            //login.Show();
            var mainForm = this.MdiParent as Form1;
            if (mainForm != null)
            {
                mainForm.OpenForm(new Login());
            }
        }
    }
}
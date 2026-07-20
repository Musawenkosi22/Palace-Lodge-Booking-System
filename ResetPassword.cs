using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ResetPassword : Form
    {
        private readonly string _input;
        private readonly PasswordResetService _service =
            new PasswordResetService(@"Data Source=146.230.177.46;Initial Catalog=GroupWst20;User ID=GroupWst20;Password=62kqq;");
        bool isPasswordVisible = false;

        public ResetPassword(string input)
        {
            InitializeComponent();
            _input = input;

            // Wire realtime validation
            txtNewPassword.TextChanged -= TxtNewPassword_TextChanged;
            txtNewPassword.TextChanged += TxtNewPassword_TextChanged;

            txtConfirmPassword.TextChanged -= TxtConfirmPassword_TextChanged;
            txtConfirmPassword.TextChanged += TxtConfirmPassword_TextChanged;

            // Initialize labels
            lblstrong.Text = string.Empty;
            lblmatch.Text = string.Empty;
        }

        private void ResetPassword_Load(object sender, EventArgs e)
        {
            // nothing else required here
        }

        private void TxtNewPassword_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordStrengthIndicator();
            UpdatePasswordMatchIndicator();
        }

        private void TxtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordMatchIndicator();
        }

        private void UpdatePasswordStrengthIndicator()
        {
            var pwd = txtNewPassword.Text ?? string.Empty;
            if (IsStrongPassword(pwd))
            {
                lblstrong.ForeColor = Color.Green;
                lblstrong.Text = "Strong Password";
            }
            else
            {
                lblstrong.ForeColor = Color.Red;
                lblstrong.Text = "Weak password — atleast 6 chars, include 1 Uppercase, 1 number and 1 special char (@/#/$/% etc)";
            }
        }

        private void UpdatePasswordMatchIndicator()
        {
            var pwd = txtNewPassword.Text ?? string.Empty;
            var confirm = txtConfirmPassword.Text ?? string.Empty;

            if (string.IsNullOrEmpty(confirm))
            {
                lblmatch.Text = string.Empty;
                return;
            }

            if (pwd == confirm)
            {
                lblmatch.ForeColor = Color.Green;
                lblmatch.Text = "Password Match";
            }
            else
            {
                lblmatch.ForeColor = Color.Red;
                lblmatch.Text = "Password does not Match";
            }
        }

        /// <summary>
        /// Strong rule: at least 6 chars, at least one uppercase, one digit and one special char (@ or #).
        /// </summary>
        private bool IsStrongPassword(string pwd)
        {
            if (string.IsNullOrEmpty(pwd)) return false;
            // Regex explanation:
            // (?=.{6,})     - at least 6 characters
            // (?=.*[A-Z])   - at least one uppercase
            // (?=.*\d)      - at least one digit
            // (?=.*[@#])    - at least one @ or #
            return Regex.IsMatch(pwd, @"^(?=.{6,})(?=.*[A-Z])(?=.*\d)(?=.*[@#]).*$");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string token = txtToken.Text.Trim();
            string newPass = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(newPass))
            {
                ShowMessage("Please fill in all fields.", Color.Red);
                return;
            }

            // enforce strength
            if (!IsStrongPassword(newPass))
            {
                UpdatePasswordStrengthIndicator();
                ShowMessage("Password does not meet strength requirements.", Color.Red);
                return;
            }

            // enforce match
            if (newPass != confirm)
            {
                UpdatePasswordMatchIndicator();
                ShowMessage("Passwords do not match.", Color.Red);
                return;
            }

            var (success, message) = _service.ResetPassword(_input, token, newPass);

            if (success)
            {
                ShowMessage(message, Color.Green);
                MessageBox.Show("Password updated! Please log in with your new password.");
                var login = new Login();
                login.MdiParent = this.MdiParent; // ← fixed from 'this' to 'this.MdiParent'
                login.WindowState = FormWindowState.Maximized;
                login.Show();
                this.Close();
            }
            else
            {
                ShowMessage(message, Color.Red);
            }
        }

        private void ShowMessage(string msg, Color color)
        {
            lblMessage.ForeColor = color;
            lblMessage.Text = msg;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtNewPassword.UseSystemPasswordChar = !isPasswordVisible;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtConfirmPassword.UseSystemPasswordChar = !isPasswordVisible;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            ForgotPassword forgotForm = new ForgotPassword();
            forgotForm.MdiParent = this.MdiParent;
            forgotForm.WindowState = FormWindowState.Maximized;
            forgotForm.Show();
        }
    }
    }


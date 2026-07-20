using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.GroupWst20DataSet2TableAdapters;

namespace WindowsFormsApp1
{
    public partial class registerstaff : Form
    {
        // typed dataset + adapter for Staff (dataset2)
        private readonly GroupWst20DataSet2 _dataSet = new GroupWst20DataSet2();
        private readonly StaffTableAdapter _staffAdapter = new StaffTableAdapter();

        // helper labels
        private Label lblEmailHint;
        private Label lblPasswordHint;
        private Label lblConfirmPasswordHint;
        private bool _isClearing = false;
      

        public registerstaff()
        {
            InitializeComponent();

            Load += Registerstaff_Load;
            jobtitlecombo.SelectedIndexChanged += Jobtitlecombo_SelectedIndexChanged;
            

            // ── Comboboxes: selection only, no manual typing ─────────────────
            jobtitlecombo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRace.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProvince.DropDownStyle = ComboBoxStyle.DropDownList;

            // ── txtFullName: letters and spaces only, no numbers ─────────────
            txtFullName.KeyPress += (s, e) =>
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            // ── txtCity: letters and spaces only, no numbers ─────────────────
            txtCity.KeyPress += (s, e) =>
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            // ── txtContact: exactly 10 digits, no letters ────────────────────
            txtContact.KeyPress += (s, e) =>
            {
                // block non-digits (except backspace)
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                    return;
                }
                // block more than 10 digits
                if (char.IsDigit(e.KeyChar) && txtContact.Text.Length >= 10)
                    e.Handled = true;
            };
            // also strip anything non-digit on paste
            txtContact.TextChanged += (s, e) =>
            {
                if (_isClearing) return;
                var tb = (TextBox)s;
                var original = tb.Text;
                var digits = new string(original.Where(char.IsDigit).ToArray());
                if (digits.Length > 10) digits = digits.Substring(0, 10);
                if (original == digits) return;
                var caret = tb.SelectionStart;
                tb.Text = digits;
                tb.SelectionStart = Math.Min(caret, tb.Text.Length);
            };

            // ── txtPostalCode: digits only ───────────────────────────────────
            txtPostalCode.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };
            txtPostalCode.TextChanged += (s, e) =>
            {
                if (_isClearing) return;
                var tb = (TextBox)s;
                var original = tb.Text;
                var digits = new string(original.Where(char.IsDigit).ToArray());
                if (original == digits) return;
                var caret = tb.SelectionStart;
                tb.Text = digits;
                tb.SelectionStart = Math.Min(caret, tb.Text.Length);
            };

            // wire validation and hint labels
            txtEmail.TextChanged += TxtEmail_TextChanged;
            txtPassword.TextChanged += TxtPassword_TextChanged;
            txtConfirmPassword.TextChanged += TxtConfirmPassword_TextChanged;

            TxtEmail_TextChanged(this, EventArgs.Empty);
            EnsureEmailHintLabel();
            EnsurePasswordHintLabels();
        }
        

        private void Registerstaff_Load(object sender, EventArgs e)
        {
            groupAccount.Visible = false;
        }

        private void Jobtitlecombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sel = (jobtitlecombo.SelectedItem?.ToString() ?? string.Empty).Trim();
            groupAccount.Visible = string.Equals(sel, "Manager", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(sel, "Receptionist", StringComparison.OrdinalIgnoreCase);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateAllInputs(out var errorMessage))
            {
                MessageBox.Show(errorMessage, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string role = jobtitlecombo.Text.Trim();
            string contact = txtContact.Text.Trim();
            string location = string.IsNullOrWhiteSpace(txtStreet.Text) ? null : txtStreet.Text.Trim();
            string email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            string race = string.IsNullOrWhiteSpace(cmbRace.Text) ? null : cmbRace.Text;
            string postal = string.IsNullOrWhiteSpace(txtPostalCode.Text) ? null : txtPostalCode.Text.Trim();
            string city = string.IsNullOrWhiteSpace(txtCity.Text) ? null : txtCity.Text.Trim();
            string province = string.IsNullOrWhiteSpace(cmbProvince.Text) ? null : cmbProvince.Text;
            string username = groupAccount.Visible
                ? (!string.IsNullOrWhiteSpace(email) ? email : fullName.Replace(' ', '.').ToLowerInvariant())
                : string.Empty;
            string password = groupAccount.Visible ? txtPassword.Text : string.Empty;
            DateTime dateReg = DateTime.Now;
            string status = "Active";

            // ── CHECK DUPLICATE FIRST BEFORE INSERT ──────────────────────
            if (StaffAlreadyExists(fullName, contact, email))
            {
                MessageBox.Show("This staff member already exists.", "Duplicate Record",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // ─────────────────────────────────────────────────────────────

            try
            {
                int rows = _staffAdapter.Insert1(
                    fullName, role, contact, location, email, race,
                    postal, city, province, username, password, dateReg.ToString("yyyy-MM-dd HH:mm:ss"), status);

                if (rows > 0)
                {
                    MessageBox.Show("Staff record created successfully.", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    try { txtFullName.Focus(); } catch { }
                }
                else
                {
                    MessageBox.Show("No rows inserted. Check dataset/table adapter configuration.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving staff: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private bool StaffAlreadyExists(string fullName, string contact, string email)
        {
            string connStr = ConfigurationManager.ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"].ConnectionString;
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM dbo.Staff 
                        WHERE full_name = @full_name 
                        AND contact = @contact 
                        AND email_address = @email";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@full_name", fullName);
                    cmd.Parameters.AddWithValue("@contact", contact);
                    cmd.Parameters.AddWithValue("@email", email);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private void ClearFields()
        {
            _isClearing = true;

            txtFullName.Clear();
            jobtitlecombo.SelectedIndex = -1;
            txtContact.Clear();
            cmbRace.SelectedIndex = -1;
            txtEmail.Clear();
            txtStreet.Clear();
            txtCity.Clear();
            cmbProvince.SelectedIndex = -1;
            txtPostalCode.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            groupAccount.Visible = false;
            label3.Text = string.Empty;

            if (lblEmailHint != null) lblEmailHint.Visible = false;
            if (lblPasswordHint != null) lblPasswordHint.Visible = false;
            if (lblConfirmPasswordHint != null) lblConfirmPasswordHint.Visible = false;

            _isClearing = false;
            try { txtFullName.Focus(); } catch { }
        }

        // ── Email hint label ─────────────────────────────────────────────────
        private void TxtEmail_TextChanged(object sender, EventArgs e)
        {
            if (_isClearing) return;
            var text = txtEmail.Text;
            if (label3.Text != text) label3.Text = text;
            if (lblEmailHint != null)
                lblEmailHint.Visible = !string.IsNullOrWhiteSpace(text) && !IsValidEmail(text);
        }

        // ── Password strength hint ───────────────────────────────────────────
        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            if (_isClearing) return;
            var pwd = txtPassword.Text;
            if (lblPasswordHint != null)
            {
                lblPasswordHint.Visible = true;
                if (IsStrongPassword(pwd))
                {
                    lblPasswordHint.Text = "Password is strong";
                    lblPasswordHint.ForeColor = Color.Green;
                }
                else
                {
                    lblPasswordHint.Text = "Weak: at least 6 chars, 1 uppercase, 1 number, 1 special char";
                    lblPasswordHint.ForeColor = Color.Red;
                }
            }
            // recheck confirm
            if (lblConfirmPasswordHint != null && !string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                var match = txtConfirmPassword.Text == pwd;
                lblConfirmPasswordHint.Visible = true;
                lblConfirmPasswordHint.Text = match ? "Passwords match" : "Passwords do not match";
                lblConfirmPasswordHint.ForeColor = match ? Color.Green : Color.Red;
            }
        }

        private void TxtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            if (_isClearing) return;
            var pwd = txtPassword.Text;
            var cpwd = txtConfirmPassword.Text;
            if (lblConfirmPasswordHint != null)
            {
                lblConfirmPasswordHint.Visible = true;
                if (string.IsNullOrEmpty(cpwd))
                {
                    lblConfirmPasswordHint.Text = "Confirm password required";
                    lblConfirmPasswordHint.ForeColor = Color.Red;
                }
                else if (pwd == cpwd)
                {
                    lblConfirmPasswordHint.Text = "Passwords match";
                    lblConfirmPasswordHint.ForeColor = Color.Green;
                }
                else
                {
                    lblConfirmPasswordHint.Text = "Passwords do not match";
                    lblConfirmPasswordHint.ForeColor = Color.Red;
                }
            }
        }

        // ── Hint label helpers ───────────────────────────────────────────────
        private void EnsureEmailHintLabel()
        {
            if (lblEmailHint != null) return;
            lblEmailHint = new Label
            {
                AutoSize = true,
                ForeColor = Color.Gray,
                Text = "Example: someone@example.com",
                Visible = false
            };
            var parent = txtEmail.Parent ?? (Control)this;
            lblEmailHint.Location = new Point(txtEmail.Left, txtEmail.Bottom + 4);
            parent.Controls.Add(lblEmailHint);
            lblEmailHint.BringToFront();
        }

        private void EnsurePasswordHintLabels()
        {
            if (lblPasswordHint == null)
            {
                lblPasswordHint = new Label
                {
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Text = "At least 6 chars, 1 uppercase, 1 number, 1 special char",
                    Visible = false
                };
                var parent = txtPassword.Parent ?? (Control)this;
                lblPasswordHint.Location = new Point(txtPassword.Right + 8, txtPassword.Top + 2);
                parent.Controls.Add(lblPasswordHint);
                lblPasswordHint.BringToFront();
            }

            if (lblConfirmPasswordHint == null)
            {
                lblConfirmPasswordHint = new Label
                {
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Text = "Confirm must match",
                    Visible = false
                };
                var parent = txtConfirmPassword.Parent ?? (Control)this;
                lblConfirmPasswordHint.Location = new Point(txtConfirmPassword.Right + 8, txtConfirmPassword.Top + 2);
                parent.Controls.Add(lblConfirmPasswordHint);
                lblConfirmPasswordHint.BringToFront();
            }
        }

        // ── Validation helpers ───────────────────────────────────────────────
        private bool ContainsDigits(string s) => !string.IsNullOrEmpty(s) && Regex.IsMatch(s, @"\d");
        private bool ContainsLetters(string s) => !string.IsNullOrEmpty(s) && Regex.IsMatch(s, @"[A-Za-z]");
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }
        private bool IsStrongPassword(string pwd)
        {
            if (string.IsNullOrEmpty(pwd) || pwd.Length < 6) return false;
            if (!Regex.IsMatch(pwd, @"[A-Z]")) return false;
            if (!Regex.IsMatch(pwd, @"\d")) return false;
            if (!Regex.IsMatch(pwd, @"[\W_]")) return false;
            return true;
        }

        private bool ValidateAllInputs(out string errorMessage)
        {
            var errors = new List<string>();

            // Full Name
            var full = txtFullName.Text.Trim();
            if (string.IsNullOrWhiteSpace(full))
                errors.Add("Full Name is required.");
            else if (ContainsDigits(full))
                errors.Add("Full Name must not contain numbers.");

            // Contact — must be exactly 10 digits
            var contact = txtContact.Text.Trim();
            if (string.IsNullOrWhiteSpace(contact))
                errors.Add("Contact is required.");
            else if (contact.Length != 10 || !Regex.IsMatch(contact, @"^\d{10}$"))
                errors.Add("Contact must be exactly 10 digits.");

            // Email
            var email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
                errors.Add("Email is required.");
            else if (!IsValidEmail(email))
                errors.Add("Email format is invalid. Example: someone@example.com");

            // City
            var city = txtCity.Text.Trim();
            if (string.IsNullOrWhiteSpace(city))
                errors.Add("City is required.");
            else if (ContainsDigits(city))
                errors.Add("City must not contain numbers.");

            // Postal Code
            var postal = txtPostalCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(postal))
                errors.Add("Postal Code is required.");
            else if (!Regex.IsMatch(postal, @"^\d+$"))
                errors.Add("Postal Code must contain digits only.");

            // Passwords
            if (groupAccount.Visible)
            {
                var pwd = txtPassword.Text;
                var cpwd = txtConfirmPassword.Text;

                if (string.IsNullOrEmpty(pwd))
                    errors.Add("Password is required.");
                else if (!IsStrongPassword(pwd))
                    errors.Add("Password must be at least 6 characters with 1 uppercase, 1 number and 1 special character.");

                if (string.IsNullOrEmpty(cpwd))
                    errors.Add("Confirm Password is required.");
                else if (pwd != cpwd)
                    errors.Add("Password and Confirm Password must match.");
            }

            if (errors.Any())
            {
                errorMessage = string.Join(Environment.NewLine, errors);
                return false;
            }

            errorMessage = null;
            return true;
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void label3_TextChanged(object sender, EventArgs e) { }
        private void registerstaff_Load_1(object sender, EventArgs e) { }

        private void groupAccount_Enter(object sender, EventArgs e)
        {

        }
    }
        // Replace this line:
   
}
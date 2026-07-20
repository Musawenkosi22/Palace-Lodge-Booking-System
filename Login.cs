
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;


namespace WindowsFormsApp1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try {
            SpeechSynthesizer speaker = new SpeechSynthesizer();

            // Female voice
            speaker.SelectVoiceByHints(VoiceGender.Female);

            
            string connString = ConfigurationManager.ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // NOW INCLUDING staff_id
                    string query = "SELECT staff_id, full_name, Role, status FROM Staff WHERE username=@user AND password=@pass";


                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                // GET STAFF DETAILS
                                int staffID = Convert.ToInt32(rdr["staff_id"]);
                                string fullName = rdr["full_name"].ToString();
                                string role = rdr["Role"].ToString();
                                string status = rdr["status"].ToString();
                                if (role.ToLower() == "receptionist")
                                {
                                    Home.IsReceptionist = true;
                                }
                                else
                                {
                                    Home.IsReceptionist = false;
                                }

                                // ⚠️ BLOCK INACTIVE STAFF
                                if (status == "Deactivated")
                                {
                                    speaker.SpeakAsync(
                                        "Access Denied. The Manager has revoked access for your account for particular reasons. Please contact the Manager for more information.");

                                    MessageBox.Show(
                                        "🚫 Access Denied!\n\n" +
                                        "The Manager has Revoked Access for your Account\n" +
                                        "for particular reasons.\n\n" +
                                        "For more information please get in contact\n" +
                                        "with him/her.",
                                        "Access Revoked",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                                    return;
                                }

                                // STORE GLOBALLY
                                UserSession.StaffID = staffID;
                                UserSession.FullName = fullName;
                                UserSession.Role = role;
                               

                                // SPEAK SUCCESS
                                speaker.SpeakAsync("Access Granted. Welcome " + fullName);

                                MessageBox.Show("Access Granted",
                                    "Granted",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                // IF MDI PARENT EXISTS
                                if (this.MdiParent is Form1 parent)
                                {
                                    parent.ApplyRole(role);
                                    parent.SetLoggedInUser(fullName, role);
                                    parent.OpenForm(new Home());  // ← go straight to Home
                                    return;
                                }

                                // FIND EXISTING MAIN FORM
                                var main = Application.OpenForms.OfType<Form1>().FirstOrDefault();

                                if (main != null)
                                {
                                    main.ApplyRole(role);
                                    main.SetLoggedInUser(fullName, role);
                                    this.Close();
                                    return;
                                }

                                // CREATE MAIN FORM
                                Form1 newMain = new Form1(role);
                                newMain.SetLoggedInUser(fullName, role);
                                newMain.Show();

                                this.Close();
                            }
                            else
                            {
                                // SPEAK ERROR
                                speaker.SpeakAsync("Access Denied, Invalid Username or Password, Please Try Again");

                                MessageBox.Show("Access Denied, Invalid Username or Password, Please Try Again",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                        }
                        }



                    }
            catch (SqlException)
            {
                SpeechSynthesizer speaker = new SpeechSynthesizer();

                // Female voice
                speaker.SelectVoiceByHints(VoiceGender.Female);
                speaker.SpeakAsync(
                    "Unable to connect to the database. Please check your network or if You Connected to Global Protect connection  and Try Again.");

                MessageBox.Show(
                    "Unable to connect to the database.\n\n" +
                    "Possible reasons:\n" +
                    "- No internet/network\n" +
                    "- Global Protect is disconnected\n" +
                    "- SQL Server is offline\n\n" +
                    "Please check your connection and try again.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unexpected Error:\n" + ex.Message,
                    "System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

                
            
        

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '*';
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           
        }

        private void label3_Click(object sender, EventArgs e)
        {
              
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var mainForm = this.MdiParent as Form1;
            if (mainForm != null)
            {
                mainForm.OpenForm(new ForgotPassword());
            }

        }
    }
}

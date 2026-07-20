using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Diagnostics;
using System.IO;
using System.Speech.Synthesis;
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // DOUBLE BUFFER
            this.IsMdiContainer = true;
            this.DoubleBuffered = true;
        }
       
        public void OpenForm(Form childForm)
        {
            foreach (Form form in this.MdiChildren)
            {
                form.Close();
            }

            childForm.StartPosition = FormStartPosition.Manual;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.MdiParent = this;
            childForm.WindowState = FormWindowState.Maximized; // ← ADD THIS

            this.SuspendLayout();
            childForm.Show();
            childForm.Dock = DockStyle.Fill;
            this.ResumeLayout();
        }

        // EXTRA SMOOTHING
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        string message = "👋 WELCOME TO PALACE LODGE HOTEL SYSTEM 👋";
        int index = 0;

        private void OpenPDF(string fileName)
        {
            string path = Path.Combine(Application.StartupPath, "..\\..\\HelpDocs", fileName);

            path = Path.GetFullPath(path);

            if (File.Exists(path))
            {
                MessageBox.Show("You About To be Directed To Pdf Opener Environment...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start(new ProcessStartInfo()
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show("PDF file not found!");
            }
        }


        // New constructor that accepts role and applies menu enabled state immediately
        public Form1(string role) : this()
        {
            ApplyRole(role);
        }

        // Helper to find a ToolStripMenuItem by designer Name from the menuStrip1
        private ToolStripMenuItem FindMenuItem(string name)
        {
            if (menuStrip1 == null) return null;
            return menuStrip1.Items
                             .OfType<ToolStripMenuItem>()
                             .FirstOrDefault(i => string.Equals(i.Name, name, StringComparison.Ordinal));
        }

        // Convenience to safely set Enabled on a menu item by name
        private void SetMenuEnabled(string name, bool enabled)
        {
            var mi = FindMenuItem(name);
            if (mi != null) mi.Enabled = enabled;
        }

        // Public method called by Login to set menus based on role
        public void ApplyRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                SetAllMenusEnabled(false);
                SetMenuEnabled("accesscontrolmenu", true);
                SetMenuEnabled("logoutToolStripMenuItem", false);
                SetMenuEnabled("signOutToolStripMenuItem", false);
                return;
            }

            string r = role.Trim().ToLowerInvariant();
            SetAllMenusEnabled(false);

            // ← ADD THESE LINES — reset ALL visibility before applying role
            managToolStripMenuItem.Visible = true;
            reportsmenu.Visible = true;
            manageStaffToolStripMenuItem.Visible = true;
            manageBookingsToolStripMenuItem.Visible = true;

            SetMenuEnabled("accesscontrolmenu", false);
            SetMenuEnabled("logoutToolStripMenuItem", true);
            SetMenuEnabled("signOutToolStripMenuItem", true);

            var signOutMi = FindMenuItem("signOutToolStripMenuItem");
            if (signOutMi != null) signOutMi.Visible = true;

            switch (r)
            {
                case "receptionist":
                    SetMenuEnabled("manageGuestToolStripMenuItem", true);
                    SetMenuEnabled("manageBookingsToolStripMenuItem", true);
                    managToolStripMenuItem.Visible = false;
                    reportsmenu.Visible = false;
                    manageStaffToolStripMenuItem.Visible = false;
                    Home.IsReceptionist = true;

                    break;

                case "manager":
                    SetMenuEnabled("manageGuestToolStripMenuItem", true);
                    SetMenuEnabled("reportsmenu", true);
                    SetMenuEnabled("manageStaffToolStripMenuItem", true);
                    SetMenuEnabled("managToolStripMenuItem", true);
                    manageBookingsToolStripMenuItem.Visible = false;
                    Home.IsReceptionist = false;
                  
                    break;

                default:
                    Home.IsReceptionist = false;
                    SetAllMenusEnabled(true);
                    break;
            }
        }

        private void SetAllMenusEnabled(bool enabled)
        {
            // Use names that match the designer declarations
            SetMenuEnabled("accesscontrolmenu", enabled);
            SetMenuEnabled("manageGuestToolStripMenuItem", enabled);
            SetMenuEnabled("managToolStripMenuItem", enabled);
            SetMenuEnabled("reportsmenu", enabled);
            SetMenuEnabled("manageBookingsToolStripMenuItem", enabled);
            SetMenuEnabled("manageStaffToolStripMenuItem", enabled);
            SetMenuEnabled("logoutToolStripMenuItem", enabled);
            SetMenuEnabled("signOutToolStripMenuItem", enabled);
        }

        private void managToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageGuestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new Home());
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new Login());
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initial state: reset menus to logged-out/default state
            ResetMenusToLoggedOutState();
        }

        // Reset top-level menus to the default "logged out" state:
        // - all top-level menus visible (designer default)
        // - all disabled except the Access Control menu
        // - logout menu hidden/disabled
        private void ResetMenusToLoggedOutState()
        {
            
            accesscontrolmenu.Visible = true;
            manageGuestToolStripMenuItem.Visible = true;
            managToolStripMenuItem.Visible = true;
            reportsmenu.Visible = true;
            manageBookingsToolStripMenuItem.Visible = true;
            manageStaffToolStripMenuItem.Visible = true; 
            signOutToolStripMenuItem.Visible = true;
            Home.IsReceptionist = false;

            SetAllMenusEnabled(false);
            SetMenuEnabled("accesscontrolmenu", true);
            SetMenuEnabled("logoutToolStripMenuItem", false);
            SetMenuEnabled("signOutToolStripMenuItem", false);

            ClearLoggedInUserDisplay();
        }


        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // When logout is clicked, show message, close any MDI children and show the login form

            DialogResult exit = MessageBox.Show("Are You Sure You Want To log Out", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (exit == DialogResult.Yes)
            {
                SpeechSynthesizer voice = new SpeechSynthesizer();


                voice.SelectVoiceByHints(VoiceGender.Female);


                voice.Rate = -1;


                voice.Volume = 100;

                voice.Speak("System shutting down. Goodbye");

                Application.Exit();
                //  MessageBox.Show("Are You", "Logged out", MessageBoxButtons.YesNo, MessageBoxIcon.Information);


                //// Close all open MDI children
                //foreach (Form child in this.MdiChildren)
                //{
                //    child.Close();
                //}

                //// Reset UI to the logged-out default state so it's like starting fresh
                //ResetMenusToLoggedOutState();

                //// Show login as MDI child so the user can log in again
                //var login = new Login();
                //login.MdiParent = this;
                //login.WindowState = FormWindowState.Maximized;
                //login.Show();
            }
        }

        private void makeBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new Receptionist());
        }

        // Public helper to display the logged in user (full name and role) on the MDI parent.
        // This tries a few common UI element names (status strip label, labels) and falls back to setting the Form's title.
        public void SetLoggedInUser(string fullName, string role)
        {
            string display = string.IsNullOrWhiteSpace(fullName) ? $"Role: {role}" : $"{fullName} ({role})";

            // Try to find a ToolStripStatusLabel on a StatusStrip
            var statusStrip = this.Controls.Find("statusStrip1", true).FirstOrDefault() as StatusStrip;
            if (statusStrip != null)
            {
                // common names used in designers
                string[] possibleNames = { "toolStripStatusLabelUser", "toolStripStatusLabel1", "toolStripStatusLabelLoggedIn" };
                foreach (string name in possibleNames)
                {
                    var item = statusStrip.Items.OfType<ToolStripItem>().FirstOrDefault(i => string.Equals(i.Name, name, StringComparison.Ordinal));
                    if (item != null)
                    {
                        item.Text = display;
                        return;
                    }
                }

                // if no named status label found, set first label if available
                var firstLabel = statusStrip.Items.OfType<ToolStripStatusLabel>().FirstOrDefault();
                if (firstLabel != null)
                {
                    firstLabel.Text = display;
                    return;
                }
            }

            // Try to find a plain Label control on the form (common names)
            string[] labelNames = { "lblLoggedIn", "lblUser", "labelUser", "lblUserName" };
            foreach (string name in labelNames)
            {
                var ctrl = this.Controls.Find(name, true).FirstOrDefault() as Label;
                if (ctrl != null)
                {
                    ctrl.Text = display;
                    return;
                }
            }

            // Fallback: include user info in the form title
            this.Text = $"Hotel System - {display}";
        }

        private void ClearLoggedInUserDisplay()
        {
            // Clear status strip label if present
            var statusStrip = this.Controls.Find("statusStrip1", true).FirstOrDefault() as StatusStrip;
            if (statusStrip != null)
            {
                var firstLabel = statusStrip.Items.OfType<ToolStripStatusLabel>().FirstOrDefault();
                if (firstLabel != null) firstLabel.Text = string.Empty;
            }

            // Clear common label names
            string[] labelNames = { "lblLoggedIn", "lblUser", "labelUser", "lblUserName" };
            foreach (string name in labelNames)
            {
                var ctrl = this.Controls.Find(name, true).FirstOrDefault() as Label;
                if (ctrl != null) ctrl.Text = string.Empty;
            }

            // Reset title
            this.Text = "Hotel System";
        }

        private void userGuideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPDF("ReceptionistGuide.pdf");
        }

        private void addNewStaffToolStripMenuItem_Click(object sender, EventArgs e)
        {
                 OpenForm(new registerstaff());

        }

        private void addRoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new addroom());

        }

        private void updateRoomToolStripMenuItem_Click(object sender, EventArgs e)
        {         
           OpenForm(new updateroom());

        }

        private void dailyReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new dailyreport());

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (index < message.Length)
            {
                WELLCOME.Text += message[index];
                index++;
            }
            else
            {
                timer1.Stop();

                Timer hideTimer = new Timer();
                hideTimer.Interval = 500;

                hideTimer.Tick += (s, ev) =>
                {
                    WELLCOME.Visible = false;
                    hideTimer.Stop();
                };

                hideTimer.Start();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult close = MessageBox.Show(
         "Are You Sure You Want To Shutdown The System",
         "End",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question);

            if (close == DialogResult.Yes)
            {
                SpeechSynthesizer voice = new SpeechSynthesizer();


                voice.SelectVoiceByHints(VoiceGender.Female);


                voice.Rate = -1;


                voice.Volume = 100;

                voice.Speak("System shutting down. Goodbye");

                Application.Exit();
            }
        }

        private void updateStaffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new updatestaff());
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void managerGuideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPDF("ManagerGuide.pdf");
        }

        private void WELLCOME_Click(object sender, EventArgs e)
        {

        }

        private void manageAccessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ManageAccess());
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Are You Sure You Want To Sign Out?",
       "Sign Out",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ResetMenusToLoggedOutState();

                // Close all MDI children first so signing out screen is visible
                foreach (Form child in this.MdiChildren)
                    child.Close();

                SigningOut signingOut = new SigningOut();
                signingOut.FormClosed += (s, ev) =>
                {
                    OpenForm(new Login());
                };
                signingOut.ShowDialog(); 
            }
        }

        private void manageBookingsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void roomsNeedCleaningToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new CleaningSchedule());
        }
    }
}

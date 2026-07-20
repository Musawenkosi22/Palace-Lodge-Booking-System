using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ManageAccess : Form
    {
        // REPLACE WITH THIS
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"].ConnectionString;


        public ManageAccess()
        {
            InitializeComponent();
            BuildListView();
            LoadStaff();

            // Buttons disabled until a staff member is selected
            btnGrant.Enabled = false;
            btnRevoke.Enabled = false;

            // Wire up selection changed event
            lvStaff.SelectedIndexChanged += LvStaff_SelectedIndexChanged;
        }
        private void BuildListView()
        {
            lvStaff.View = View.Details;
            lvStaff.FullRowSelect = true;
            lvStaff.GridLines = true;
            lvStaff.MultiSelect = false;

            lvStaff.Columns.Add("Staff ID", 80);
            lvStaff.Columns.Add("Full Name", 180);
            lvStaff.Columns.Add("Role", 120);
            lvStaff.Columns.Add("Username", 130);
            lvStaff.Columns.Add("Status", 100);
        }
        // ────────────────────────────────────────────────
        //  Load all non-Manager staff from DB
        // ────────────────────────────────────────────────
        private void LoadStaff()
        {
            lvStaff.Items.Clear();
            btnGrant.Enabled = false;
            btnRevoke.Enabled = false;

            string query = @"SELECT staff_id, full_name, role, username, status
                 FROM Staff
                 WHERE role IN ('Manager', 'Receptionist')
                 ORDER BY full_name";

            try
            {
                using (var con = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var item = new ListViewItem(rdr["staff_id"].ToString());
                            item.SubItems.Add(rdr["full_name"].ToString());
                            item.SubItems.Add(rdr["role"].ToString());
                            item.SubItems.Add(rdr["username"].ToString());
                            item.SubItems.Add(rdr["status"].ToString());

                            // Green = Active, Red = Inactive
                            item.BackColor = rdr["status"].ToString() == "Active"
                                ? Color.FromArgb(220, 255, 220)
                                : Color.FromArgb(255, 220, 220);

                            item.Tag = rdr["staff_id"].ToString();
                            lvStaff.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading staff: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ────────────────────────────────────────────────
        //  When a row is selected — enable the correct button
        //  based on the staff member's current status
        // ────────────────────────────────────────────────
        private void LvStaff_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvStaff.SelectedItems.Count == 0)
            {
                btnGrant.Enabled = false;
                btnRevoke.Enabled = false;
                return;
            }

            string status = lvStaff.SelectedItems[0].SubItems[4].Text;

            if (status == "Active")
            {
                // Active staff — only Revoke makes sense
                btnRevoke.Enabled = true;
                btnGrant.Enabled = false;
            }
            else
            {
                // Inactive staff — only Grant makes sense
                btnGrant.Enabled = true;
                btnRevoke.Enabled = false;
            }
        }
        private void SetAccess(string newStatus)
        {
            if (lvStaff.SelectedItems.Count == 0) return;

            var selected = lvStaff.SelectedItems[0];
            string staffId = selected.Tag.ToString();
            string name = selected.SubItems[1].Text;
            string action = newStatus == "Active" ? "GRANT access to" : "REVOKE access from";

            var confirm = MessageBox.Show(
                $"Are you sure you want to {action} {name}?",
                "Confirm Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var con = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand(
                    "UPDATE Staff SET status = @Status WHERE staff_id = @ID", con))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@ID", staffId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                string msg = newStatus == "Active"
     ? $"✅ {name} has been Successfully Granted Access.\nThey can now log into the system."
     : $"🚫 {name} has been Successfully Revoked Access.\nThey will no longer be able to log in.";

                MessageBox.Show(msg, "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadStaff(); // refresh list
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ManageAccess_Load(object sender, EventArgs e)
        {

        }

        private void btnGrant_Click(object sender, EventArgs e)
        {
            SetAccess("Active");
        }

        private void btnRevoke_Click(object sender, EventArgs e)
        {
            SetAccess("Deactivated");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadStaff();
        }

        private void lvStaff_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}

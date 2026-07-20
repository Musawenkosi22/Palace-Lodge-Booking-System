using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    public partial class updatestaff : Form
    {
        // suppress selection-changed while binding
        private bool _suppressSelectionChanged = false;

        public updatestaff()
        {
            InitializeComponent();

            // events
            this.Load += updatestaff_Load;

            // ── Comboboxes: separate EDIT vs FILTER behavior ────────────────
            // FILTER ComboBoxes must allow typing / searching -> DropDown
            cmbFilterRole.DropDownStyle = ComboBoxStyle.DropDown;
            cmbFilterCity.DropDownStyle = ComboBoxStyle.DropDown;
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDown;

            // EDIT ComboBoxes should be selection-only -> DropDownList
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProvince.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRace.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // preload edit combos so DropDownList can match values from DB
            cmbRole.Items.AddRange(new object[] { "Manager", "Receptionist", "Cleaner", "Security", "Maintenance", "Chef", "Porter", "Accountant", "Concierge", "Spa Therapist", "Waiter", "Driver" });
            cmbProvince.Items.AddRange(new object[] { "KwaZulu-Natal", "Gauteng", "Western Cape", "Eastern Cape", "Free State", "Limpopo", "Mpumalanga", "North West", "Northern Cape" });
            cmbRace.Items.AddRange(new object[] { "African", "Indian", "White", "Coloured", "Black African", "Other" });
            cmbStatus.Items.AddRange(new object[] { "Active", "Deactivated" });

            // Wire filter events once so filters update grid when changed or typed
            cmbFilterRole.SelectedIndexChanged += FilterControls_Changed;
            cmbFilterRole.TextChanged += FilterControls_Changed;
            cmbFilterCity.SelectedIndexChanged += FilterControls_Changed;
            cmbFilterCity.TextChanged += FilterControls_Changed;
            cmbFilterStatus.SelectedIndexChanged += FilterControls_Changed;
            cmbFilterStatus.TextChanged += FilterControls_Changed;
            txtSearch.TextChanged += FilterControls_Changed;

            // Ensure the grid selection mode and event hookup so clicks/selects populate controls
            dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.MultiSelect = false;

            // remove then add to avoid duplicate handlers if Designer also wired them
            dgvStaff.CellClick -= dgvStaff_CellClick;
            dgvStaff.CellClick += dgvStaff_CellClick;

            dgvStaff.SelectionChanged -= DgvStaff_SelectionChanged;
            dgvStaff.SelectionChanged += DgvStaff_SelectionChanged;

            // Ensure update button click is wired (in case Designer wiring was removed)
            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            // ── txtSearch: letters and spaces only, no numbers ───────────────
            txtSearch.KeyPress += (s, e) =>
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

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
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                    return;
                }
                if (char.IsDigit(e.KeyChar) && txtContact.Text.Length >= 10)
                    e.Handled = true;
            };
            txtContact.TextChanged += (s, e) =>
            {
                var tb = (TextBox)s;
                var original = tb.Text;
                var digits = new string(original.Where(char.IsDigit).ToArray());
                if (digits.Length > 10) digits = digits.Substring(0, 10);
                if (original == digits) return;
                var caret = tb.SelectionStart;
                tb.Text = digits;
                tb.SelectionStart = Math.Min(caret, tb.Text.Length);
            };

            // ── txtPostal: digits only ───────────────────────────────────────
            txtPostal.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };
            txtPostal.TextChanged += (s, e) =>
            {
                var tb = (TextBox)s;
                var original = tb.Text;
                var digits = new string(original.Where(char.IsDigit).ToArray());
                if (original == digits) return;
                var caret = tb.SelectionStart;
                tb.Text = digits;
                tb.SelectionStart = Math.Min(caret, tb.Text.Length);
            };
        }

        private string GetConnectionString() => Properties.Settings.Default.GroupWst20ConnectionString;

        private void updatestaff_Load(object sender, EventArgs e)
        {
            // Populate filter combos from distinct Staff values
            LoadFilterValues();
            // Initial load
            LoadStaffGrid();
        }

        private void LoadFilterValues()
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();

                    // Roles
                    cmd.CommandText = "SELECT DISTINCT ISNULL(role, '') AS role FROM Staff ORDER BY role";
                    using (var rdr = cmd.ExecuteReader())
                    {
                        cmbFilterRole.Items.Clear();
                        cmbFilterRole.Items.Add("All");
                        while (rdr.Read())
                        {
                            var v = rdr["role"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(v) && !cmbFilterRole.Items.Contains(v)) cmbFilterRole.Items.Add(v);
                        }
                        rdr.Close();
                        cmbFilterRole.SelectedIndex = 0;
                    }

                    // Cities
                    cmd.CommandText = "SELECT DISTINCT ISNULL(city, '') AS city FROM Staff ORDER BY city";
                    using (var rdr = cmd.ExecuteReader())
                    {
                        cmbFilterCity.Items.Clear();
                        cmbFilterCity.Items.Add("All");
                        while (rdr.Read())
                        {
                            var v = rdr["city"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(v) && !cmbFilterCity.Items.Contains(v)) cmbFilterCity.Items.Add(v);
                        }
                        rdr.Close();
                        cmbFilterCity.SelectedIndex = 0;
                    }

                    // Status
                    cmd.CommandText = "SELECT DISTINCT ISNULL([status], '') AS [status] FROM Staff ORDER BY [status]";
                    using (var rdr = cmd.ExecuteReader())
                    {
                        cmbFilterStatus.Items.Clear();
                        cmbFilterStatus.Items.Add("All");
                        while (rdr.Read())
                        {
                            var v = rdr["status"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(v) && !cmbFilterStatus.Items.Contains(v)) cmbFilterStatus.Items.Add(v);
                        }
                        rdr.Close();
                        cmbFilterStatus.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load filters: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            // reload grid based on filters/search
            LoadStaffGrid();
        }

        private void LoadStaffGrid()
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                using (var cmd = conn.CreateCommand())
                {
                    var sql = @"
                    SELECT
                        staff_id,
                        full_name,
                        role,
                        contact,
                        location,
                        email_address,
                        race,
                        postal_code,
                        city,
                        province,
                        username,
                        password,
                        date_registered,
                        [status]
                    FROM Staff
                    WHERE 1=1
                    ";
                    // clear any existing parameters (defensive)
                    cmd.Parameters.Clear();

                    // search by surname: match against full_name (contains)
                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        sql += " AND full_name LIKE @search";
                        cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                    }

                    if (cmbFilterRole.SelectedItem != null && cmbFilterRole.SelectedItem.ToString() != "All")
                    {
                        sql += " AND role = @role";
                        cmd.Parameters.AddWithValue("@role", cmbFilterRole.SelectedItem.ToString());
                    }
                    else if (!string.IsNullOrWhiteSpace(cmbFilterRole.Text) && cmbFilterRole.Text != "All")
                    {
                        // allow typed filter value
                        sql += " AND role = @role";
                        cmd.Parameters.AddWithValue("@role", cmbFilterRole.Text.Trim());
                    }

                    if (cmbFilterCity.SelectedItem != null && cmbFilterCity.SelectedItem.ToString() != "All")
                    {
                        sql += " AND city = @city";
                        cmd.Parameters.AddWithValue("@city", cmbFilterCity.SelectedItem.ToString());
                    }
                    else if (!string.IsNullOrWhiteSpace(cmbFilterCity.Text) && cmbFilterCity.Text != "All")
                    {
                        sql += " AND city = @city";
                        cmd.Parameters.AddWithValue("@city", cmbFilterCity.Text.Trim());
                    }

                    if (cmbFilterStatus.SelectedItem != null && cmbFilterStatus.SelectedItem.ToString() != "All")
                    {
                        sql += " AND [status] = @status";
                        cmd.Parameters.AddWithValue("@status", cmbFilterStatus.SelectedItem.ToString());
                    }
                    else if (!string.IsNullOrWhiteSpace(cmbFilterStatus.Text) && cmbFilterStatus.Text != "All")
                    {
                        sql += " AND [status] = @status";
                        cmd.Parameters.AddWithValue("@status", cmbFilterStatus.Text.Trim());
                    }

                    cmd.CommandText = sql;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);

                        // prevent selection-changed handler while binding
                        _suppressSelectionChanged = true;
                        dgvStaff.DataSource = dt;
                        _suppressSelectionChanged = false;

                        // clear selection so click/select will be deliberate
                        dgvStaff.ClearSelection();

                        // cosmetic adjustments
                        if (dgvStaff.Columns.Contains("staff_id"))
                        {
                            dgvStaff.Columns["staff_id"].HeaderText = "ID";
                            dgvStaff.Columns["staff_id"].ReadOnly = true;
                            dgvStaff.Columns["staff_id"].Visible = true;
                        }
                        if (dgvStaff.Columns.Contains("full_name"))
                        {
                            dgvStaff.Columns["full_name"].HeaderText = "Full Name";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load staff: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // ensure a data row was clicked
            if (e.RowIndex < 0) return;

            // update current cell (ensures CurrentRow is set)
            if (dgvStaff.CurrentCell == null || dgvStaff.CurrentCell.RowIndex != e.RowIndex)
            {
                try
                {
                    dgvStaff.CurrentCell = dgvStaff.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
                }
                catch { /* ignore if column index invalid */ }
            }

            PopulateDetailsFromSelectedRow();
        }

        private void DgvStaff_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionChanged) return;
            // If user navigates rows with keyboard or selection changes, populate too
            if (dgvStaff.SelectedRows.Count > 0 || dgvStaff.CurrentRow != null)
                PopulateDetailsFromSelectedRow();
        }

        private void PopulateDetailsFromSelectedRow()
        {
            DataGridViewRow row = null;

            if (dgvStaff.CurrentRow != null)
                row = dgvStaff.CurrentRow;
            else if (dgvStaff.SelectedRows.Count > 0)
                row = dgvStaff.SelectedRows[0];
            else if (dgvStaff.CurrentCell != null && dgvStaff.Rows.Count > 0)
                row = dgvStaff.Rows[dgvStaff.CurrentCell.RowIndex];

            if (row == null) return;

            try
            {
                txtStaffId.Text = row.Cells["staff_id"].Value?.ToString() ?? string.Empty;
                txtFullName.Text = row.Cells["full_name"].Value?.ToString() ?? string.Empty;
                txtContact.Text = row.Cells["contact"].Value?.ToString() ?? string.Empty;
                txtStreet.Text = row.Cells["location"].Value?.ToString() ?? string.Empty;
                txtCity.Text = row.Cells["city"].Value?.ToString() ?? string.Empty;
                txtPostal.Text = row.Cells["postal_code"].Value?.ToString() ?? string.Empty;
                txtEmail.Text = row.Cells["email_address"].Value?.ToString() ?? string.Empty;
                txtPassword.Text = row.Cells["password"].Value?.ToString() ?? string.Empty;

                // For edit comboboxes: try to select the matching item; if not present, set Text (so value isn't lost)
                var roleVal = row.Cells["role"].Value?.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(roleVal) && cmbRole.Items.Contains(roleVal))
                    cmbRole.SelectedItem = roleVal;
                else
                {
                    cmbRole.SelectedIndex = -1;
                    cmbRole.Text = roleVal;
                }

                var provVal = row.Cells["province"].Value?.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(provVal) && cmbProvince.Items.Contains(provVal))
                    cmbProvince.SelectedItem = provVal;
                else
                {
                    cmbProvince.SelectedIndex = -1;
                    cmbProvince.Text = provVal;
                }

                var raceVal = row.Cells["race"].Value?.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(raceVal) && cmbRace.Items.Contains(raceVal))
                    cmbRace.SelectedItem = raceVal;
                else
                {
                    cmbRace.SelectedIndex = -1;
                    cmbRace.Text = raceVal;
                }

                var statusVal = row.Cells["status"].Value?.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(statusVal) && cmbStatus.Items.Contains(statusVal))
                    cmbStatus.SelectedItem = statusVal;
                else
                {
                    cmbStatus.SelectedIndex = -1;
                    cmbStatus.Text = statusVal;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to populate details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectStaffRowById(int staffId)
        {
            if (dgvStaff.Rows.Count == 0) return;

            foreach (DataGridViewRow r in dgvStaff.Rows)
            {
                if (r.IsNewRow) continue;
                var cell = r.Cells["staff_id"];
                if (cell?.Value == null) continue;
                if (int.TryParse(cell.Value.ToString(), out var id) && id == staffId)
                {
                    dgvStaff.ClearSelection();
                    r.Selected = true;
                    try
                    {
                        dgvStaff.CurrentCell = r.Cells[0];
                    }
                    catch { /* ignore */ }
                    PopulateDetailsFromSelectedRow();
                    break;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStaffId.Text))
            {
                MessageBox.Show("Please select a staff member to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int staffId;
            if (!int.TryParse(txtStaffId.Text, out staffId))
            {
                MessageBox.Show("Invalid staff id.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate inputs before updating
            if (!ValidateAllInputs(out var validationMessage))
            {
                MessageBox.Show(validationMessage, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                    UPDATE Staff
                    SET
                        full_name = @full_name,
                        role = @role,
                        contact = @contact,
                        location = @location,
                        city = @city,
                        province = @province,
                        postal_code = @postal_code,
                        race = @race,
                        email_address = @email_address,
                        [password] = @password,
                        [status] = @status
                    WHERE staff_id = @staff_id
                    ";
                    cmd.Parameters.AddWithValue("@full_name", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem?.ToString() ?? cmbRole.Text ?? string.Empty);
                    cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                    cmd.Parameters.AddWithValue("@location", txtStreet.Text.Trim());
                    cmd.Parameters.AddWithValue("@city", txtCity.Text.Trim());
                    cmd.Parameters.AddWithValue("@province", cmbProvince.SelectedItem?.ToString() ?? cmbProvince.Text ?? string.Empty);
                    cmd.Parameters.AddWithValue("@postal_code", txtPostal.Text.Trim());
                    cmd.Parameters.AddWithValue("@race", cmbRace.SelectedItem?.ToString() ?? cmbRace.Text ?? string.Empty);
                    cmd.Parameters.AddWithValue("@email_address", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem?.ToString() ?? cmbStatus.Text ?? string.Empty);
                    cmd.Parameters.AddWithValue("@staff_id", staffId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        MessageBox.Show("Staff record updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // refresh grid and filters to reflect changes
                        LoadFilterValues();
                        LoadStaffGrid();

                        // re-select updated row and repopulate details so UI reflects saved data
                        SelectStaffRowById(staffId);
                    }
                    else
                    {
                        MessageBox.Show("No record was updated. It may have been removed by another user.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update staff: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStaffId.Text))
            {
                MessageBox.Show("Please select a staff member to deactivate.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int staffId;
            if (!int.TryParse(txtStaffId.Text, out staffId))
            {
                MessageBox.Show("Invalid staff id.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to deactivate this staff member?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Staff SET [status] = @status WHERE staff_id = @staff_id";
                    cmd.Parameters.AddWithValue("@status", "Deactivated");
                    cmd.Parameters.AddWithValue("@staff_id", staffId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        MessageBox.Show("Staff member deactivated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // refresh
                        LoadFilterValues();
                        LoadStaffGrid();
                        // reflect in UI
                        cmbStatus.SelectedItem = "Deactivated";
                        SelectStaffRowById(staffId);
                    }
                    else
                    {
                        MessageBox.Show("No record updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to deactivate staff: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
            // keep existing empty handler
        }

        private void updatestaff_Load_1(object sender, EventArgs e)
        {

        }

        // --- Validation helpers and handlers ---

        private bool ContainsDigits(string s) => !string.IsNullOrEmpty(s) && Regex.IsMatch(s, @"\d");
        private bool ContainsLetters(string s) => !string.IsNullOrEmpty(s) && Regex.IsMatch(s, @"[A-Za-z]");
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }

        private void TxtFullName_Leave(object sender, EventArgs e)
        {
            var text = txtFullName.Text.Trim();
            if (string.IsNullOrWhiteSpace(text) || ContainsDigits(text))
                txtFullName.BackColor = Color.MistyRose;
            else
                txtFullName.BackColor = Color.White;
        }

        private void TxtContact_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allow control keys, digits only
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TxtContact_Leave(object sender, EventArgs e)
        {
            var text = txtContact.Text.Trim();
            if (string.IsNullOrWhiteSpace(text) || ContainsLetters(text))
                txtContact.BackColor = Color.MistyRose;
            else
                txtContact.BackColor = Color.White;
        }

        private void TxtCity_Leave(object sender, EventArgs e)
        {
            var text = txtCity.Text.Trim();
            if (string.IsNullOrWhiteSpace(text) || ContainsDigits(text))
                txtCity.BackColor = Color.MistyRose;
            else
                txtCity.BackColor = Color.White;
        }

        private void TxtPostal_KeyPress(object sender, KeyPressEventArgs e)
        {
            // digits only
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TxtPostal_Leave(object sender, EventArgs e)
        {
            var text = txtPostal.Text.Trim();
            if (string.IsNullOrWhiteSpace(text) || !Regex.IsMatch(text, @"^\d+$"))
                txtPostal.BackColor = Color.MistyRose;
            else
                txtPostal.BackColor = Color.White;
        }

        private void TxtEmail_Leave(object sender, EventArgs e)
        {
            var text = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(text) || !IsValidEmail(text))
                txtEmail.BackColor = Color.MistyRose;
            else
                txtEmail.BackColor = Color.White;
        }

        private bool ValidateAllInputs(out string errorMessage)
        {
            var errors = new List<string>();

            // Full Name
            var full = txtFullName.Text.Trim();
            if (string.IsNullOrWhiteSpace(full))
            {
                errors.Add("Full Name is required.");
                txtFullName.BackColor = Color.MistyRose;
            }
            else if (ContainsDigits(full))
            {
                errors.Add("Full Name must not contain numbers.");
                txtFullName.BackColor = Color.MistyRose;
            }
            else
            {
                txtFullName.BackColor = Color.White;
            }

            // Contact - digits only
            var contact = txtContact.Text.Trim();
            if (string.IsNullOrWhiteSpace(contact))
            {
                errors.Add("Contact is required.");
                txtContact.BackColor = Color.MistyRose;
            }
            else if (ContainsLetters(contact))
            {
                errors.Add("Contact must not contain letters.");
                txtContact.BackColor = Color.MistyRose;
            }
            else
            {
                txtContact.BackColor = Color.White;
            }

            // City
            var city = txtCity.Text.Trim();
            if (string.IsNullOrWhiteSpace(city))
            {
                errors.Add("City is required.");
                txtCity.BackColor = Color.MistyRose;
            }
            else if (ContainsDigits(city))
            {
                errors.Add("City must not contain numbers.");
                txtCity.BackColor = Color.MistyRose;
            }
            else
            {
                txtCity.BackColor = Color.White;
            }

            // Postal
            var postal = txtPostal.Text.Trim();
            if (string.IsNullOrWhiteSpace(postal))
            {
                errors.Add("Postal Code is required.");
                txtPostal.BackColor = Color.MistyRose;
            }
            else if (!Regex.IsMatch(postal, @"^\d+$"))
            {
                errors.Add("Postal Code must contain digits only.");
                txtPostal.BackColor = Color.MistyRose;
            }
            else
            {
                txtPostal.BackColor = Color.White;
            }

            // Email
            var email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                errors.Add("Email is required.");
                txtEmail.BackColor = Color.MistyRose;
            }
            else if (!IsValidEmail(email))
            {
                errors.Add("Email format is invalid. Example: someone@example.com");
                txtEmail.BackColor = Color.MistyRose;
            }
            else
            {
                txtEmail.BackColor = Color.White;
            }

            if (errors.Any())
            {
                errorMessage = string.Join(Environment.NewLine, errors);
                return false;
            }

            errorMessage = null;
            return true;
        }

        private void groupDetails_Enter(object sender, EventArgs e)
        {

        }
    }
}

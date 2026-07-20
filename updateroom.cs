using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.GroupWst20DataSet2TableAdapters;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;

namespace WindowsFormsApp1
{
    public partial class updateroom : Form
    {
        // typed adapter for Room (dataset2) - still useful for other operations
        private readonly RoomTableAdapter _roomAdapter = new RoomTableAdapter();

        // runtime DataTable (we load Room joined with RoomType so price/description/billing_type are available)
        private DataTable _roomsTable;
        private BindingSource _roomsBinding;

        // store original values for update checks
        private int _origRoomNumber;
        private string _origRoomType;
        private int _origCapacity;
        private string _origStatus;


        public updateroom()
        {
            InitializeComponent();

            Load += Updateroom_Load;

            // wire events
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbFilterType.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmbFilterStatus.SelectedIndexChanged += (s, e) => ApplyFilters();
            dgvRooms.SelectionChanged += DgvRooms_SelectionChanged;
            btnUpdate.Click += BtnUpdate_Click;
            cmbRoomType.SelectedIndexChanged += CmbRoomType_SelectedIndexChanged;
            dgvRooms.DataError += (s, e) => e.ThrowException = false;

            // Ensure price/capacity only accept numbers and comma/dot
            txtPrice.KeyPress += TxtNumeric_KeyPress;
            txtCapacity.KeyPress += TxtNumeric_KeyPress;
            txtPrice.TextChanged += TxtNumeric_TextChanged;
            txtCapacity.TextChanged += TxtNumeric_TextChanged;
        }
        private void ClearValidationErrors()
        {

            cmbRoomType.BackColor = SystemColors.Window;
            txtCapacity.BackColor = SystemColors.Window;
            cmbStatus.BackColor = SystemColors.Window;
            txtDescription.BackColor = SystemColors.Window;
        }

        private void SetError(Control control)
        {
            control.BackColor = Color.FromArgb(255, 204, 204); // light red
        }

        private void Updateroom_Load(object sender, EventArgs e)
        {
            if (cmbRoomType.Items.Count == 0)
                cmbRoomType.Items.AddRange(new[] { "Single", "Double", "Deluxe", "Suite" });

            // Add the new fourth status "Unavailable" here so it's selectable and saved to DB
            if (cmbStatus.Items.Count == 0)
                cmbStatus.Items.AddRange(new[] { "Available", "Occupied", "Maintenance", "Unavailable" });
            else if (!cmbStatus.Items.Contains("Unavailable"))
                cmbStatus.Items.Add("Unavailable");

            // Ensure the filter combo includes Unavailable as an option
            if (!cmbFilterStatus.Items.Contains("Unavailable"))
                cmbFilterStatus.Items.Add("Unavailable");

            // billing type and description come from RoomType; make them readonly in this form

            txtDescription.ReadOnly = false;

            if (cmbFilterType.SelectedIndex == -1 && cmbFilterType.Items.Count > 0) cmbFilterType.SelectedIndex = 0;
            if (cmbFilterStatus.SelectedIndex == -1 && cmbFilterStatus.Items.Count > 0) cmbFilterStatus.SelectedIndex = 0;

            LoadAllRooms();
        }

        private void LoadAllRooms()
        {
            try
            {
                // Join Room with RoomType so UI can show price/description/billing_type
                const string sql = @"
                SELECT r.room_number,
                       r.room_type,
                       r.capacity,
                       r.status,
                       rt.room_price AS price,
                       rt.description AS type_description
                     
                FROM Room r
                LEFT JOIN RoomType rt ON r.room_type = rt.room_type
                ORDER BY r.room_number;
                ";

                var connString = Properties.Settings.Default.GroupWst20ConnectionString;
                var dt = new DataTable();
                using (var conn = new SqlConnection(connString))
                using (var da = new SqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }

                _roomsTable = dt;

                // debug distinct values
                try
                {
                    var distinctTypes = _roomsTable.AsEnumerable()
                        .Select(r => (r.Field<string>("room_type") ?? string.Empty).Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(x => x)
                        .ToArray();
                    Debug.WriteLine("Distinct room_type values: " + string.Join(", ", distinctTypes));

                    var distinctStatus = _roomsTable.AsEnumerable()
                        .Select(r => (r.Field<string>("status") ?? string.Empty).Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(x => x)
                        .ToArray();
                    Debug.WriteLine("Distinct status values: " + string.Join(", ", distinctStatus));
                }
                catch { /* ignore */ }

                _roomsBinding = new BindingSource { DataSource = _roomsTable.DefaultView };
                dgvRooms.DataSource = _roomsBinding;

                // Clear previous bindings
                txtRoomNo.DataBindings.Clear();
                cmbRoomType.DataBindings.Clear();
                txtCapacity.DataBindings.Clear();
                cmbStatus.DataBindings.Clear();
                txtDescription.DataBindings.Clear();
                txtPrice.DataBindings.Clear();


                // Bind columns returned by the JOIN
                txtRoomNo.DataBindings.Add("Text", _roomsBinding, "room_number", true, DataSourceUpdateMode.OnPropertyChanged);
                // cmbRoomType.DataBindings.Add("Text", _roomsBinding, "room_type", true, DataSourceUpdateMode.OnPropertyChanged);
                txtCapacity.DataBindings.Add("Text", _roomsBinding, "capacity", true, DataSourceUpdateMode.OnPropertyChanged);
                //   cmbStatus.DataBindings.Add("Text", _roomsBinding, "status", true, DataSourceUpdateMode.OnPropertyChanged);

                if (_roomsTable.Columns.Contains("type_description"))
                    txtDescription.DataBindings.Add("Text", _roomsBinding, "type_description", true, DataSourceUpdateMode.OnPropertyChanged);

                if (_roomsTable.Columns.Contains("price"))
                    txtPrice.DataBindings.Add("Text", _roomsBinding, "price", true, DataSourceUpdateMode.OnPropertyChanged);


                ClearRoomDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // When room type combo changes, load the RoomType info so the UI shows price/description/billing_type
        private void CmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var type = (cmbRoomType.SelectedItem?.ToString() ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(type)) return;
            LoadRoomTypeDetails(type);
        }

        private void LoadRoomTypeDetails(string roomTypeName)
        {
            const string sql = @"
                SELECT rt.room_price, rt.description, r.capacity
                FROM RoomType rt
                LEFT JOIN Room r ON r.room_type = rt.room_type
                WHERE rt.room_type = @room_type;
            ";
            try
            {
                var connString = Properties.Settings.Default.GroupWst20ConnectionString;
                using (var conn = new SqlConnection(connString))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@room_type", roomTypeName);
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            txtPrice.Text = dt.Rows[0]["room_price"]?.ToString() ?? string.Empty;
                            txtDescription.Text = dt.Rows[0]["description"]?.ToString() ?? string.Empty;
                            txtCapacity.Text = dt.Rows[0]["capacity"]?.ToString() ?? string.Empty;
                        }
                        else
                        {
                            txtPrice.Text = string.Empty;
                            txtDescription.Text = string.Empty;
                            txtCapacity.Text = string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("LoadRoomTypeDetails error: " + ex.Message);
            }
        }

        // Apply filters to the DefaultView via BindingSource.Filter
        private void ApplyFilters()
        {
            if (_roomsBinding == null) return;

            string search = (txtSearch.Text ?? string.Empty).Trim().Replace("'", "''");
            string filterType = (cmbFilterType.SelectedItem?.ToString() ?? cmbFilterType.Text ?? "All").Trim().Replace("'", "''");
            string filterStatus = (cmbFilterStatus.SelectedItem?.ToString() ?? cmbFilterStatus.Text ?? "All").Trim().Replace("'", "''");

            var filters = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
                filters.Add($"Convert(room_number, 'System.String') LIKE '%{search}%'");

            if (!string.Equals(filterType, "All", StringComparison.OrdinalIgnoreCase))
                filters.Add($"room_type = '{filterType}'");

            if (!string.Equals(filterStatus, "All", StringComparison.OrdinalIgnoreCase))
                filters.Add($"status = '{filterStatus}'");

            string expr = filters.Count == 0 ? string.Empty : string.Join(" AND ", filters);

            try
            {
                _roomsBinding.Filter = expr;
                ClearRoomDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying filter: " + ex.Message, "Filter Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _roomsBinding.RemoveFilter();
            }
        }

        private void DgvRooms_SelectionChanged(object sender, EventArgs e)
        {
            ClearValidationErrors();

            var drv = _roomsBinding?.Current as DataRowView;
            if (drv == null)
            {
                ClearRoomDetails();
                return;
            }

            int.TryParse(drv["room_number"]?.ToString() ?? "0", out _origRoomNumber);
            _origRoomType = (drv["room_type"] as string ?? string.Empty).Trim();
            int.TryParse(drv["capacity"]?.ToString() ?? "0", out _origCapacity);
            _origStatus = (drv["status"] as string ?? string.Empty).Trim();

            // Manually set combobox selected items — safe with DropDownList style
            cmbRoomType.SelectedItem = cmbRoomType.Items.Cast<object>()
                .FirstOrDefault(i => string.Equals(i.ToString(), _origRoomType, StringComparison.OrdinalIgnoreCase));

            // Add status to list if not already there
            if (!string.IsNullOrWhiteSpace(_origStatus) &&
                !cmbStatus.Items.Cast<object>().Any(i =>
                    string.Equals(i.ToString(), _origStatus, StringComparison.OrdinalIgnoreCase)))
            {
                cmbStatus.Items.Add(_origStatus);
            }

            cmbStatus.SelectedItem = cmbStatus.Items.Cast<object>()
                .FirstOrDefault(i => string.Equals(i.ToString(), _origStatus, StringComparison.OrdinalIgnoreCase));

            // Load price, description, capacity from RoomType table
            if (!string.IsNullOrEmpty(_origRoomType))
                LoadRoomTypeDetails(_origRoomType);
        }

        private void ClearRoomDetails()
        {
            txtRoomNo.Text = string.Empty;
            cmbRoomType.SelectedIndex = -1;
            txtPrice.Text = string.Empty;
            txtCapacity.Text = string.Empty;
            cmbStatus.SelectedIndex = -1;
            txtDescription.Text = string.Empty;

            _origRoomNumber = 0;
            _origRoomType = null;
            _origCapacity = 0;
            _origStatus = null;
        }

        // Update only the Room table (room_type, capacity, status). Price/Description are in RoomType, do not update here.
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            ClearValidationErrors();
            int roomNumber = _origRoomNumber;

            bool isValid = true;
            var errors = new List<string>();

            // Room Type
            string roomType = (cmbRoomType.SelectedItem?.ToString() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(roomType))
            {
                SetError(cmbRoomType);
                errors.Add("• Please select a Room Type.");
                isValid = false;
            }

            // Capacity (read-only, but still validate it has a value)
            if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity))
            {
                SetError(txtCapacity);
                errors.Add("• Capacity is missing. Please select a Room Type first.");
                isValid = false;
            }

            // Status
            string status = (cmbStatus.SelectedItem?.ToString() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(status))
            {
                SetError(cmbStatus);
                errors.Add("• Please select a Status.");
                isValid = false;
            }

            // Description — no numbers allowed
            if (txtDescription.Text.Trim().Any(char.IsDigit))
            {
                SetError(txtDescription);
                errors.Add("• Description must not contain numbers.");
                isValid = false;
            }

            if (!isValid)
            {
                MessageBox.Show(string.Join(Environment.NewLine, errors),
                                "Validation Errors",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (_origRoomNumber == 0)
            {
                MessageBox.Show("No original record selected to update.", "Update",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // === DB Update ===
            const string sql = @"
                UPDATE Room
                SET room_type = @room_type,
                    capacity  = @capacity,
                    status    = @status
                WHERE room_number = @room_number;
            ";

            try
            {
                var connString = Properties.Settings.Default.GroupWst20ConnectionString;
                using (var conn = new SqlConnection(connString))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@room_type", roomType);
                    cmd.Parameters.AddWithValue("@capacity", capacity);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@room_number", _origRoomNumber);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();
                    MessageBox.Show(
                        affected > 0
                            ? "Room updated successfully."
                            : "No rows were updated. The record may have been changed or deleted.",
                        affected > 0 ? "Success" : "Update",
                        MessageBoxButtons.OK,
                        affected > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }

                ClearValidationErrors();
                LoadAllRooms();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating room: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupRoom_Enter(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to Archive this room?", "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {

            }

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtDescription_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Numeric-only handlers for price and capacity
        private void TxtNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (backspace, delete, arrow keys), digits, comma and dot
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void TxtNumeric_TextChanged(object sender, EventArgs e)
        {
            var tb = sender as TextBox;
            if (tb == null) return;

            // Keep digits and decimal/thousand separators (comma and dot).
            // This preserves inputs like "1,800.00" or "1800,00" instead of concatenating digits.
            string cleaned = new string(tb.Text.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray());
            if (tb.Text != cleaned)
            {
                int prevSel = tb.SelectionStart;
                tb.Text = cleaned;
                // restore cursor near previous position
                tb.SelectionStart = Math.Min(prevSel, tb.Text.Length);
            }
        }

        private void updateroom_Load_1(object sender, EventArgs e)
        {
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Block any non-numeric characters instantly
            string cleaned = new string(txtSearch.Text.Where(char.IsDigit).ToArray());
            if (txtSearch.Text != cleaned)
            {
                txtSearch.Text = cleaned;
                txtSearch.SelectionStart = txtSearch.Text.Length; // keep cursor at end
            }

            // Apply the filter
            ApplyFilters();
        }

        private void groupSearch_Enter(object sender, EventArgs e)
        {

        }

        private void lblDescription_Click(object sender, EventArgs e)
        {

        }
    }
}

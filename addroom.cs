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

namespace WindowsFormsApp1
{
    public partial class addroom : Form
    {
        // typed adapter for Room (dataset2)
        private readonly RoomTableAdapter _roomAdapter = new RoomTableAdapter();
        private readonly RoomTypeTableAdapter _roomTypeAdapter = new RoomTypeTableAdapter();

        public addroom()
        {
            InitializeComponent();

            // ── Prevent manual typing in comboboxes ──────────────────────────
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // make room number read-only since we'll generate it automatically
            txtRoomNo.ReadOnly = true;

            // ── Input restrictions ───────────────────────────────────────────

            // txtPrice: numbers and one decimal point only
            txtPrice.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
                // allow only one decimal point
                if (e.KeyChar == '.' && ((TextBox)s).Text.Contains('.'))
                    e.Handled = true;
            };

            // txtCapacity: whole numbers only
            txtCapacity.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };

            // txtDescription: letters and spaces only, no numbers
            txtDescription.KeyPress += (s, e) =>
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            // txtSearch: text only, no numbers
            txtSearch.KeyPress += (s, e) =>
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            // wire buttons
            btnSave.Click += BtnSave_Click;
            btnSearch.Click += BtnSearch_Click;
            btnClear.Click += (s, e) => ClearRoomInputs();

            // auto-fill fields when room type is chosen
            cmbRoomType.SelectedIndexChanged += CmbRoomType_SelectedIndexChanged;

            // load rooms and set next room number
            LoadAllRooms();
            SetNextRoomNumber();
            LoadRoomTypes(); // populate cmbRoomType from RoomType table
        }

        // ── Load room types into the combobox from the RoomType table ────────
        private void LoadRoomTypes()
        {
            try
            {
                var dt = _roomTypeAdapter.GetData(); // typed RoomTypeDataTable
                cmbRoomType.DataSource = dt;
                cmbRoomType.DisplayMember = "room_type";  // column shown to user
                cmbRoomType.ValueMember = "room_type";  // value used in code
                cmbRoomType.SelectedIndex = -1;           // start with nothing selected
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room types: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Auto-fill Price, Capacity and Description when room type changes ──
        private void CmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoomType.SelectedIndex < 0) return;

            try
            {
                string selectedType = cmbRoomType.SelectedValue?.ToString() ?? string.Empty;

                // Get matching row from RoomType table
                var dt = _roomTypeAdapter.GetData();
                var row = dt.FirstOrDefault(r => r.room_type == selectedType);

                if (row != null)
                {
                    txtPrice.Text = row.room_price.ToString("F2");
                    txtDescription.Text = row.description;
                }

                // Get capacity from Room table (use the first room that matches the type)
                var rooms = _roomAdapter.GetData();
                var roomRow = rooms.FirstOrDefault(r => r.room_type == selectedType);
                txtCapacity.Text = roomRow != null ? roomRow.capacity.ToString() : string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room type details: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllRooms()
        {
            try
            {
                var dt = _roomAdapter.GetData();
                dgvRooms.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetNextRoomNumber()
        {
            try
            {
                var dt = _roomAdapter.GetData();
                if (dt == null || dt.Count == 0) return 1;
                return dt.Max(r => r.room_number) + 1;
            }
            catch
            {
                return 1;
            }
        }

        private void SetNextRoomNumber()
        {
            txtRoomNo.Text = GetNextRoomNumber().ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRoomNo.Text.Trim(), out int roomNumber))
            {
                MessageBox.Show("Invalid room number generated.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string roomType = (cmbRoomType.SelectedValue?.ToString() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(roomType))
            {
                MessageBox.Show("Please select a room type.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRoomType.Focus();
                return;
            }

            if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity))
            {
                MessageBox.Show("Capacity could not be determined. Please select a room type.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRoomType.Focus();
                return;
            }

            string status = (cmbStatus.SelectedItem?.ToString() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Please select a status.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return;
            }

            try
            {
                // Duplicate check
                var existing = _roomAdapter.GetData();
                if (existing.Any(r => r.room_number == roomNumber))
                {
                    MessageBox.Show($"Room number {roomNumber} already exists.", "Duplicate",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetNextRoomNumber();
                    return;
                }

                int rows = _roomAdapter.Insert(roomNumber, roomType, capacity, status);
                if (rows > 0)
                {
                    MessageBox.Show("Room saved successfully.", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllRooms();
                    ClearRoomInputs();
                }
                else
                {
                    MessageBox.Show("No rows inserted. Check configuration.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving room: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string search = (txtSearch.Text ?? string.Empty).Trim();
            try
            {
                var dt = _roomAdapter.GetData();

                if (string.IsNullOrWhiteSpace(search))
                {
                    dgvRooms.DataSource = dt;
                    return;
                }

                string expr = $"room_type LIKE '%{search.Replace("'", "''")}%'";
                var found = dt.Select(expr);

                var filtered = dt.Clone();
                foreach (var row in found) filtered.ImportRow(row);

                dgvRooms.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching rooms: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearRoomInputs()
        {
            SetNextRoomNumber();
            cmbRoomType.SelectedIndex = -1;
            txtPrice.Clear();
            txtCapacity.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedIndex = -1;
            cmbRoomType.Focus();
        }

        private void addroom_Load(object sender, EventArgs e)
        {
        }

        private void groupRoomInfo_Enter(object sender, EventArgs e)
        {
        }
    }
}
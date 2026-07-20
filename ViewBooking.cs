using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace WindowsFormsApp1
{
    public partial class ViewBooking : System.Windows.Forms.Form
    {
        private Panel pnlNameBorder;
        private Panel pnlSurnameBorder;
        private Panel pnlEmailBorder;
        private Panel pnlCityBorder;
        private Label lblEmailHint;

        // ── Room number passed from Home checkout card ──
        private string _roomNumber = "";

        public ViewBooking(string roomNumber = "")
        {
            InitializeComponent();
            _roomNumber = roomNumber;
        }

        private void ViewBooking_Load(object sender, EventArgs e)
        {
            this.guestTableAdapter.Fill(this.groupWst20DataSet1.Guest);

            TryWrapTextBoxesForValidation();
            AttachValidationHandlers();

            // ── If opened from checkout card, jump to tabPage1 and load guest ──
            if (!string.IsNullOrEmpty(_roomNumber))
            {
                tabControl1.SelectedTab = tabPage1;
                LoadGuestByRoom(_roomNumber);
            }
        }

        // ══════════════════════════════════════════
        //  LOAD GUEST BY ROOM NUMBER
        // ══════════════════════════════════════════
        private void LoadGuestByRoom(string roomNumber)
        {
            try
            {
                string connString = System.Configuration.ConfigurationManager
                    .ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"]
                    .ConnectionString;

                string sql = @"
            SELECT 
                b.booking_id            AS [Booking #],
                b.status                AS [Status],
                g.guest_id              AS [Guest ID],
                g.first_name            AS [First Name],
                g.last_name             AS [Last Name],
                g.phone_number          AS [Phone],
                g.email_address         AS [Email],
                g.city                  AS [City],
                g.province              AS [Province],
                g.race                  AS [Race],
                g.location              AS [Address],
                g.postal_code           AS [Postal Code],
                br.room_number          AS [Room],
                b.check_in_datetime     AS [Check In],
                b.check_out_datetime    AS [Check Out],
                b.amount                AS [Amount],
                b.payment_method        AS [Payment]
            FROM Booking b
            INNER JOIN BookedRoom br ON b.booking_id = br.booking_id
            INNER JOIN Guest g ON b.guest_id = g.guest_id
            WHERE br.room_number = @room
              AND b.status = 'Confirmed'
            ORDER BY b.check_out_datetime ASC";

                var dt = new DataTable();
                using (var conn = new System.Data.SqlClient.SqlConnection(connString))
                using (var cmd = new System.Data.SqlClient.SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@room", roomNumber);
                    conn.Open();
                    new System.Data.SqlClient.SqlDataAdapter(cmd).Fill(dt);
                }

                // ── Disconnect designer binding and load our data directly ──
                dataGridView1.DataSource = null;
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = dt;
                dataGridView1.AutoResizeColumns();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show($"No confirmed booking found for Room {roomNumber}.",
                        "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading guest: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenReceptionist()
        {
            Receptionist receptionist = new Receptionist();
            receptionist.MdiParent = this.MdiParent;
            receptionist.WindowState = FormWindowState.Maximized;
            receptionist.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            guestTableAdapter.FillBySurname(groupWst20DataSet1.Guest, textBox1.Text);
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            bookingTableAdapter.FillByGuestID(groupWst20DataSet1.Booking,
                Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            guestBindingSource.Filter =
                $"last_name LIKE '%{textBox2.Text}%' OR first_name LIKE '%{textBox2.Text}%'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var invalidFields = ValidateAllFields();

            if (invalidFields.Any())
            {
                string message = "Cannot save. Fix the following fields first:\n"
                    + string.Join("\n", invalidFields);
                MessageBox.Show(message, "Validation error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Validate();
                guestBindingSource?.EndEdit();

                int guestsUpdated = 0;
                if (guestTableAdapter != null)
                    guestsUpdated = guestTableAdapter.Update(this.groupWst20DataSet1.Guest);

                int bookingsUpdated = 0;
                if (bookingTableAdapter != null && this.groupWst20DataSet1.Booking != null)
                    bookingsUpdated = bookingTableAdapter.Update(this.groupWst20DataSet1.Booking);

                MessageBox.Show(
                    $"Save successful. Guests updated: {guestsUpdated}, Bookings updated: {bookingsUpdated}",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                guestTableAdapter?.Fill(this.groupWst20DataSet1.Guest);
                if (bookingTableAdapter != null && this.groupWst20DataSet1.Booking != null)
                    bookingTableAdapter.Fill(this.groupWst20DataSet1.Booking);
            }
            catch (System.Data.DBConcurrencyException)
            {
                MessageBox.Show(
                    "Record conflict detected. Data will be reloaded.",
                    "Concurrency error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                guestTableAdapter?.Fill(this.groupWst20DataSet1.Guest);
                if (bookingTableAdapter != null && this.groupWst20DataSet1.Booking != null)
                    bookingTableAdapter.Fill(this.groupWst20DataSet1.Booking);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving changes: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            guestBindingSource.MovePrevious();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            guestBindingSource.MoveNext();
        }

        private void tabPage1_Click(object sender, EventArgs e) { }

        private void pictureBox2_Click(object sender, EventArgs e) { OpenReceptionist(); }
        private void pictureBox1_Click(object sender, EventArgs e) { OpenReceptionist(); }
        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void dataGridView1_RowHeaderMouseDoubleClick(object sender,
            DataGridViewCellMouseEventArgs e)
        {
            bookingTableAdapter.FillByGuestID(groupWst20DataSet1.Booking,
                Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            guestTableAdapter.FillBySurname(groupWst20DataSet1.Guest, textBox1.Text);
        }

        // ══════════════════════════════════════════
        //  CHECKOUT BUTTON
        // ══════════════════════════════════════════
        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a booking first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── DEBUG: show all column values so we can find correct indexes ──
            string debugInfo = "";
            for (int i = 0; i < dataGridView1.CurrentRow.Cells.Count; i++)
            {
                debugInfo += $"[{i}] = {dataGridView1.CurrentRow.Cells[i].Value}\n";
            }
            MessageBox.Show(debugInfo, "Debug - Column Values");

            string bookingId = dataGridView1.CurrentRow.Cells[0].Value?.ToString();
            string status = dataGridView1.CurrentRow.Cells[1].Value?.ToString();

            if (status == "Checked Out" || status == "Cancelled")
            {
                MessageBox.Show("This booking cannot be checked out.",
                    "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string roomNumber = "";
            string connString = System.Configuration.ConfigurationManager
                .ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"]
                .ConnectionString;

            using (var conn = new System.Data.SqlClient.SqlConnection(connString))
            {
                conn.Open();

                var getRoomCmd = new System.Data.SqlClient.SqlCommand(
                    "SELECT room_number FROM BookedRoom WHERE booking_id = @id", conn);
                getRoomCmd.Parameters.AddWithValue("@id", bookingId);
                roomNumber = getRoomCmd.ExecuteScalar()?.ToString();

                // ── NULL CHECK ──
                if (string.IsNullOrEmpty(roomNumber))
                {
                    MessageBox.Show($"No room found for Booking ID: '{bookingId}'\nCheck the debug info above.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show(
                    $"Check out Booking #{bookingId}? Room {roomNumber} will be flagged for cleaning.",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var updateBooking = new System.Data.SqlClient.SqlCommand(
                    "UPDATE Booking SET status = 'Checked Out' WHERE booking_id = @id", conn);
                updateBooking.Parameters.AddWithValue("@id", bookingId);
                updateBooking.ExecuteNonQuery();

                var updateRoom = new System.Data.SqlClient.SqlCommand(
                    "UPDATE Room SET status = 'Needs Cleaning', cleaning_status = 'Needs Cleaning' WHERE room_number = @room", conn);
                updateRoom.Parameters.AddWithValue("@room", roomNumber);
                updateRoom.ExecuteNonQuery();
            }

            MessageBox.Show($"✅ Room {roomNumber} checked out and flagged for cleaning!",
                "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (!string.IsNullOrEmpty(_roomNumber))
                LoadGuestByRoom(_roomNumber);
            else
                bookingTableAdapter.Fill(this.groupWst20DataSet1.Booking);

            var homeForm = Application.OpenForms.OfType<Home>().FirstOrDefault();
            if (homeForm != null)
                homeForm.RefreshCheckoutCard();
        }

        // ══════════════════════════════════════════
        //  VALIDATION
        // ══════════════════════════════════════════
        private void TryWrapTextBoxesForValidation()
        {
            if (groupBox3 == null) return;

            lblEmailHint = new Label()
            {
                AutoSize = true,
                ForeColor = Color.Red,
                Font = new Font("Microsoft Sans Serif", 9F),
                Text = "Format: someone@example.com",
                Visible = false
            };

            pnlNameBorder = WrapTextBoxWithBorderPanel(txtName);
            pnlSurnameBorder = WrapTextBoxWithBorderPanel(txtSurname);
            pnlEmailBorder = WrapTextBoxWithBorderPanel(txtEmail);
            pnlCityBorder = WrapTextBoxWithBorderPanel(txtCity);

            if (pnlEmailBorder != null)
            {
                lblEmailHint.Location = new Point(
                    pnlEmailBorder.Right + 8,
                    pnlEmailBorder.Top + Math.Max(0, (pnlEmailBorder.Height - lblEmailHint.Height) / 2));
                groupBox3.Controls.Add(lblEmailHint);
                lblEmailHint.BringToFront();
            }
        }

        private Panel WrapTextBoxWithBorderPanel(TextBox txt)
        {
            if (txt == null || txt.Parent == null) return null;

            var originalParent = txt.Parent as Control;
            var originalLocation = txt.Location;
            var originalSize = txt.Size;
            var originalAnchor = txt.Anchor;
            var originalTabIndex = txt.TabIndex;

            originalParent.Controls.Remove(txt);

            Panel outer = new Panel()
            {
                Location = originalLocation,
                Size = originalSize,
                BackColor = SystemColors.ControlDark,
                Padding = new Padding(2),
                Anchor = originalAnchor
            };

            Panel inner = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Window
            };

            txt.Dock = DockStyle.Fill;
            txt.Location = new Point(0, 0);
            txt.Margin = new Padding(0);
            txt.TabIndex = originalTabIndex;

            inner.Controls.Add(txt);
            outer.Controls.Add(inner);
            originalParent.Controls.Add(outer);
            outer.BringToFront();

            return outer;
        }

        private void AttachValidationHandlers()
        {
            if (txtName != null)
            {
                txtName.Leave += (s, e) => ValidateNoDigits(txtName, pnlNameBorder);
                txtName.TextChanged += (s, e) => ClearErrorIfNoDigits(txtName, pnlNameBorder);
            }
            if (txtSurname != null)
            {
                txtSurname.Leave += (s, e) => ValidateNoDigits(txtSurname, pnlSurnameBorder);
                txtSurname.TextChanged += (s, e) => ClearErrorIfNoDigits(txtSurname, pnlSurnameBorder);
            }
            if (txtCity != null)
            {
                txtCity.Leave += (s, e) => ValidateNoDigits(txtCity, pnlCityBorder);
                txtCity.TextChanged += (s, e) => ClearErrorIfNoDigits(txtCity, pnlCityBorder);
            }
            if (txtEmail != null)
            {
                txtEmail.Leave += (s, e) => ValidateEmail(txtEmail, pnlEmailBorder);
                txtEmail.TextChanged += (s, e) => ClearEmailErrorIfValid(txtEmail, pnlEmailBorder);
            }
        }

        private void ValidateNoDigits(TextBox txt, Panel borderPanel)
        {
            if (txt == null || borderPanel == null) return;
            SetBorderError(borderPanel, txt.Text.Any(char.IsDigit));
        }

        private void ClearErrorIfNoDigits(TextBox txt, Panel borderPanel)
        {
            if (txt == null || borderPanel == null) return;
            if (!txt.Text.Any(char.IsDigit)) SetBorderError(borderPanel, false);
        }

        private void ValidateEmail(TextBox txt, Panel borderPanel)
        {
            if (txt == null || borderPanel == null) return;
            bool isValid = IsValidEmail(txt.Text?.Trim() ?? string.Empty);
            SetBorderError(borderPanel, !isValid);
            if (lblEmailHint != null) lblEmailHint.Visible = !isValid;
        }

        private void ClearEmailErrorIfValid(TextBox txt, Panel borderPanel)
        {
            if (txt == null || borderPanel == null) return;
            if (IsValidEmail(txt.Text?.Trim() ?? string.Empty))
            {
                SetBorderError(borderPanel, false);
                if (lblEmailHint != null) lblEmailHint.Visible = false;
            }
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private void SetBorderError(Panel borderPanel, bool isError)
        {
            if (borderPanel == null) return;
            borderPanel.BackColor = isError ? Color.Red : SystemColors.ControlDark;
        }

        private string[] ValidateAllFields()
        {
            var errors = new List<string>();

            if (txtName == null || string.IsNullOrWhiteSpace(txtName.Text))
            { errors.Add("First Name (required)"); SetBorderError(pnlNameBorder, true); }

            if (txtSurname == null || string.IsNullOrWhiteSpace(txtSurname.Text))
            { errors.Add("Last Name (required)"); SetBorderError(pnlSurnameBorder, true); }

            if (txtEmail == null || string.IsNullOrWhiteSpace(txtEmail.Text))
            { errors.Add("Email (required)"); SetBorderError(pnlEmailBorder, true); }

            if (txtCity == null || string.IsNullOrWhiteSpace(txtCity.Text))
            { errors.Add("City (required)"); SetBorderError(pnlCityBorder, true); }

            if (txtLocation != null && string.IsNullOrWhiteSpace(txtLocation.Text))
                errors.Add("Street Name / Location (required)");

            if (txtNumber != null && !txtNumber.MaskFull)
                errors.Add("Phone Number (incomplete)");

            if (txtPostal != null && !txtPostal.MaskFull)
                errors.Add("Postal Code (incomplete)");

            if (comboBox1 != null && string.IsNullOrWhiteSpace(comboBox1.Text))
                errors.Add("Race (select one)");

            if (comboBox2 != null && string.IsNullOrWhiteSpace(comboBox2.Text))
                errors.Add("Province (select one)");

            if (txtName != null && txtName.Text.Any(char.IsDigit))
            { errors.Add("First Name (no digits allowed)"); SetBorderError(pnlNameBorder, true); }

            if (txtSurname != null && txtSurname.Text.Any(char.IsDigit))
            { errors.Add("Last Name (no digits allowed)"); SetBorderError(pnlSurnameBorder, true); }

            if (txtCity != null && txtCity.Text.Any(char.IsDigit))
            { errors.Add("City (no digits allowed)"); SetBorderError(pnlCityBorder, true); }

            if (txtEmail != null && !IsValidEmail(txtEmail.Text?.Trim() ?? string.Empty))
            {
                errors.Add("Email (invalid format)");
                SetBorderError(pnlEmailBorder, true);
                if (lblEmailHint != null) lblEmailHint.Visible = true;
            }

            if (!errors.Any(err => err.StartsWith("First Name"))) SetBorderError(pnlNameBorder, false);
            if (!errors.Any(err => err.StartsWith("Last Name"))) SetBorderError(pnlSurnameBorder, false);
            if (!errors.Any(err => err.StartsWith("City"))) SetBorderError(pnlCityBorder, false);
            if (!errors.Any(err => err.StartsWith("Email")))
            {
                SetBorderError(pnlEmailBorder, false);
                if (lblEmailHint != null) lblEmailHint.Visible = false;
            }

            return errors.ToArray();
        }
    }
}
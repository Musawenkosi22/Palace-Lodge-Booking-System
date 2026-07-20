using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.GroupWst20DataSet1TableAdapters;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;




namespace WindowsFormsApp1
{
    public partial class MakeBooking : Form
    {
        public string StaffID { get; set; }

        // Panels used as colourable borders around textboxes
        private Panel pnlNameBorder;
        private Panel pnlSurnameBorder;
        private Panel pnlEmailBorder;
        private Panel pnlCityBorder;

        // Email hint label
        private Label lblEmailHint;

        public MakeBooking()
        {
            InitializeComponent();
        }

        private void GenerateBookingSlip(int bookingId, string guestName, string roomNumber,
            DateTime checkIn, DateTime checkOut, decimal amountExclVAT,
            string paymentMethod, string staffName)
        {
            decimal vat = amountExclVAT * 0.15m;
            decimal totalAmount = amountExclVAT + vat;

            // SAVE PDF DIALOG
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF Files|*.pdf";
            saveDialog.FileName = $"Booking_BK{bookingId:D5}";
            saveDialog.Title = "Save Booking Slip";

            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            string filePath = saveDialog.FileName;

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                iTextSharp.text.Document doc = new iTextSharp.text.Document(
                    iTextSharp.text.PageSize.A6, 30, 30, 30, 30);

                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                // FONTS
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
                var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9);
                var totalFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);

                // TITLE
                var title = new Paragraph("Palace Lodge", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                var subtitle = new Paragraph("Official Booking Slip", normalFont);
                subtitle.Alignment = Element.ALIGN_CENTER;
                subtitle.SpacingAfter = 10f;
                doc.Add(subtitle);

                // DIVIDER
                var line = new Paragraph("------------------------------------------------------------------------------", normalFont);
                line.Alignment = Element.ALIGN_CENTER;
                doc.Add(line);

                // BOOKING DETAILS TABLE
                PdfPTable table = new PdfPTable(2);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 45f, 55f });
                table.SpacingBefore = 8f;
                table.SpacingAfter = 8f;

                // HELPER to add rows
                void AddRow(string label, string value, bool bold = false)
                {
                    var labelCell = new PdfPCell(new Phrase(label, headerFont));
                    labelCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    labelCell.PaddingBottom = 4f;

                    var valueCell = new PdfPCell(new Phrase(value, bold ? boldFont : normalFont));
                    valueCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    valueCell.PaddingBottom = 4f;

                    table.AddCell(labelCell);
                    table.AddCell(valueCell);
                }

                AddRow("Booking Ref:", $"#BK-{bookingId:D5}");
                AddRow("Guest Name:", guestName);
                AddRow("Room Number:", roomNumber);
                AddRow("Check-in:", checkIn.ToString("dd MMM yyyy HH:mm"));
                AddRow("Check-out:", checkOut.ToString("dd MMM yyyy HH:mm"));
                AddRow("Payment:", paymentMethod);
                AddRow("Served by:", staffName);
                AddRow("Printed:", DateTime.Now.ToString("dd MMM yyyy HH:mm"));

                doc.Add(table);

                // DIVIDER
                doc.Add(new Paragraph("------------------------------------------------------------------------------", normalFont));

                // AMOUNT TABLE
                PdfPTable amountTable = new PdfPTable(2);
                amountTable.WidthPercentage = 100;
                amountTable.SetWidths(new float[] { 55f, 45f });
                amountTable.SpacingBefore = 6f;

                void AddAmountRow(string label, string value, bool isTotal = false)
                {
                    var f = isTotal ? totalFont : normalFont;
                    var lf = isTotal ? totalFont : headerFont;

                    var lCell = new PdfPCell(new Phrase(label, lf));
                    lCell.Border = isTotal ? iTextSharp.text.Rectangle.TOP_BORDER : iTextSharp.text.Rectangle.NO_BORDER;
                    lCell.PaddingTop = isTotal ? 6f : 2f;
                    lCell.PaddingBottom = 4f;

                    var vCell = new PdfPCell(new Phrase(value, f));
                    vCell.Border = isTotal ? iTextSharp.text.Rectangle.TOP_BORDER : iTextSharp.text.Rectangle.NO_BORDER;
                    vCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    vCell.PaddingTop = isTotal ? 6f : 2f;
                    vCell.PaddingBottom = 4f;

                    amountTable.AddCell(lCell);
                    amountTable.AddCell(vCell);
                }

                AddAmountRow("Amount (excl. VAT):", $"R {amountExclVAT:F2}");
                AddAmountRow("VAT (15%):", $"R {vat:F2}");
                AddAmountRow("TOTAL AMOUNT:", $"R {totalAmount:F2}", isTotal: true);

                doc.Add(amountTable);

                // FOOTER
                doc.Add(new Paragraph(" "));
                var footer = new Paragraph("Thank you for your booking!", normalFont);
                footer.Alignment = Element.ALIGN_CENTER;
                doc.Add(footer);

                doc.Close();
            }

            // SHOW PDF ON SCREEN
            System.Diagnostics.Process.Start(filePath);

            MessageBox.Show($"Booking slip saved and opened!\nRef: #BK-{bookingId:D5}",
                "Slip Generated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void MakeBooking_Load(object sender, EventArgs e)
        {
            // Optionally preload guests
            // this.guestTableAdapter.Fill(this.groupWst20DataSet1.Guest);
            // Wire automatic amount calculation for tabPage5 (Make Booking)
            WireAmountCalculationForMakeBooking();

            // Wrap the four textboxes with colourable border panels and add email hint label
            TryWrapTextBoxesForValidation();
            AttachValidationHandlers();
        }

        // -----------------------------
        // Amount calculation for MakeBooking (tabPage5)
        // -----------------------------
        private T FindCtrl<T>(string name) where T : Control
        {
            var matches = this.Controls.Find(name, true);
            if (matches != null && matches.Length > 0) return matches[0] as T;
            return null;
        }

        private void OpenReceptionist()
        {
            Receptionist receptionist = new Receptionist();

            receptionist.MdiParent = this.MdiParent;
            receptionist.WindowState = FormWindowState.Maximized;

            receptionist.Show();
        }

        private void WireAmountCalculationForMakeBooking()
        {
            var cmbRoomType = FindCtrl<ComboBox>("comboBox5") ?? FindCtrl<ComboBox>("cmbRoomType");
            var dtpCheckIn = FindCtrl<DateTimePicker>("CheckinDateTime");
            var dtpCheckOut = FindCtrl<DateTimePicker>("CheckoutDateTime");
            var txtAmount = FindCtrl<TextBox>("txtAmount");

            if (cmbRoomType != null)
                cmbRoomType.SelectedIndexChanged += (s, e) =>
                    RecalculateMakeBookingAmount(cmbRoomType, dtpCheckIn, dtpCheckOut, txtAmount);

            if (dtpCheckIn != null)
                dtpCheckIn.ValueChanged += (s, e) =>
                    RecalculateMakeBookingAmount(cmbRoomType, dtpCheckIn, dtpCheckOut, txtAmount);

            if (dtpCheckOut != null)
                dtpCheckOut.ValueChanged += (s, e) =>
                    RecalculateMakeBookingAmount(cmbRoomType, dtpCheckIn, dtpCheckOut, txtAmount);

            // calculate on load
            RecalculateMakeBookingAmount(cmbRoomType, dtpCheckIn, dtpCheckOut, txtAmount);
        }
        private void RecalculateMakeBookingAmount(ComboBox cmbRoomType,
    DateTimePicker dtpCheckIn,
    DateTimePicker dtpCheckOut,
    TextBox txtAmount)
        {
            if (txtAmount == null || dtpCheckIn == null || dtpCheckOut == null) return;

            string roomType = cmbRoomType?.SelectedItem?.ToString()
                           ?? cmbRoomType?.Text
                           ?? string.Empty;

            decimal perNight = 0m;
            switch (roomType.Trim().ToLowerInvariant())
            {
                case "single": perNight = 450m; break;
                case "double": perNight = 750m; break;
                case "deluxe": perNight = 1100m; break;
                case "suite": perNight = 1800m; break;
                default: txtAmount.Text = "0.00"; return;
            }

            DateTime checkIn = dtpCheckIn.Value;
            DateTime checkOut = dtpCheckOut.Value;

            if (checkOut <= checkIn) { txtAmount.Text = "0.00"; return; }

            int nights = (checkOut.Date - checkIn.Date).Days;
            if (nights < 1) nights = 1;

            txtAmount.Text = (nights * perNight).ToString("F2");
        }
        // When room type changes, load available rooms into comboBox3
        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox5?.SelectedItem == null) return;
            string selectedType = comboBox5.SelectedItem.ToString();
            LoadRoomsByType(selectedType);
        }

        /// <summary>
        /// Loads available room numbers for the given room type into the room number combo box.
        /// SQL: SELECT room_number FROM Room WHERE room_type = @type AND status = 'Available'
        /// </summary>
        private void LoadRoomsByType(string roomType)
        {
            comboBox3.Items.Clear();
            comboBox3.Text = string.Empty;

            const string sql = @"SELECT room_number FROM Room WHERE room_type = @type AND status = 'Available' ORDER BY room_number";
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@type", roomType);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            comboBox3.Items.Add(rdr[0].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            guestTableAdapter.FillBySurname(groupWst20DataSet1.Guest, txtSearch.Text);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Ensure validation logic runs so border panels reflect current state
            ValidateNoDigits(txtName, pnlNameBorder);
            ValidateNoDigits(txtSurname, pnlSurnameBorder);
            ValidateNoDigits(txtCity, pnlCityBorder);
            ValidateEmail(txtEmail, pnlEmailBorder);

            // Required fields check (unchanged)
            if (string.IsNullOrWhiteSpace(txtPostal.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSurname.Text) || string.IsNullOrWhiteSpace(txtNumber.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtCity.Text) || comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent insert if any validation panels are showing an error (red)
            var invalidFields = new List<string>();
            if (pnlNameBorder != null && pnlNameBorder.BackColor == Color.Red) invalidFields.Add("Name");
            if (pnlSurnameBorder != null && pnlSurnameBorder.BackColor == Color.Red) invalidFields.Add("Surname");
            if (pnlEmailBorder != null && pnlEmailBorder.BackColor == Color.Red) invalidFields.Add("Email");
            if (pnlCityBorder != null && pnlCityBorder.BackColor == Color.Red) invalidFields.Add("City");

            if (invalidFields.Count > 0)
            {
                MessageBox.Show("Please correct the following fields (shown in red): " + string.Join(", ", invalidFields),
                    "Validation error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // All validations passed — proceed to insert
            guestTableAdapter.InsertQueryNewGuest(txtName.Text, txtSurname.Text, txtNumber.Text, txtEmail.Text, txtCity.Text, comboBox2.Text, comboBox1.Text, txtLocation.Text, txtPostal.Text);
            MessageBox.Show("Guest Registered Successfully");
            guestTableAdapter.Fill(this.groupWst20DataSet1.Guest);
            txtName.Clear(); txtSurname.Clear(); txtNumber.Clear(); txtEmail.Clear(); txtCity.Clear(); txtLocation.Clear();
            tabControl1.SelectedIndex = 0;
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tabControl1.SelectedIndex = 2;
            Guest_id.Text = "GuestID:" + dataGridView1.CurrentRow.Cells[0].Value.ToString() + "  ";
            Guest_name.Text = "Name: " + dataGridView1.CurrentRow.Cells[1].Value.ToString() + "  ";
            Guest_Surname.Text = "Surname: " + dataGridView1.CurrentRow.Cells[2].Value.ToString() + "  ";
            email.Text = "Email: " + dataGridView1.CurrentRow.Cells[4].Value.ToString() + "  ";
            Contactdetails.Text = "Contact:" + dataGridView1.CurrentRow.Cells[3].Value.ToString() + " ";
        }

        private void button1_Click(object sender, EventArgs e) => guestBindingSource.MovePrevious();
        private void button2_Click(object sender, EventArgs e) => guestBindingSource.MoveNext();
        private void button4_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void button5_Click_1(object sender, EventArgs e) { this.guestTableAdapter.Fill(this.groupWst20DataSet1.Guest); guestBindingSource.MoveLast(); }

        // Connection string helper
        private string GetConnectionString() => Properties.Settings.Default.GroupWst20ConnectionString;

        // Check overlapping bookings
        private bool IsRoomAlreadyBooked(string roomNumber, DateTime newCheckIn, DateTime newCheckOut)
        {
            const string sql = @"SELECT COUNT(1) FROM Booking b INNER JOIN BookedRoom br ON b.booking_id = br.booking_id
                                     WHERE br.room_number = @roomNumber
                                       AND ISNULL(b.status,'') <> 'Cancelled'
                                       AND @newCheckIn < b.check_out_datetime
                                       AND @newCheckOut > b.check_in_datetime";

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@roomNumber", roomNumber);
                    cmd.Parameters.AddWithValue("@newCheckIn", newCheckIn);
                    cmd.Parameters.AddWithValue("@newCheckOut", newCheckOut);
                    conn.Open();
                    var res = cmd.ExecuteScalar();
                    int count = Convert.ToInt32(res ?? 0);
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking availability: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
        }

        private void checkroom_Click(object sender, EventArgs e)
        {
            //string roomNumber = comboBox3.SelectedItem?.ToString() ?? comboBox3.Text;
            //if (string.IsNullOrWhiteSpace(roomNumber)) { MessageBox.Show("Please select a room number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            //DateTime inDt = CheckinDateTime.Value;
            //DateTime outDt = CheckoutDateTime.Value;
            //if (inDt < DateTime.Now.Date) { MessageBox.Show("Check-in cannot be in the past.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            //if (outDt <= inDt) { MessageBox.Show("Check-out must be after check-in.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            //bool isBooked = IsRoomAlreadyBooked(roomNumber, inDt, outDt);
            //MessageBox.Show(isBooked ? "Room already booked for selected date and time." : "Room is available.", isBooked ? "Not Available" : "Available", MessageBoxButtons.OK, isBooked ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private void confirm_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a guest.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string roomNumber = comboBox3.SelectedItem?.ToString() ?? comboBox3.Text;

            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                MessageBox.Show("Please select a room.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime inDt = CheckinDateTime.Value;
            DateTime outDt = CheckoutDateTime.Value;

            if (inDt < DateTime.Now.Date)
            {
                MessageBox.Show("Check-in cannot be in the past.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (outDt <= inDt)
            {
                MessageBox.Show("Check-out must be after check-in.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // CHECK DUPLICATE BOOKING
            if (IsRoomAlreadyBooked(roomNumber, inDt, outDt))
            {
                MessageBox.Show("Room already booked for selected date and time.",
                    "Not Available",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // VALIDATE AMOUNT
            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Invalid amount.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // GET GUEST ID
            int guestId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            // INSERT BOOKING QUERY
            const string insertBooking = @"
    INSERT INTO Booking
    (
        booking_date,
        check_in_datetime,
        check_out_datetime,
        status,
        payment_method,
        amount,
        guest_id,
        staff_id
    )
    VALUES
    (
        @bookingDate,
        @checkIn,
        @checkOut,
        @status,
        @paymentMethod,
        @amount,
        @guestId,
        @staffId
    );

    SELECT CAST(SCOPE_IDENTITY() AS int);
    ";

            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();

                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int bookingId;

                        using (var cmd = new SqlCommand(insertBooking, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@bookingDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@checkIn", inDt);
                            cmd.Parameters.AddWithValue("@checkOut", outDt);
                            cmd.Parameters.AddWithValue("@status", "Confirmed");
                            cmd.Parameters.AddWithValue("@paymentMethod", comboBox4.Text);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@guestId", guestId);

                            // FIXED STAFF ID
                            cmd.Parameters.AddWithValue("@staffId", UserSession.StaffID);

                            bookingId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // INSERT BOOKED ROOM
                        const string insertBookedRoom = @"
    INSERT INTO BookedRoom
    (
        booking_id,
        room_number
    )
    VALUES
    (
        @bookingId,
        @roomNumber
    );
    ";

                        using (var cmd = new SqlCommand(insertBookedRoom, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@bookingId", bookingId);
                            cmd.Parameters.AddWithValue("@roomNumber", roomNumber);

                            cmd.ExecuteNonQuery();
                        }

                        // UPDATE ROOM STATUS
                        const string updateRoom = @"
    UPDATE Room
    SET status = 'Occupied'
    WHERE room_number = @roomNumber
    ";

                        using (var cmd = new SqlCommand(updateRoom, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@roomNumber", roomNumber);

                            cmd.ExecuteNonQuery();
                        }

                        // GET STAFF FULL NAME - BEFORE COMMIT
                        string staffName = "";
                        const string getStaff = "SELECT full_name FROM Staff WHERE staff_id = @staffId";
                        using (var cmd = new SqlCommand(getStaff, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@staffId", UserSession.StaffID);
                            staffName = cmd.ExecuteScalar()?.ToString() ?? "Unknown";
                        }

                        // GET GUEST NAME - BEFORE COMMIT
                        string guestName = dataGridView1.CurrentRow.Cells[1].Value?.ToString()
                                           + " " + dataGridView1.CurrentRow.Cells[2].Value?.ToString();

                        tran.Commit();
                        // SUCCESS MESSAGE
                        MessageBox.Show(
                            $"Booking successfully confirmed!\nBooking Ref: #BK-{bookingId:D5}",
                            "Booking Confirmed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // ASK TO PRINT SLIP
                        DialogResult printResult = MessageBox.Show(
                            "Would you like to print the booking slip?",
                            "Print Slip",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (printResult == DialogResult.Yes)
                        {
                            GenerateBookingSlip(
                                bookingId,
                                guestName,
                                roomNumber,
                                inDt,
                                outDt,
                                amount,
                                comboBox4.Text,
                                staffName
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            tran.Rollback();
                        }
                        catch { }

                        MessageBox.Show("Error completing booking: " + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void tabPage5_Click(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenReceptionist();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenReceptionist();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenReceptionist();
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboBox4.SelectedItem?.ToString();

            if (selected == "Card")
            {
                MessageBox.Show(
                    "Please process the payment on the card machine.\n\nOnce the transaction is approved, click OK to continue with the booking.",
                    "Card Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else if (selected == "EFT")
            {
                // GET SURNAME FROM LABEL
                string surname = Guest_Surname.Text.Replace("Surname:", "").Trim();

                MessageBox.Show(
                    "Please provide the guest with the following banking details:\n\n" +
                            "Bank:Standard Bank\n" +
                    "Account Name:Palace Lodge\n" +
                      "Account No:62012345678\n" +
                     "Branch Code:250655\n" +
                       "Reference:" + surname + "\n\n" +
                    "Booking will be confirmed once payment reflects.",
                    "EFT Payment Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        // -------------------------
        // Validation helpers
        // -------------------------
        private void TryWrapTextBoxesForValidation()
        {
            // groupBox2 holds the controls in the designer for tabPage2
            if (groupBox2 == null) return;

            // Create and place label for email hint (hidden by default)
            lblEmailHint = new Label()
            {
                AutoSize = true,
                ForeColor = Color.Red,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 9F),
                Text = "Format: someone@example.com",
                Visible = false
            };

            // Wrap each textbox if present
            pnlNameBorder = WrapTextBoxWithBorderPanel(txtName);
            pnlSurnameBorder = WrapTextBoxWithBorderPanel(txtSurname);
            pnlEmailBorder = WrapTextBoxWithBorderPanel(txtEmail);
            pnlCityBorder = WrapTextBoxWithBorderPanel(txtCity);

            // Position email hint label to the right of the email textbox
            if (pnlEmailBorder != null)
            {
                var hintLocation = new Point(pnlEmailBorder.Right + 8, pnlEmailBorder.Top + Math.Max(0, (pnlEmailBorder.Height - lblEmailHint.Height) / 2));
                lblEmailHint.Location = hintLocation;
                groupBox2.Controls.Add(lblEmailHint);
                lblEmailHint.BringToFront();
            }
        }

        private Panel WrapTextBoxWithBorderPanel(TextBox txt)
        {
            if (txt == null || txt.Parent == null) return null;

            // Record original location and size (relative to its parent)
            var originalParent = txt.Parent as Control;
            var originalLocation = txt.Location;
            var originalSize = txt.Size;
            var originalAnchor = txt.Anchor;
            var originalTabIndex = txt.TabIndex;

            // Remove existing control so we can re-parent
            originalParent.Controls.Remove(txt);

            // Create outer panel which will act as the border (we change its BackColor to show errors)
            Panel outer = new Panel()
            {
                Location = originalLocation,
                Size = originalSize,
                BackColor = SystemColors.ControlDark,
                Padding = new Padding(2),
                Anchor = originalAnchor
            };

            // Inner panel to host the textbox, with default background
            Panel inner = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Window
            };

            // Place the textbox inside the inner panel and fill
            txt.Dock = DockStyle.Fill;
            txt.Location = new Point(0, 0);
            txt.Margin = new Padding(0);
            txt.TabIndex = originalTabIndex;

            inner.Controls.Add(txt);
            outer.Controls.Add(inner);

            // Add outer panel back to the original parent controls where the textbox was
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

            bool hasDigit = txt.Text.Any(char.IsDigit);
            SetBorderError(borderPanel, hasDigit);
        }

        private void ClearErrorIfNoDigits(TextBox txt, Panel borderPanel)
        {
            if (txt == null || borderPanel == null) return;
            if (!txt.Text.Any(char.IsDigit))
            {
                SetBorderError(borderPanel, false);
            }
        }

        private void ValidateEmail(TextBox txt, Panel borderPanel)
        {
            if (txt == null || borderPanel == null) return;

            string email = txt.Text?.Trim() ?? string.Empty;
            bool isValid = IsValidEmail(email);

            if (!isValid)
            {
                SetBorderError(borderPanel, true);
                if (lblEmailHint != null) lblEmailHint.Visible = true;
            }
            else
            {
                SetBorderError(borderPanel, false);
                if (lblEmailHint != null) lblEmailHint.Visible = false;
            }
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
            // Basic email regex (sufficient for validation here)
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private void SetBorderError(Panel borderPanel, bool isError)
        {
            if (borderPanel == null) return;
            borderPanel.BackColor = isError ? Color.Red : SystemColors.ControlDark;
        }
    }
    }
    

using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace WindowsFormsApp1
{
    public partial class CleaningSchedule : Form
    {
        public CleaningSchedule()
        {
            InitializeComponent();
        }

        private string GetConnectionString() =>
            ConfigurationManager
            .ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"]
            .ConnectionString;

        private void CleaningSchedule_Load(object sender, EventArgs e)
        {
            LoadCleaners();
            LoadRoomsNeedingCleaning();
        }

        private void LoadCleaners()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT staff_id, full_name FROM Staff WHERE role = 'Cleaner' AND status = 'Active'", conn);

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    cmbCleaner.DisplayMember = "full_name";
                    cmbCleaner.ValueMember = "staff_id";
                    cmbCleaner.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cleaners: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRoomsNeedingCleaning()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    string sql = @"SELECT 
                                    r.room_number      AS 'Room No',
                                    r.room_type        AS 'Room Type',
                                    r.status           AS 'Status',
                                    r.assigned_cleaner AS 'Assigned Cleaner'
                                   FROM Room r
                                   WHERE r.cleaning_status = 'Needs Cleaning'
                                   ORDER BY r.room_number";

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(sql, conn).Fill(dt);
                    Roomview.DataSource = dt;

                    // Style the grid
                    Roomview.EnableHeadersVisualStyles = false;
                    Roomview.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
                    Roomview.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    Roomview.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    Roomview.BackgroundColor = Color.White;
                    Roomview.BorderStyle = BorderStyle.None;
                    Roomview.RowHeadersVisible = false;
                    Roomview.ReadOnly = true;
                    Roomview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    Roomview.Font = new Font("Segoe UI", 10);
                    Roomview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Alternate row colors
                    foreach (DataGridViewRow row in Roomview.Rows)
                    {
                        row.DefaultCellStyle.BackColor = row.Index % 2 == 0
                            ? Color.White
                            : Color.FromArgb(241, 245, 249);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void markbtn_Click(object sender, EventArgs e)
        {
            if (Roomview.CurrentRow == null)
            {
                MessageBox.Show("Please select a room first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCleaner.SelectedItem == null)
            {
                MessageBox.Show("Please select a cleaner to assign.",
                    "No Cleaner", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string roomNumber = Roomview.CurrentRow.Cells[0].Value?.ToString();
            string cleanerName = ((DataRowView)cmbCleaner.SelectedItem)["full_name"].ToString();

            if (MessageBox.Show(
                $"Assign {cleanerName} to clean Room {roomNumber}?\n\nRoom will be marked as Available after cleaning.",
                "Confirm Assignment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        @"UPDATE Room 
                          SET status           = 'Available',
                              cleaning_status  = 'Clean',
                              assigned_cleaner = @cleaner
                          WHERE room_number = @room", conn);

                    cmd.Parameters.AddWithValue("@cleaner", cleanerName);
                    cmd.Parameters.AddWithValue("@room", roomNumber);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    $"✅ Room {roomNumber} assigned to {cleanerName} and is now Available!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadRoomsNeedingCleaning();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Export_Click(object sender, EventArgs e)
        {
            if (Roomview.Rows.Count == 0)
            {
                MessageBox.Show("No rooms need cleaning right now.",
                    "Nothing to Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Files|*.pdf";
                sfd.FileName = $"CleaningSchedule_{DateTime.Now:yyyyMMdd_HHmm}";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                PdfDocument doc = new PdfDocument();

                // ══════════════════════════════════════════
                // PAGE 1 — COVER PAGE
                // ══════════════════════════════════════════
                PdfPage coverPage = doc.AddPage();
                coverPage.Orientation = PdfSharp.PageOrientation.Landscape;
                XGraphics gfx = XGraphics.FromPdfPage(coverPage);

                double W = coverPage.Width.Point;
                double H = coverPage.Height.Point;

                // ── Colors ──
                XColor deepGreen = XColor.FromArgb(20, 80, 20);
                XColor green = XColor.FromArgb(34, 139, 34);
                XColor gold = XColor.FromArgb(212, 175, 55);
                XColor offWhite = XColor.FromArgb(245, 245, 240);

                // Full page background
                gfx.DrawRectangle(new XSolidBrush(offWhite), 0, 0, W, H);

                // Top dark green band
                gfx.DrawRectangle(new XSolidBrush(deepGreen), 0, 0, W, H * 0.42);

                // Gold accent line below green band
                gfx.DrawRectangle(new XSolidBrush(gold), 0, H * 0.42, W, 5);

                // Bottom strip
                gfx.DrawRectangle(new XSolidBrush(deepGreen), 0, H - 50, W, 50);
                gfx.DrawRectangle(new XSolidBrush(gold), 0, H - 52, W, 3);

                // ── Fonts ──
                XFont hotelFont = new XFont("Arial", 52, XFontStyle.Bold);
                XFont tagFont = new XFont("Arial", 14, XFontStyle.Italic);
                XFont smallFont = new XFont("Arial", 10, XFontStyle.Regular);
                XFont reportFont = new XFont("Arial", 22, XFontStyle.Bold);
                XFont boldBody = new XFont("Arial", 13, XFontStyle.Bold);
                XFont bodyFont = new XFont("Arial", 12, XFontStyle.Regular);
                XFont footerFont = new XFont("Arial", 9, XFontStyle.Regular);

                // ── Hotel name ──
                gfx.DrawString("PALACE LODGE", hotelFont, new XSolidBrush(offWhite),
                    new XRect(0, 40, W, 70), XStringFormats.TopCenter);

                // Gold underline
                double ulW = 320;
                gfx.DrawRectangle(new XSolidBrush(gold), (W - ulW) / 2, 108, ulW, 2);

                // Tagline
                gfx.DrawString("Luxury & Comfort in the Heart of Durban", tagFont,
                    new XSolidBrush(XColor.FromArgb(200, 230, 200)),
                    new XRect(0, 118, W, 20), XStringFormats.TopCenter);

                // Address
                gfx.DrawString("Varsity Drive, Westville, Durban, KwaZulu-Natal, South Africa",
                    smallFont, new XSolidBrush(XColor.FromArgb(180, 210, 180)),
                    new XRect(0, 142, W, 18), XStringFormats.TopCenter);

                // ── Report title card ──
                double boxW = 420;
                double boxX = (W - boxW) / 2;
                double boxY = H * 0.42 + 30;

                // Shadow
                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(200, 200, 195)),
                    boxX + 4, boxY + 4, boxW, 90);

                // White card
                gfx.DrawRectangle(XBrushes.White, boxX, boxY, boxW, 90);
                gfx.DrawRectangle(new XPen(gold, 2), boxX, boxY, boxW, 90);

                // Report type
                gfx.DrawString("ROOM CLEANING SCHEDULE", reportFont,
                    new XSolidBrush(deepGreen),
                    new XRect(boxX, boxY + 14, boxW, 30), XStringFormats.TopCenter);

                // Gold divider inside card
                gfx.DrawRectangle(new XSolidBrush(gold), boxX + 20, boxY + 46, boxW - 40, 1);

                // Date
                gfx.DrawString(
                    $"Generated: {DateTime.Now:MMMM d, yyyy  –  HH:mm}",
                    boldBody, new XSolidBrush(XColor.FromArgb(60, 60, 60)),
                    new XRect(boxX, boxY + 54, boxW, 22), XStringFormats.TopCenter);

                // ── Info row ──
                double infoY = boxY + 110;
                gfx.DrawString(
                    $"Prepared by:  {UserSession.FullName}",
                    bodyFont, new XSolidBrush(XColor.FromArgb(80, 80, 80)),
                    new XRect(0, infoY, W, 20), XStringFormats.TopCenter);

                gfx.DrawString(
                    $"Total Rooms Needing Cleaning:  {Roomview.Rows.Count - 1}",
                    bodyFont, new XSolidBrush(XColor.FromArgb(80, 80, 80)),
                    new XRect(0, infoY + 22, W, 20), XStringFormats.TopCenter);

                // ── Footer ──
                gfx.DrawString(
                    "Palace Lodge  |  Varsity Drive, Westville, Durban  |  Confidential",
                    footerFont, new XSolidBrush(offWhite),
                    new XRect(0, H - 34, W, 18), XStringFormats.TopCenter);

                // ══════════════════════════════════════════
                // PAGE 2 — SCHEDULE TABLE
                // ══════════════════════════════════════════
                PdfPage tablePage = doc.AddPage();
                tablePage.Orientation = PdfSharp.PageOrientation.Landscape;
                gfx = XGraphics.FromPdfPage(tablePage);

                W = tablePage.Width.Point;
                H = tablePage.Height.Point;

                XColor darkBg = XColor.FromArgb(45, 45, 45);
                XColor orange = XColor.FromArgb(234, 88, 12);

                XFont titleFont = new XFont("Arial", 22, XFontStyle.Bold);
                XFont headerFont = new XFont("Arial", 10, XFontStyle.Bold);
                XFont rowFont = new XFont("Arial", 9, XFontStyle.Regular);
                XFont subFont = new XFont("Arial", 10, XFontStyle.Italic);

                double y = 30;

                // ── Hotel name ──
                gfx.DrawString("PALACE LODGE", titleFont,
                    new XSolidBrush(green),
                    new XRect(0, y, W, 30), XStringFormats.TopCenter);
                y += 34;

                // ── Report subtitle ──
                gfx.DrawString("Room Cleaning Schedule", headerFont,
                    new XSolidBrush(darkBg),
                    new XRect(0, y, W, 22), XStringFormats.TopCenter);
                y += 22;

                // ── Generated info ──
                gfx.DrawString(
                    $"Generated: {DateTime.Now:dd MMM yyyy HH:mm}  |  By: {UserSession.FullName}",
                    subFont, XBrushes.Gray,
                    new XRect(0, y, W, 18), XStringFormats.TopCenter);
                y += 28;

                // ── Divider ──
                gfx.DrawLine(new XPen(XColor.FromArgb(200, 200, 200), 1), 40, y, W - 40, y);
                y += 14;

                // ── Table headers ──
                int[] widths = { 70, 110, 110, 170 };
                string[] headers = { "Room No", "Room Type", "Status", "Assigned Cleaner" };
                int x = 45;

                for (int i = 0; i < headers.Length; i++)
                {
                    gfx.DrawRectangle(new XSolidBrush(darkBg), x, y, widths[i], 26);
                    gfx.DrawString(headers[i], headerFont,
                        new XSolidBrush(green),
                        new XRect(x + 4, y + 6, widths[i], 20),
                        XStringFormats.TopLeft);
                    x += widths[i];
                }
                y += 26;

                // ── Table rows ──
                bool alternate = false;
                foreach (DataGridViewRow row in Roomview.Rows)
                {
                    if (row.IsNewRow) continue;

                    x = 45;
                    XColor rowBg = alternate
                        ? XColor.FromArgb(241, 245, 249)
                        : XColors.White;

                    for (int i = 0; i < 4; i++)
                    {
                        gfx.DrawRectangle(new XSolidBrush(rowBg), x, y, widths[i], 24);
                        gfx.DrawRectangle(XPens.LightGray, x, y, widths[i], 24);

                        string cellValue = row.Cells[i].Value?.ToString() ?? "Not Assigned";

                        XBrush brush = (i == 3)
                            ? new XSolidBrush(orange)
                            : XBrushes.Black;

                        gfx.DrawString(cellValue, rowFont, brush,
                            new XRect(x + 4, y + 5, widths[i], 18),
                            XStringFormats.TopLeft);

                        x += widths[i];
                    }

                    y += 24;
                    alternate = !alternate;

                    if (y > H - 60)
                    {
                        tablePage = doc.AddPage();
                        tablePage.Orientation = PdfSharp.PageOrientation.Landscape;
                        gfx = XGraphics.FromPdfPage(tablePage);
                        y = 40;
                    }
                }

                // ── Footer ──
                y += 20;
                gfx.DrawLine(new XPen(XColor.FromArgb(200, 200, 200), 1), 40, y, W - 40, y);
                y += 8;
                gfx.DrawString(
                    $"Total Rooms: {Roomview.Rows.Count - 1}  |  Palace Lodge Hotel System",
                    subFont, XBrushes.Gray,
                    new XRect(0, y, W, 20), XStringFormats.TopCenter);

                doc.Save(sfd.FileName);
                System.Diagnostics.Process.Start(sfd.FileName);

                MessageBox.Show("✅ Cleaning schedule exported successfully!",
                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cmbCleaner_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Roomview.CurrentRow == null) return;
            if (cmbCleaner.SelectedItem == null) return;

            string cleanerName = ((DataRowView)cmbCleaner.SelectedItem)["full_name"].ToString();

            // Show cleaner name in the Assigned Cleaner column of selected row
            Roomview.CurrentRow.Cells["Assigned Cleaner"].Value = cleanerName;
        }

        private void Roomview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int totalRooms = 0;
            foreach (DataGridViewRow row in Roomview.Rows)
            {
                if (!row.IsNewRow) totalRooms++;
            }
        }
    }
}
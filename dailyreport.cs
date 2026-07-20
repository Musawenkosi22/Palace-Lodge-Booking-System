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
using PdfSharp.Drawing;
using PdfSharp.Pdf; 
using System.IO;
using System.Globalization;
namespace WindowsFormsApp1
{
    public partial class dailyreport : Form
    {
        private readonly BookingTableAdapter _bookingAdapter = new BookingTableAdapter();
        private GroupWst20DataSet2.BookingDataTable _bookingTable;
        private readonly RoomTableAdapter _roomAdapter = new RoomTableAdapter();


        private bool _suppressNoResultsMessage = false;
        private bool _userTriggeredFilter = false;
        private bool _isLoading = false;

        public dailyreport()
        {
            InitializeComponent();

            Load += Dailyreport_Load;


            // sensible defaults
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = DateTime.Today;
        }
        private void DrawDashboardPage(PdfDocument document, IEnumerable<DataRow> bookingRows)
        {
            var rowList = bookingRows?.ToList() ?? new List<DataRow>();

            // ── Booking stats ──────────────────────────────────────────
            int totalBookings = rowList.Count;
            decimal revenue = 0m;
            int cancellations = 0, confirmed = 0;

            foreach (var r in rowList)
            {
                if (r.Table.Columns.Contains("amount") && r["amount"] != DBNull.Value)
                    if (decimal.TryParse(Convert.ToString(r["amount"]), out var v)) revenue += v;

                var s = r.Table.Columns.Contains("status") && r["status"] != DBNull.Value
                        ? Convert.ToString(r["status"]).Trim() : "";
                if (s.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    s.Equals("Canceled", StringComparison.OrdinalIgnoreCase)) cancellations++;
                else if (s.Equals("Confirmed", StringComparison.OrdinalIgnoreCase)) confirmed++;
            }

            int occupancy = totalBookings > 0
                ? (int)Math.Round((double)confirmed / totalBookings * 100) : 0;

            // ── Room-type counts from Room table ───────────────────────
            var roomTypes = new[] { "Suite", "Double", "Single", "Deluxe" };
            var roomCounts = new int[4];

            try
            {
                var roomTable = _roomAdapter.GetData();
                foreach (DataRow r in roomTable.Rows)
                {
                    if (r["room_type"] == DBNull.Value) continue;
                    var rt = Convert.ToString(r["room_type"]).Trim();
                    for (int i = 0; i < roomTypes.Length; i++)
                        if (rt.Equals(roomTypes[i], StringComparison.OrdinalIgnoreCase))
                            roomCounts[i]++;
                }
            }
            catch { /* Room table unavailable — pie will show empty */ }

            // ── Page setup ─────────────────────────────────────────────
            PdfPage page = document.AddPage();
            page.Orientation = PdfSharp.PageOrientation.Landscape;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            double W = page.Width.Point;
            double H = page.Height.Point;

            // ── Colors ─────────────────────────────────────────────────
            XColor green = XColor.FromArgb(34, 139, 34);
            XColor lightGreen = XColor.FromArgb(144, 238, 144);
            XColor darkGray = XColor.FromArgb(45, 45, 45);
            XColor cardBg = XColor.FromArgb(240, 248, 240);
            XColor borderGray = XColor.FromArgb(200, 200, 200);

            // Pie colors: Suite=White, Double=DarkGrey, Single=LightGreen, Deluxe=Red
            XColor[] pieColors =
            {
        XColor.FromArgb(255, 255, 255),  // Suite   – White
        XColor.FromArgb(80,  80,  80),   // Double  – Dark Grey
        XColor.FromArgb(144, 238, 144),  // Single  – Light Green
        XColor.FromArgb(200, 30,  30),   // Deluxe  – Red
    };

            // ── Fonts ──────────────────────────────────────────────────
            XFont titleFont = new XFont("Arial", 26, XFontStyle.Bold);
            XFont subFont = new XFont("Arial", 11, XFontStyle.Regular);
            XFont cardLabel = new XFont("Arial", 11, XFontStyle.Bold);
            XFont cardValue = new XFont("Arial", 22, XFontStyle.Bold);
            XFont legendFont = new XFont("Arial", 9, XFontStyle.Regular);
            XFont pieFont = new XFont("Arial", 9, XFontStyle.Bold);

            // ── Header bar ─────────────────────────────────────────────
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(245, 250, 245)), 0, 0, W, 70);
            gfx.DrawString("Palace Lodge", titleFont, new XSolidBrush(darkGray),
                new XRect(0, 12, W, 40), XStringFormats.TopCenter);
            gfx.DrawString("BOOKING REPORT", subFont, new XSolidBrush(green),
                new XRect(0, 44, W, 20), XStringFormats.TopCenter);
            gfx.DrawLine(new XPen(borderGray, 1), 30, 68, W - 30, 68);

            // ── Date range banner ──────────────────────────────────────
            double bannerY = 78;
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(220, 240, 220)), 30, bannerY, W - 60, 26);
            gfx.DrawRectangle(new XPen(green, 1), 30, bannerY, W - 60, 26);
            gfx.DrawString(
                $"Booking Report for:  {dtpFrom.Value:MMMM d, yyyy}  –  {dtpTo.Value:MMMM d, yyyy}",
                subFont, new XSolidBrush(darkGray),
                new XRect(40, bannerY + 5, W - 80, 20), XStringFormats.TopLeft);

            // ── Layout ─────────────────────────────────────────────────
            double contentY = bannerY + 36;
            double contentH = H - contentY - 20;
            double leftW = W * 0.55;
            double rightX = leftW + 10;
            double rightW = W - rightX - 30;

            // ── PIE CHART ──────────────────────────────────────────────
            gfx.DrawString("Room Type Distribution", cardLabel, new XSolidBrush(darkGray),
                new XRect(30, contentY, leftW, 20), XStringFormats.TopCenter);

            double cx = leftW / 2;
            double cy = contentY + 30 + 90;
            double r2 = 85;

            int pieTotal = roomCounts.Sum();

            if (pieTotal == 0)
            {
                gfx.DrawEllipse(new XSolidBrush(XColor.FromArgb(220, 220, 220)),
                    cx - r2, cy - r2, r2 * 2, r2 * 2);
                gfx.DrawString("No Room Data", legendFont, XBrushes.Gray,
                    new XRect(cx - 40, cy - 8, 80, 20), XStringFormats.TopLeft);
            }
            else
            {
                double startAngle = -90;
                for (int i = 0; i < roomTypes.Length; i++)
                {
                    if (roomCounts[i] == 0) continue;
                    double sweep = 360.0 * roomCounts[i] / pieTotal;

                    // White slice needs a border so it's visible
                    if (i == 0)
                        gfx.DrawPie(new XPen(XColor.FromArgb(180, 180, 180), 1),
                            new XSolidBrush(pieColors[i]),
                            cx - r2, cy - r2, r2 * 2, r2 * 2, startAngle, sweep);
                    else
                        gfx.DrawPie(new XSolidBrush(pieColors[i]),
                            cx - r2, cy - r2, r2 * 2, r2 * 2, startAngle, sweep);

                    // Slice % label
                    double midAngle = (startAngle + sweep / 2) * Math.PI / 180;
                    double lx = cx + (r2 * 0.62) * Math.Cos(midAngle) - 12;
                    double ly = cy + (r2 * 0.62) * Math.Sin(midAngle) - 6;
                    int pct = (int)Math.Round(100.0 * roomCounts[i] / pieTotal);

                    // Use dark text on white/light slices
                    XBrush textBrush = (i == 0 || i == 2) ? XBrushes.Black : XBrushes.White;
                    gfx.DrawString($"{pct}%", pieFont, textBrush,
                        new XRect(lx, ly, 30, 14), XStringFormats.TopLeft);

                    startAngle += sweep;
                }

                gfx.DrawEllipse(new XPen(XColor.FromArgb(180, 180, 180), 0.5),
                    cx - r2, cy - r2, r2 * 2, r2 * 2);
            }

            // Legend
            double legY = cy + r2 + 14;
            double legX = 30;
            for (int i = 0; i < roomTypes.Length; i++)
            {
                gfx.DrawRectangle(new XSolidBrush(pieColors[i]), legX, legY, 12, 10);
                gfx.DrawRectangle(new XPen(borderGray, 0.5), legX, legY, 12, 10);
                gfx.DrawString(
                    $"{roomTypes[i]} ({roomCounts[i]})",
                    legendFont, XBrushes.Black, legX + 15, legY + 1);
                legX += 115;
            }

            // ── STAT CARDS ─────────────────────────────────────────────
            var cards = new[]
            {
        ("Total Bookings",  totalBookings.ToString(), false),
        ("Occupancy Rate",  $"{occupancy}%",          false),
        ("Cancellations",   cancellations.ToString(), false),
        ("Revenue",         $"R{revenue:N0}",         true ),
    };

            double cardH = (contentH - 10) / cards.Length - 6;
            double cardY = contentY;

            foreach (var (label, value, isGreen) in cards)
            {
                gfx.DrawRectangle(new XSolidBrush(cardBg), rightX, cardY, rightW, cardH);
                gfx.DrawRectangle(new XPen(borderGray, 1), rightX, cardY, rightW, cardH);
                gfx.DrawString(label, cardLabel, new XSolidBrush(darkGray),
                    new XRect(rightX, cardY + 8, rightW, 18), XStringFormats.TopCenter);
                gfx.DrawString(value, cardValue,
                    new XSolidBrush(isGreen ? green : darkGray),
                    new XRect(rightX, cardY + 28, rightW, 30), XStringFormats.TopCenter);
                cardY += cardH + 6;
            }
        }
        private void DrawCoverPage(PdfDocument document)
        {
            PdfPage page = document.AddPage();
            page.Orientation = PdfSharp.PageOrientation.Landscape;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            double W = page.Width.Point;
            double H = page.Height.Point;

            // ── Background: dark green top band ───────────────────────
            XColor deepGreen = XColor.FromArgb(20, 80, 20);
            XColor green = XColor.FromArgb(34, 139, 34);
            XColor gold = XColor.FromArgb(212, 175, 55);
            XColor offWhite = XColor.FromArgb(245, 245, 240);

            // Full page background
            gfx.DrawRectangle(new XSolidBrush(offWhite), 0, 0, W, H);

            // Top green band
            gfx.DrawRectangle(new XSolidBrush(deepGreen), 0, 0, W, H * 0.42);

            // Gold accent line below green band
            gfx.DrawRectangle(new XSolidBrush(gold), 0, H * 0.42, W, 5);

            // Bottom thin green strip
            gfx.DrawRectangle(new XSolidBrush(deepGreen), 0, H - 50, W, 50);
            gfx.DrawRectangle(new XSolidBrush(gold), 0, H - 52, W, 3);

            // ── Hotel name ─────────────────────────────────────────────
            XFont hotelFont = new XFont("Arial", 52, XFontStyle.Bold);
            XFont tagFont = new XFont("Arial", 14, XFontStyle.Italic);
            XFont bodyFont = new XFont("Arial", 12, XFontStyle.Regular);
            XFont boldBody = new XFont("Arial", 13, XFontStyle.Bold);
            XFont smallFont = new XFont("Arial", 10, XFontStyle.Regular);
            XFont reportFont = new XFont("Arial", 22, XFontStyle.Bold);
            XFont footerFont = new XFont("Arial", 9, XFontStyle.Regular);

            // PALACE LODGE
            gfx.DrawString("PALACE LODGE", hotelFont, new XSolidBrush(offWhite),
                new XRect(0, 40, W, 70), XStringFormats.TopCenter);

            // Gold underline below name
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

            // ── Report title block ─────────────────────────────────────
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
            gfx.DrawString("DAILY BOOKINGS REPORT", reportFont,
                new XSolidBrush(deepGreen),
                new XRect(boxX, boxY + 14, boxW, 30), XStringFormats.TopCenter);

            // Gold divider inside card
            gfx.DrawRectangle(new XSolidBrush(gold), boxX + 20, boxY + 46, boxW - 40, 1);

            // Date range
            gfx.DrawString(
                $"{dtpFrom.Value:MMMM d, yyyy}  –  {dtpTo.Value:MMMM d, yyyy}",
                boldBody, new XSolidBrush(XColor.FromArgb(60, 60, 60)),
                new XRect(boxX, boxY + 54, boxW, 22), XStringFormats.TopCenter);

            // ── Info row ───────────────────────────────────────────────
            double infoY = boxY + 110;
            gfx.DrawString($"Generated:  {DateTime.Now:dddd, dd MMMM yyyy  HH:mm}",
                bodyFont, new XSolidBrush(XColor.FromArgb(80, 80, 80)),
                new XRect(0, infoY, W, 20), XStringFormats.TopCenter);

            gfx.DrawString($"Payment Filter:  {mixrevenue.Text}",
                bodyFont, new XSolidBrush(XColor.FromArgb(80, 80, 80)),
                new XRect(0, infoY + 22, W, 20), XStringFormats.TopCenter);

            // ── Footer ─────────────────────────────────────────────────
            gfx.DrawString(
                "Palace Lodge  |  Varsity Drive, Westville, Durban  |  Confidential",
                footerFont, new XSolidBrush(offWhite),
                new XRect(0, H - 34, W, 18), XStringFormats.TopCenter);
        }
      private void ExportReportToPdf(string filePath, List<DataRow> currentRows)
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Daily Bookings Report";

            // Page 1 — Cover
            DrawCoverPage(document);

            // Page 2 — Dashboard chart
            DrawDashboardPage(document, currentRows);

            // Page 3+ — Detail table
            PdfPage page = document.AddPage();


            // LANDSCAPE
            page.Orientation = PdfSharp.PageOrientation.Landscape;

            XGraphics gfx = XGraphics.FromPdfPage(page);

            // COLORS
            XColor palaceGreen = XColor.FromArgb(34, 139, 34);
            XColor darkGray = XColor.FromArgb(45, 45, 45);

            // FONTS
            XFont hotelFont = new XFont("Arial", 28, XFontStyle.Bold);
            XFont titleFont = new XFont("Arial", 22, XFontStyle.Bold);
            XFont infoFont = new XFont("Arial", 10, XFontStyle.Regular);
            XFont headerFont = new XFont("Arial", 10, XFontStyle.Bold);
            XFont rowFont = new XFont("Arial", 8, XFontStyle.Regular);

            double y = 25;

            // HOTEL NAME
            gfx.DrawString(
                "PALACE LODGE",
                hotelFont,
                new XSolidBrush(palaceGreen),
                new XRect(40, y, page.Width, 30),
                XStringFormats.TopLeft);

            y += 35;

            // REPORT TITLE
            gfx.DrawString(
                "Daily Bookings Report",
                titleFont,
                new XSolidBrush(palaceGreen),
                new XRect(40, y, page.Width, 30),
                XStringFormats.TopLeft);

            y += 40;

            // DATE RANGE
            gfx.DrawString(
                $"Date Range: {dtpFrom.Value:yyyy-MM-dd} to {dtpTo.Value:yyyy-MM-dd}",
                infoFont,
                XBrushes.Black,
                40,
                y);

            y += 18;

            // PAYMENT FILTER
            gfx.DrawString(
                $"Payment Filter: {mixrevenue.Text}",
                infoFont,
                XBrushes.Black,
                40,
                y);

            y += 18;

            // TOTAL BOOKINGS
            gfx.DrawString(
            $"Total Bookings: {currentRows.Count}",
               infoFont,
               XBrushes.Black,
               40,
                y);

            // TOTAL AMOUNT
            gfx.DrawString(
                $"Total Amount: {txtamount.Text}",
                infoFont,
                new XSolidBrush(palaceGreen),
                550,
                y);

            y += 35;

            // COLUMN WIDTHS
            int[] colWidths = { 60, 95, 95, 110, 80, 120, 120 };

            int x = 40;
            int colIndex = 0;

            // =========================
            // TABLE HEADERS
            // =========================
            foreach (DataGridViewColumn column in dgvReport.Columns)
            {
                if (!column.Visible)
                    continue;

                // HEADER BACKGROUND
                gfx.DrawRectangle(
                    new XSolidBrush(darkGray),
                    x,
                    y,
                    colWidths[colIndex],
                    30);

                // HEADER BORDER
                gfx.DrawRectangle(
                    XPens.Black,
                    x,
                    y,
                    colWidths[colIndex],
                    30);

                // HEADER TEXT
                gfx.DrawString(
                    column.HeaderText.ToUpper(),
                    headerFont,
                    new XSolidBrush(palaceGreen),
                    new XRect(x + 3, y + 8, colWidths[colIndex], 20),
                    XStringFormats.TopLeft);

                x += colWidths[colIndex];
                colIndex++;
            }

            y += 30;

            // =========================
            // TABLE ROWS
            // =========================
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.IsNewRow)
                    continue;

                x = 40;
                colIndex = 0;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (!dgvReport.Columns[cell.ColumnIndex].Visible)
                        continue;

                    string value = cell.Value?.ToString() ?? "";

                    // ROW BACKGROUND
                    gfx.DrawRectangle(
                        XBrushes.White,
                        x,
                        y,
                        colWidths[colIndex],
                        24);

                    // CELL BORDER
                    gfx.DrawRectangle(
                        XPens.Gray,
                        x,
                        y,
                        colWidths[colIndex],
                        24);

                    // CELL TEXT
                    gfx.DrawString(
                        value,
                        rowFont,
                        XBrushes.Black,
                        new XRect(x + 3, y + 6, colWidths[colIndex] - 5, 20),
                        XStringFormats.TopLeft);

                    x += colWidths[colIndex];
                    colIndex++;
                }

                y += 24;

                // NEW PAGE
                if (y > page.Height - 40)
                {
                    page = document.AddPage();
                    page.Orientation = PdfSharp.PageOrientation.Landscape;

                    gfx = XGraphics.FromPdfPage(page);

                    y = 40;
                }
            }

            // SAVE PDF
            document.Save(filePath);
        }

        private void Dailyreport_Load(object sender, EventArgs e)
        {
            _isLoading = true; // block all events during load

            LoadAllBookings();

            try
            {
                if (mixrevenue.Items.Count > 0)
                {
                    var allIndex = -1;
                    for (int i = 0; i < mixrevenue.Items.Count; i++)
                    {
                        if (string.Equals(mixrevenue.Items[i].ToString(), "ALL", StringComparison.OrdinalIgnoreCase))
                        { allIndex = i; break; }
                    }
                    mixrevenue.SelectedIndex = (allIndex >= 0) ? allIndex : 0;
                }
            }
            catch { }

            _isLoading = false; 

           
            GenerateReportForRange();
        }

        private void LoadAllBookings()
        {
            try
            {
                _bookingTable = _bookingAdapter.GetData(); // typed table from dataset2
                dgvReport.DataSource = _bookingTable;
                
                HideUnwantedColumns(dgvReport);
                // compute stats for all rows
                ComputeAndShowStats(_bookingTable.Rows.Cast<DataRow>());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bookings: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            _isLoading = true; // block date change events during reset
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            _isLoading = false;

            LoadAllBookings();
            GenerateReportForRange();
        }

        // When user clicks Generate: filter data and export to PDF
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            // mark user-triggered filter so GenerateReportForRange will show the no-results message if needed
            _userTriggeredFilter = true;
            try
            {
                // Ensure the grid and totals reflect the selected range & payment filter
                GenerateReportForRange();

                // If there are no rows (no bookings) abort export.
                if (dgvReport == null || dgvReport.Rows.Count == 0)
                {
                    // GenerateReportForRange already shows the "No bookings" message when appropriate.
                    return;
                }

                // Ask user where to save the PDF
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF files (*.pdf)|*.pdf";
                    sfd.FileName = $"DailyReport_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    try
                    {
                        var currentRows = dgvReport.Rows
        .Cast<DataGridViewRow>()
        .Where(r => !r.IsNewRow)
        .Select(r => (r.DataBoundItem as DataRowView)?.Row)
        .Where(r => r != null)
        .ToList();
                        ExportReportToPdf(sfd.FileName, currentRows);
                        MessageBox.Show("PDF exported successfully.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to export PDF: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            finally
            {
                _userTriggeredFilter = false;
            }
        }

       

        private void GenerateReportForRange()
        {
            if (_bookingTable == null)
            {
                LoadAllBookings();
                if (_bookingTable == null) return;
            }

            // inclusive range: from start of dtpFrom day to end of dtpTo day
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);

            // determine selected payment method filter (mixrevenue combobox)
            string selectedPayment = "ALL";
            try
            {
                selectedPayment = (mixrevenue.SelectedItem?.ToString() ?? mixrevenue.Text ?? "ALL").Trim();
                if (string.IsNullOrWhiteSpace(selectedPayment)) selectedPayment = "ALL";
            }
            catch
            {
                selectedPayment = "ALL";
            }

            try
            {
                var matches = _bookingTable
                    .AsEnumerable()
                    .Where(r =>
                    {
                        DateTime d;
                        try
                        {
                            d = r.Field<DateTime>("booking_date");
                        }
                        catch
                        {
                            var o = r["booking_date"];
                            d = (o == DBNull.Value) ? DateTime.MinValue : Convert.ToDateTime(o);
                        }

                        if (!(d >= from && d <= to))
                            return false;

                        // apply payment method filter if not ALL
                        if (!string.Equals(selectedPayment, "ALL", StringComparison.OrdinalIgnoreCase))
                        {
                            string pm;
                            try
                            {
                                pm = r.Field<string>("payment_method") ?? string.Empty;
                            }
                            catch
                            {
                                pm = (r["payment_method"] == DBNull.Value) ? string.Empty : Convert.ToString(r["payment_method"]);
                            }

                            if (!string.Equals(pm.Trim(), selectedPayment, StringComparison.OrdinalIgnoreCase))
                                return false;
                        }

                        return true;
                    })
                    .ToList();

                // If no matches, show the user a message (only when not suppressed and when user triggered)
                if (matches.Count == 0)
                {
                    var emptyResult = _bookingTable.Clone();
                    dgvReport.DataSource = emptyResult;
                    HideUnwantedColumns(dgvReport);
                    ComputeAndShowStats(emptyResult.Rows.Cast<DataRow>());

                    //// Only show when user manually changed a date — NOT on load or menu click
                    //if (_userTriggeredFilter)
                    //    MessageBox.Show(
                    //        "No bookings found for the selected date range.",
                    //        "No Bookings",
                    //        MessageBoxButtons.OK,
                    //        MessageBoxIcon.Information);

                    //return;
                }

                // Hide the message when results ARE found
               
                DataTable result = _bookingTable.Clone();
                foreach (var row in matches) result.ImportRow(row);

                dgvReport.DataSource = result;
                // hide unwanted columns on the filtered result as well
                HideUnwantedColumns(dgvReport);

                ComputeAndShowStats(result.Rows.Cast<DataRow>());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Robust stats computation using DataRow (no typed cast assumptions)
        // Ensures UI update happens on UI thread and forces label refresh.
        private void ComputeAndShowStats(System.Collections.Generic.IEnumerable<DataRow> rows)
        {
            var rowList = rows?.ToList() ?? new List<DataRow>();

            int total = rowList.Count;

            decimal revenue = 0m;
            if (rowList.Count > 0 && rowList[0].Table.Columns.Contains("amount"))
            {
                foreach (var r in rowList)
                {
                    if (r["amount"] == DBNull.Value) continue;
                    var colType = r.Table.Columns["amount"].DataType;
                    if (colType == typeof(decimal) || colType == typeof(decimal?))
                    {
                        revenue += r.Field<decimal?>("amount") ?? 0m;
                    }
                    else
                    {
                        if (decimal.TryParse(Convert.ToString(r["amount"]), out var v)) revenue += v;
                    }
                }
            }

            int confirmed = 0;
            int cancelled = 0;
            if (rowList.Count > 0 && rowList[0].Table.Columns.Contains("status"))
            {
                foreach (var r in rowList)
                {
                    var s = (r["status"] == DBNull.Value) ? string.Empty : Convert.ToString(r["status"]).Trim();
                    if (string.Equals(s, "Confirmed", StringComparison.OrdinalIgnoreCase)) confirmed++;
                    else if (string.Equals(s, "Cancelled", StringComparison.OrdinalIgnoreCase) || string.Equals(s, "Canceled", StringComparison.OrdinalIgnoreCase)) cancelled++;
                }
            }

            // Ensure update happens on UI thread
            if (this.InvokeRequired)
            {
                this.BeginInvoke((Action)(() => UpdateStatLabels(total, revenue, confirmed, cancelled)));
            }
            else
            {
                UpdateStatLabels(total, revenue, confirmed, cancelled);
            }
        }

        // Single place to update labels and refresh them
        private void UpdateStatLabels(int total, decimal revenue, int confirmed, int cancelled)
        {
            // lblTotalBookings exists in designer; update it
           // lblTotalBookings.Text = $"Total Bookings: {total}";

            // txtamount holds the revenue display in the designer
            if (txtamount != null)
            {
                txtamount.Text = $"R{revenue:N2}";
            }

            // txttotalbookings is a label in the designer to show the numeric total
            if (txttotalbookings != null)
            {
                txttotalbookings.Text = total.ToString();
            }

            // force repaint in case UI didn't refresh
          //  lblTotalBookings.Refresh();
            txtamount?.Refresh();
            txttotalbookings?.Refresh();
        }

        // ExportReportToPdf and other helpers remain in this file unchanged (ensure they exist)
        // Hide specific columns (if present) so the grid doesn't display them.
        private void HideUnwantedColumns(DataGridView dgv)
        {
            if (dgv == null || dgv.Columns == null) return;

            // canonical column names from your DataTable
            var columnNames = new[] { "guest_id", "staff_id", "status" };

            foreach (var name in columnNames)
            {
                // try direct column name first (auto-generated columns use DataColumn.ColumnName)
                if (dgv.Columns.Contains(name))
                {
                    dgv.Columns[name].Visible = false;
                    continue;
                }

                // fallback: match header text variants (ignore underscores/spaces and case)
                var normalizedTarget = name.Replace("_", "").Replace(" ", "");
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    var normalizedHeader = (col.HeaderText ?? col.Name ?? string.Empty).Replace("_", "").Replace(" ", "");
                    if (string.Equals(normalizedHeader, normalizedTarget, StringComparison.OrdinalIgnoreCase))
                    {
                        col.Visible = false;
                        break;
                    }
                }
            }
        }

        // Designer-forwarded handlers kept for compatibility
        private void dailyreport_Load_1(object sender, EventArgs e) 
        { Dailyreport_Load(sender, e); }
        private void lblTotalBookings_Click(object sender, EventArgs e) { }
        private void btnRefresh_Click_1(object sender, EventArgs e) { BtnRefresh_Click(sender, e); }
        private void btnGenerate_Click_1(object sender, EventArgs e) { BtnGenerate_Click(sender, e); }
        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void groupFilter_Enter(object sender, EventArgs e) { }

        private void dtpFrom_ValueChanged_1(object sender, EventArgs e)
        {
            if (_isLoading) return;
            _userTriggeredFilter = true;
            try { GenerateReportForRange(); }
            finally { _userTriggeredFilter = false; }
        }

        private void dtpTo_ValueChanged_1(object sender, EventArgs e)
        {
            if (_isLoading) return;
            _userTriggeredFilter = true;
            try { GenerateReportForRange(); }
            finally { _userTriggeredFilter = false; }
        }

        private void mixrevenue_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_isLoading) return;
            _userTriggeredFilter = true;
            try { GenerateReportForRange(); }
            finally { _userTriggeredFilter = false; }
        }
    }
}

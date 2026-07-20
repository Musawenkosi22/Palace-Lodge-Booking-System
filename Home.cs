using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.GroupWst20DataSet2TableAdapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsApp1
{
    public partial class Home : Form
    {
        private Timer _sloganTimer;
        private Timer _typeTimer;
        private int _sloganIndex = 0;
        private int _charIndex = 0;
        private string _currentSlogan = "";
        string message = "";
        int index = 0;
        public string LoggedInFullName { get; set; }
        public static bool IsReceptionist = false;

        private Dictionary<string, (Color top, Color bottom)> _cardColors
            = new Dictionary<string, (Color, Color)>();

        private readonly string[] _slogans = new string[]
        {
            "🏨  Welcome to Palace Lodge — Your Home Away From Home!",
            "💰  Affordable Rooms, Luxury Comfort — Only at Palace Lodge!",
            "✨  Spotlessly Clean Rooms, Every Single Day.",
            "📍  Conveniently Located at Varsity Drive — Right Where You Need Us!",
            "🛏️  Rest Easy. Sleep Peacefully. Wake Up Refreshed.",
            "🔒  Your Safety & Security is Our Top Priority.",
            "💡  Modern Amenities at Prices That Won't Break the Bank.",
            "🌟  5-Star Experience, Student-Friendly Prices!",
            "📶  Free Wi-Fi — Stay Connected While You Stay With Us.",
            "🍽️  A Comfortable Stay Starts With a Comfortable Room.",
            "🤝  Friendly Staff, Ready to Assist You 24/7.",
            "🏡  More Than Just a Lodge — It's a Community.",
            "🎓  The #1 Choice for Students at Varsity Drive!",
            "🚿  Hot Showers, Clean Linen & a Smile — Every Day.",
            "⭐  Palace Lodge — Where Comfort Meets Affordability!"
        };

        private Timer _slideshowTimer;
        private int _slideIndex = 0;

        private readonly string[,] _rooms = new string[,]
        {
            { "Palace Gate View",  "",              "r16.jpeg" },
            { "Palace Rates",      "R230",          "r17.jpeg" },
            { "Single Room",       "R1800 / day",   "r1.jpeg"  },
            { "Double Room",       "R1500 / stay",  "r2.jpeg"  },
            { "Single Room",       "R850 / hour",   "r3.jpeg"  },
            { "Double Room",       "R1500 / day",   "r4.jpeg"  },
            { "Deluxe Room",       "R1800 / day",   "r5.jpeg"  },
            { "Single Room",       "R850 / stay",   "r6.jpg"   },
            { "Suite Room",        "R2500 / hour",  "r7.jpg"   },
            { "Suite Room",        "R2500 / day",   "r8.jpg"   },
            { "Passage Rooms",     "",              "r9.jpg"   },
            { "Double Room",       "R1500 / stay",  "r10.jpg"  },
            { "Single Room",       "R850 / hour",   "r11.jpg"  },
            { "Seating Room",      "R500 / day",    "r12.jpg"  },
            { "Deluxe Room",       "R1800 / day",   "r13.jpg"  },
            { "Double Room",       "R1500 / stay",  "r14.jpg"  },
            { "Suite Room",        "R2500 / day",   "r15.jpg"  }
        };

        // ══════════════════════════════════════════
        //  Constructor
        // ══════════════════════════════════════════
        public Home()
        {
            InitializeComponent();
            SetupTimers();

            // initialize missing timers and wire their Tick handlers (keeps behaviour same as before)
            timer1 = new Timer();
            timer1.Interval = 1000; // update clock every second
            timer1.Tick += timer1_Tick;
            timer1.Start();

            timer2 = new Timer();
            timer2.Interval = 50; // interval will be adjusted/started in Home_Load; safe default
            timer2.Tick += timer2_Tick;
            // don't start timer2 here; Home_Load sets Interval and starts it

            StartNextSlogan();
         
        }

        // ══════════════════════════════════════════
        //  HOME LOAD
        // ══════════════════════════════════════════
        private void Home_Load(object sender, EventArgs e)
        {
            LoadCheckoutCard();
            pnlRevenue.Visible = !IsReceptionist;

            try
            {
                this.bookingTableAdapter.Fill(this.groupWst20DataSet1.Booking);

                var roomAdapter = new RoomTableAdapter();
                var rooms = roomAdapter.GetData();

                int totalRooms = rooms.Count;
                int occupiedRooms = rooms.Count(r => string.Equals(r.status, "occupied",
                                        StringComparison.OrdinalIgnoreCase));
                int availableRooms = rooms.Count(r =>
                    string.Equals(r.status, "available", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.status, "avaible", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.status, "vacant", StringComparison.OrdinalIgnoreCase));

                var bookings = this.bookingTableAdapter.GetData();
                decimal revenue = (bookings != null && bookings.Count > 0)
                    ? bookings.Sum(b => b.amount) : 0m;

                StyleCard(pnlTotalRooms,
                    "🏨", "Total Rooms", totalRooms.ToString(),
                    Color.FromArgb(30, 80, 162),
                    Color.FromArgb(20, 55, 120));

                StyleCard(pnlOccupiedRooms,
                    "🔴", "Occupied Rooms", occupiedRooms.ToString(),
                    Color.FromArgb(180, 40, 40),
                    Color.FromArgb(130, 20, 20));

                StyleCard(pnlAvailableRooms,
                    "✅", "Available Rooms", availableRooms.ToString(),
                    Color.FromArgb(30, 130, 76),
                    Color.FromArgb(20, 90, 50));

                StyleCard(pnlRevenue,
                    "💰", "Total Revenue", "R" + revenue.ToString("N0"),
                    Color.FromArgb(160, 110, 10),
                    Color.FromArgb(110, 75, 5));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }

            string fullName = "User";
            try
            {
                string connString = System.Configuration.ConfigurationManager
                    .ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"]
                    .ConnectionString;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT full_name FROM Staff WHERE staff_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", UserSession.StaffID);
                        object result = cmd.ExecuteScalar();
                        if (result != null) fullName = result.ToString();
                    }
                }
            }
            catch { }

            message = "Welcome Back, " + fullName + "";
            index = 0;
            lblWelcome.Text = "";
            timer2.Interval = 50;
            timer2.Start();
        }

        // ══════════════════════════════════════════
        //  LOAD CHECKOUT CARD
        // ══════════════════════════════════════════
        private void LoadCheckoutCard()
        {
            // Not a receptionist — remove card if present and exit
            if (!IsReceptionist)
            {
                var oldCard = this.Controls.Find("pnlCheckoutCard", true).FirstOrDefault() as Panel;
                if (oldCard != null)
                {
                    this.Controls.Remove(oldCard);
                    oldCard.Dispose();
                }
                return;
            }

            var checkouts = new List<(string Room, DateTime Date)>();
            try
            {
                string connString = ConfigurationManager
                    .ConnectionStrings["WindowsFormsApp1.Properties.Settings.GroupWst20ConnectionString"]
                    .ConnectionString;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT TOP 5 
                            br.room_number,
                            b.check_out_datetime
                        FROM Booking b
                        INNER JOIN BookedRoom br ON b.booking_id = br.booking_id
                        WHERE CAST(b.check_out_datetime AS DATE) >= CAST(GETDATE() AS DATE)
                          AND CAST(b.check_out_datetime AS DATE) <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))
                          AND b.status = 'Confirmed'
                        ORDER BY b.check_out_datetime ASC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            checkouts.Add((
                                "Room " + reader["room_number"].ToString(),
                                Convert.ToDateTime(reader["check_out_datetime"])
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Checkout card error: " + ex.Message);
            }

            // If card already exists just update data and repaint
            var existingPanel = this.Controls
                .Find("pnlCheckoutCard", true).FirstOrDefault() as Panel;
            if (existingPanel != null)
            {
                existingPanel.Tag = checkouts;
                existingPanel.BringToFront();
                existingPanel.Invalidate();
                return;
            }

            // ── Build new card ──
            var card = new Panel();
            card.Size = new Size(340, 290);
            card.Location = new Point(1090, 90);
            card.Cursor = Cursors.Hand;
            card.Tag = checkouts;
            card.Name = "pnlCheckoutCard";

            card.Paint += CheckoutCard_Paint;
            card.MouseClick += CheckoutCard_MouseClick;

            this.Controls.Add(card);
            card.BringToFront();
        }

        // ══════════════════════════════════════════
        //  CHECKOUT CARD PAINT
        // ══════════════════════════════════════════
        private void CheckoutCard_Paint(object sender, PaintEventArgs e)
        {
            var card = sender as Panel;
            if (card == null) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = card.Width, h = card.Height;

            // Background
            using (var bg = new LinearGradientBrush(
                new Rectangle(0, 0, w, h),
                Color.FromArgb(15, 55, 90),
                Color.FromArgb(8, 35, 60),
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(bg, RoundedRect(new Rectangle(0, 0, w, h), 14));
            }

            // Shine
            using (var shine = new LinearGradientBrush(
                new Rectangle(0, 0, w, h / 2),
                Color.FromArgb(30, 255, 255, 255),
                Color.FromArgb(0, 255, 255, 255),
                LinearGradientMode.Vertical))
            {
                g.FillPath(shine, RoundedRect(new Rectangle(0, 0, w, h / 2), 14));
            }

            // Amber accent bar
            using (var accent = new SolidBrush(Color.FromArgb(255, 165, 0)))
                g.FillRectangle(accent, 0, 20, 5, h - 40);

            // Border
            using (var border = new Pen(Color.FromArgb(60, 255, 255, 255), 1.5f))
                g.DrawPath(border, RoundedRect(new Rectangle(1, 1, w - 2, h - 2), 14));

            // Warning icon
            using (var iconFont = new Font("Segoe UI Emoji", 14))
            using (var iconBrush = new SolidBrush(Color.FromArgb(255, 200, 60)))
                g.DrawString("⚠️", iconFont, iconBrush, new PointF(10, 10));

            // Heading
            using (var titleFont = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(255, 200, 60)))
                g.DrawString("CHECKOUTS DUE SOON", titleFont, titleBrush, new PointF(38, 15));

            // Divider
            using (var line = new Pen(Color.FromArgb(80, 255, 255, 255), 1f))
                g.DrawLine(line, 10, 44, w - 10, 44);

            // Column headers
            using (var hdrFont = new Font("Segoe UI", 8, FontStyle.Bold))
            using (var hdrBrush = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
            {
                g.DrawString("ROOM", hdrFont, hdrBrush, new PointF(14, 52));
                g.DrawString("CHECKOUT DATE & TIME", hdrFont, hdrBrush, new PointF(130, 52));
            }

            // Second divider
            using (var line2 = new Pen(Color.FromArgb(40, 255, 255, 255), 1f))
                g.DrawLine(line2, 10, 68, w - 10, 68);

            var list = card.Tag as List<(string Room, DateTime Date)>;

            if (list == null || list.Count == 0)
            {
                using (var noFont = new Font("Segoe UI", 9, FontStyle.Italic))
                using (var noBrush = new SolidBrush(Color.FromArgb(180, 255, 255, 255)))
                    g.DrawString("✅  No checkouts in the next 7 days",
                        noFont, noBrush, new PointF(14, 80));
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    float y = 74 + i * 42;

                    // Alternating row bg
                    if (i % 2 == 0)
                    {
                        using (var rowBrush = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
                            g.FillRectangle(rowBrush, 10, y, w - 20, 36);
                    }

                    int daysLeft = (list[i].Date.Date - DateTime.Today).Days;

                    Color badgeColor = daysLeft == 0 ? Color.FromArgb(200, 40, 40)
                                     : daysLeft <= 2 ? Color.FromArgb(210, 120, 0)
                                     : Color.FromArgb(25, 130, 76);

                    // Room number
                    using (var roomFont = new Font("Segoe UI", 10, FontStyle.Bold))
                    using (var roomBrush = new SolidBrush(Color.White))
                        g.DrawString(list[i].Room, roomFont, roomBrush, new PointF(14, y + 2));

                    // Click hint
                    using (var hintFont = new Font("Segoe UI", 7, FontStyle.Italic))
                    using (var hintBrush = new SolidBrush(Color.FromArgb(130, 255, 255, 255)))
                        g.DrawString("click to view →", hintFont, hintBrush, new PointF(14, y + 22));

                    // Date & Time
                    using (var dateFont = new Font("Segoe UI", 8, FontStyle.Regular))
                    using (var dateBrush = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
                        g.DrawString(list[i].Date.ToString("dd MMM yyyy  HH:mm"),
                            dateFont, dateBrush, new PointF(130, y + 10));

                    // Badge
                    string badge = daysLeft == 0 ? "TODAY"
                                 : daysLeft == 1 ? "TOMORROW"
                                 : daysLeft + " DAYS";

                    var badgeRect = new Rectangle(w - 82, (int)y + 8, 72, 18);
                    using (var badgeBrush = new SolidBrush(badgeColor))
                        g.FillPath(badgeBrush, RoundedRect(badgeRect, 6));

                    using (var badgeFont = new Font("Segoe UI", 7, FontStyle.Bold))
                    using (var badgeText = new SolidBrush(Color.White))
                    {
                        var sf = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };
                        g.DrawString(badge, badgeFont, badgeText,
                            new RectangleF(w - 82, y + 8, 72, 18), sf);
                    }

                    // Row separator
                    using (var sep = new Pen(Color.FromArgb(20, 255, 255, 255), 1f))
                        g.DrawLine(sep, 10, y + 38, w - 10, y + 38);
                }
            }

            // Footer
            using (var footerFont = new Font("Segoe UI", 7, FontStyle.Italic))
            using (var footerBrush = new SolidBrush(Color.FromArgb(100, 255, 255, 255)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("Showing next 7 days  ·  " + DateTime.Now.ToString("dd MMM yyyy"),
                    footerFont, footerBrush,
                    new RectangleF(0, h - 22, w, 18), sf);
            }
        }

        // ══════════════════════════════════════════
        //  CHECKOUT CARD CLICK — open ViewBooking
        // ══════════════════════════════════════════
        private void CheckoutCard_MouseClick(object sender, MouseEventArgs e)
        {
            var card = sender as Panel;
            if (card == null) return;

            var list = card.Tag as List<(string Room, DateTime Date)>;
            if (list == null || list.Count == 0) return;

            for (int i = 0; i < list.Count; i++)
            {
                float rowY = 74 + i * 42;
                if (e.Y >= rowY && e.Y <= rowY + 42)
                {
                    string roomNumber = list[i].Room.Replace("Room ", "").Trim();

                    // Use Form1's OpenForm so MDI navigation stays intact
                    var mainForm = this.MdiParent as Form1;
                    if (mainForm != null)
                    {
                        mainForm.OpenForm(new ViewBooking(roomNumber));
                    }
                    break;
                }


            }
        }

        // ══════════════════════════════════════════
        //  REFRESH CHECKOUT CARD (called from ViewBooking after checkout)
        // ══════════════════════════════════════════
        public void RefreshCheckoutCard()
        {
            if (IsReceptionist)
                LoadCheckoutCard();
        }

        // ══════════════════════════════════════════
        //  STYLE CARD
        // ══════════════════════════════════════════
        private void StyleCard(Panel panel, string icon, string title,
                               string value, Color colorTop, Color colorBottom)
        {
            panel.Tag = new string[] { icon, title, value };
            panel.Size = new Size(220, 110);
            panel.Cursor = Cursors.Hand;

            panel.Paint -= CardPanel_Paint;
            panel.Paint += CardPanel_Paint;

            _cardColors[panel.Name] = (colorTop, colorBottom);

            panel.MouseEnter += (s, ev) =>
            {
                panel.Size = new Size(226, 116);
                panel.Invalidate();
            };
            panel.MouseLeave += (s, ev) =>
            {
                panel.Size = new Size(220, 110);
                panel.Invalidate();
            };

            panel.Invalidate();
        }

        // ══════════════════════════════════════════
        //  CARD PAINT
        // ══════════════════════════════════════════
        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            var data = panel.Tag as string[];
            if (data == null || data.Length < 3) return;

            string icon = data[0];
            string title = data[1];
            string value = data[2];

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = panel.Width;
            int h = panel.Height;

            (Color top, Color bottom) colors = _cardColors.ContainsKey(panel.Name)
                ? _cardColors[panel.Name]
                : (Color.DarkGray, Color.Black);

            using (var brush = new LinearGradientBrush(
                new Rectangle(0, 0, w, h),
                colors.top, colors.bottom,
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(brush, RoundedRect(new Rectangle(0, 0, w, h), 14));
            }

            using (var shine = new LinearGradientBrush(
                new Rectangle(0, 0, w, h / 2),
                Color.FromArgb(40, 255, 255, 255),
                Color.FromArgb(0, 255, 255, 255),
                LinearGradientMode.Vertical))
            {
                g.FillPath(shine, RoundedRect(new Rectangle(0, 0, w, h / 2), 14));
            }

            using (var goldBrush = new SolidBrush(Color.FromArgb(212, 175, 55)))
                g.FillRectangle(goldBrush, 0, 20, 5, h - 40);

            using (var iconFont = new Font("Segoe UI Emoji", 22, FontStyle.Regular))
            using (var whiteBrush = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
                g.DrawString(icon, iconFont, whiteBrush, new PointF(12, 10));

            using (var titleFont = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
                g.DrawString(title.ToUpper(), titleFont, titleBrush, new PointF(14, 50));

            using (var valueFont = new Font("Segoe UI", 18, FontStyle.Bold))
            using (var valueBrush = new SolidBrush(Color.White))
                g.DrawString(value, valueFont, valueBrush, new PointF(14, 66));

            using (var borderPen = new Pen(Color.FromArgb(60, 255, 255, 255), 1.5f))
                g.DrawPath(borderPen, RoundedRect(new Rectangle(1, 1, w - 2, h - 2), 14));
        }

        // ══════════════════════════════════════════
        //  ROUNDED RECTANGLE HELPER
        // ══════════════════════════════════════════
        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.X + bounds.Width - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.X + bounds.Width - d, bounds.Y + bounds.Height - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Y + bounds.Height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

  
        private void SetupTimers()
        {
            _typeTimer = new Timer();
            _typeTimer.Interval = 40;
            _sloganTimer = new Timer();
            _sloganTimer.Interval = 2000;
            _sloganTimer.Tick += (s, e) =>
            {
                _sloganTimer.Stop();
                _sloganIndex = (_sloganIndex + 1) % _slogans.Length;
                StartNextSlogan();
            };
        }

        private void StartNextSlogan()
        {
            _typeTimer.Stop();
            _sloganTimer.Stop();
            _charIndex = 0;
            _currentSlogan = _slogans[_sloganIndex];
           
            _typeTimer.Start();
        }

 
        


        // ══════════════════════════════════════════
        //  TIMERS & MISC
        // ══════════════════════════════════════════
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (lblDateTime != null)
            {
                lblDateTime.Text =
                    DateTime.Now.ToString("dddd, dd MMMM yyyy") + "\n" +
                    "🕒 " + DateTime.Now.ToString("HH:mm:ss");
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (index < message.Length)
            {
                lblWelcome.Text += message[index];
                index++;
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e) { }
        private void panelHeader_Paint(object sender, PaintEventArgs e) { }
        private void panelClock_Paint(object sender, PaintEventArgs e) { }
        private void timerClock_Tick(object sender, EventArgs e) { }
        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void pnlRevenue_Paint(object sender, PaintEventArgs e) { }
        private void pnlAvailableRooms_Paint(object sender, PaintEventArgs e) { }
    }
}
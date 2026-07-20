using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class SigningOut : Form
    {
        private Timer _animTimer;
        private Timer _closeTimer;
        private int _angle = 0;
        private Label _lblText;

        public SigningOut()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Size = new Size(400, 350);
            this.DoubleBuffered = true;

            // Signing Out text label
            _lblText = new Label();
            _lblText.Text = "Signing Out";
            _lblText.ForeColor = Color.White;
            _lblText.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            _lblText.AutoSize = false;
            _lblText.Size = new Size(400, 40);
            _lblText.Location = new Point(0, 260);
            _lblText.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(_lblText);

            // Animation timer — rotates the circle
            _animTimer = new Timer();
            _animTimer.Interval = 20;
            _animTimer.Tick += AnimTimer_Tick;
            _animTimer.Start();

            // Close timer — closes after 2.5 seconds
            _closeTimer = new Timer();
            _closeTimer.Interval = 2500;
            _closeTimer.Tick += CloseTimer_Tick;
            _closeTimer.Start();
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            _angle = (_angle + 8) % 360;
            this.Invalidate(); // triggers OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = this.Width / 2;
            int cy = 130;
            int radius = 60;
            int thickness = 8;

            // Background circle (dark track)
            using (Pen trackPen = new Pen(Color.FromArgb(40, 60, 90), thickness))
            {
                trackPen.StartCap = LineCap.Round;
                trackPen.EndCap = LineCap.Round;
                g.DrawEllipse(trackPen,
                    cx - radius, cy - radius,
                    radius * 2, radius * 2);
            }

            // Spinning arc
            using (Pen arcPen = new Pen(Color.FromArgb(56, 189, 248), thickness))
            {
                arcPen.StartCap = LineCap.Round;
                arcPen.EndCap = LineCap.Round;
                g.DrawArc(arcPen,
                    cx - radius, cy - radius,
                    radius * 2, radius * 2,
                    _angle, 90); // 90 degree arc that spins
            }

            // Second arc for nice effect
            using (Pen arcPen2 = new Pen(Color.FromArgb(30, 120, 200), thickness - 2))
            {
                arcPen2.StartCap = LineCap.Round;
                arcPen2.EndCap = LineCap.Round;
                g.DrawArc(arcPen2,
                    cx - radius, cy - radius,
                    radius * 2, radius * 2,
                    _angle + 180, 60);
            }
        }

        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            _closeTimer.Stop();
            _animTimer.Stop();
            this.Close();
        }

        private void SigningOut_Load(object sender, EventArgs e) { }
    }
}
namespace WindowsFormsApp1
{
    partial class Home
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlTotalRooms = new System.Windows.Forms.Panel();
            this.pnlOccupiedRooms = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblOccupiedRooms = new System.Windows.Forms.Label();
            this.pnlAvailableRooms = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblAvailableRooms = new System.Windows.Forms.Label();
            this.pnlRevenue = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.bookingidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.checkindatetimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.checkoutdatetimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookingBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.groupWst20DataSet1 = new WindowsFormsApp1.GroupWst20DataSet1();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.bookingTableAdapter = new WindowsFormsApp1.GroupWst20DataSet1TableAdapters.BookingTableAdapter();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.panelBookings = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlOccupiedRooms.SuspendLayout();
            this.pnlAvailableRooms.SuspendLayout();
            this.pnlRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookingBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupWst20DataSet1)).BeginInit();
            this.panelBookings.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelHeader.Controls.Add(this.label5);
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Controls.Add(this.lblDateTime);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1725, 92);
            this.panelHeader.TabIndex = 4;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label5.Location = new System.Drawing.Point(114, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(249, 46);
            this.label5.TabIndex = 15;
            this.label5.Text = "alace Lodge";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(21, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // lblDateTime
            // 
            this.lblDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblDateTime.Location = new System.Drawing.Point(1218, 23);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(26, 25);
            this.lblDateTime.TabIndex = 2;
            this.lblDateTime.Text = "D";
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblWelcome.Location = new System.Drawing.Point(479, 23);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(0, 46);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            // 
            // pnlTotalRooms
            // 
            this.pnlTotalRooms.BackColor = System.Drawing.Color.White;
            this.pnlTotalRooms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalRooms.Location = new System.Drawing.Point(162, 167);
            this.pnlTotalRooms.Name = "pnlTotalRooms";
            this.pnlTotalRooms.Size = new System.Drawing.Size(263, 158);
            this.pnlTotalRooms.TabIndex = 5;
            // 
            // pnlOccupiedRooms
            // 
            this.pnlOccupiedRooms.BackColor = System.Drawing.Color.Honeydew;
            this.pnlOccupiedRooms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOccupiedRooms.Controls.Add(this.label2);
            this.pnlOccupiedRooms.Controls.Add(this.lblOccupiedRooms);
            this.pnlOccupiedRooms.Location = new System.Drawing.Point(484, 167);
            this.pnlOccupiedRooms.Name = "pnlOccupiedRooms";
            this.pnlOccupiedRooms.Size = new System.Drawing.Size(263, 158);
            this.pnlOccupiedRooms.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 0;
            // 
            // lblOccupiedRooms
            // 
            this.lblOccupiedRooms.AutoSize = true;
            this.lblOccupiedRooms.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblOccupiedRooms.Location = new System.Drawing.Point(20, 45);
            this.lblOccupiedRooms.Name = "lblOccupiedRooms";
            this.lblOccupiedRooms.Size = new System.Drawing.Size(0, 54);
            this.lblOccupiedRooms.TabIndex = 1;
            // 
            // pnlAvailableRooms
            // 
            this.pnlAvailableRooms.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlAvailableRooms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAvailableRooms.Controls.Add(this.label3);
            this.pnlAvailableRooms.Controls.Add(this.lblAvailableRooms);
            this.pnlAvailableRooms.Location = new System.Drawing.Point(821, 167);
            this.pnlAvailableRooms.Name = "pnlAvailableRooms";
            this.pnlAvailableRooms.Size = new System.Drawing.Size(263, 158);
            this.pnlAvailableRooms.TabIndex = 7;
            this.pnlAvailableRooms.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAvailableRooms_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 16);
            this.label3.TabIndex = 0;
            // 
            // lblAvailableRooms
            // 
            this.lblAvailableRooms.AutoSize = true;
            this.lblAvailableRooms.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblAvailableRooms.Location = new System.Drawing.Point(20, 45);
            this.lblAvailableRooms.Name = "lblAvailableRooms";
            this.lblAvailableRooms.Size = new System.Drawing.Size(0, 54);
            this.lblAvailableRooms.TabIndex = 1;
            // 
            // pnlRevenue
            // 
            this.pnlRevenue.BackColor = System.Drawing.Color.LemonChiffon;
            this.pnlRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRevenue.Controls.Add(this.label4);
            this.pnlRevenue.Controls.Add(this.lblRevenue);
            this.pnlRevenue.Location = new System.Drawing.Point(1174, 167);
            this.pnlRevenue.Name = "pnlRevenue";
            this.pnlRevenue.Size = new System.Drawing.Size(263, 158);
            this.pnlRevenue.TabIndex = 8;
            this.pnlRevenue.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRevenue_Paint);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 16);
            this.label4.TabIndex = 0;
            // 
            // lblRevenue
            // 
            this.lblRevenue.AutoSize = true;
            this.lblRevenue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblRevenue.Location = new System.Drawing.Point(20, 45);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(0, 46);
            this.lblRevenue.TabIndex = 1;
            // 
            // dgvBookings
            // 
            this.dgvBookings.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvBookings.AutoGenerateColumns = false;
            this.dgvBookings.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBookings.ColumnHeadersHeight = 29;
            this.dgvBookings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.bookingidDataGridViewTextBoxColumn,
            this.bookingdateDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.paymentdateDataGridViewTextBoxColumn,
            this.amountDataGridViewTextBoxColumn,
            this.checkindatetimeDataGridViewTextBoxColumn,
            this.checkoutdatetimeDataGridViewTextBoxColumn});
            this.dgvBookings.DataSource = this.bookingBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.RoyalBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBookings.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBookings.EnableHeadersVisualStyles = false;
            this.dgvBookings.Location = new System.Drawing.Point(12, 3);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.RowHeadersWidth = 51;
            this.dgvBookings.Size = new System.Drawing.Size(1105, 224);
            this.dgvBookings.TabIndex = 0;
            this.dgvBookings.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBookings_CellContentClick);
            // 
            // bookingidDataGridViewTextBoxColumn
            // 
            this.bookingidDataGridViewTextBoxColumn.DataPropertyName = "booking_id";
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            this.bookingidDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.bookingidDataGridViewTextBoxColumn.HeaderText = "booking_id";
            this.bookingidDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.bookingidDataGridViewTextBoxColumn.Name = "bookingidDataGridViewTextBoxColumn";
            this.bookingidDataGridViewTextBoxColumn.ReadOnly = true;
            this.bookingidDataGridViewTextBoxColumn.Width = 50;
            // 
            // bookingdateDataGridViewTextBoxColumn
            // 
            this.bookingdateDataGridViewTextBoxColumn.DataPropertyName = "booking_date";
            this.bookingdateDataGridViewTextBoxColumn.HeaderText = "booking_date";
            this.bookingdateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.bookingdateDataGridViewTextBoxColumn.Name = "bookingdateDataGridViewTextBoxColumn";
            this.bookingdateDataGridViewTextBoxColumn.Width = 125;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "status";
            this.statusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.Width = 125;
            // 
            // paymentdateDataGridViewTextBoxColumn
            // 
            this.paymentdateDataGridViewTextBoxColumn.DataPropertyName = "payment_date";
            this.paymentdateDataGridViewTextBoxColumn.HeaderText = "payment_date";
            this.paymentdateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.paymentdateDataGridViewTextBoxColumn.Name = "paymentdateDataGridViewTextBoxColumn";
            this.paymentdateDataGridViewTextBoxColumn.Width = 125;
            // 
            // amountDataGridViewTextBoxColumn
            // 
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "amount";
            this.amountDataGridViewTextBoxColumn.HeaderText = "amount";
            this.amountDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.Width = 125;
            // 
            // checkindatetimeDataGridViewTextBoxColumn
            // 
            this.checkindatetimeDataGridViewTextBoxColumn.DataPropertyName = "check_in_datetime";
            this.checkindatetimeDataGridViewTextBoxColumn.HeaderText = "check_in_datetime";
            this.checkindatetimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.checkindatetimeDataGridViewTextBoxColumn.Name = "checkindatetimeDataGridViewTextBoxColumn";
            this.checkindatetimeDataGridViewTextBoxColumn.Width = 125;
            // 
            // checkoutdatetimeDataGridViewTextBoxColumn
            // 
            this.checkoutdatetimeDataGridViewTextBoxColumn.DataPropertyName = "check_out_datetime";
            this.checkoutdatetimeDataGridViewTextBoxColumn.HeaderText = "check_out_datetime";
            this.checkoutdatetimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.checkoutdatetimeDataGridViewTextBoxColumn.Name = "checkoutdatetimeDataGridViewTextBoxColumn";
            this.checkoutdatetimeDataGridViewTextBoxColumn.Width = 125;
            // 
            // bookingBindingSource
            // 
            this.bookingBindingSource.DataMember = "Booking";
            this.bookingBindingSource.DataSource = this.groupWst20DataSet1;
            // 
            // groupWst20DataSet1
            // 
            this.groupWst20DataSet1.DataSetName = "GroupWst20DataSet1";
            this.groupWst20DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 30;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // bookingTableAdapter
            // 
            this.bookingTableAdapter.ClearBeforeFill = true;
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Interval = 30;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // panelBookings
            // 
            this.panelBookings.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelBookings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBookings.Controls.Add(this.dgvBookings);
            this.panelBookings.Location = new System.Drawing.Point(12, 372);
            this.panelBookings.Name = "panelBookings";
            this.panelBookings.Size = new System.Drawing.Size(1166, 232);
            this.panelBookings.TabIndex = 10;
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1725, 768);
            this.Controls.Add(this.pnlRevenue);
            this.Controls.Add(this.pnlAvailableRooms);
            this.Controls.Add(this.pnlOccupiedRooms);
            this.Controls.Add(this.pnlTotalRooms);
            this.Controls.Add(this.panelBookings);
            this.Controls.Add(this.panelHeader);
            this.Name = "Home";
            this.Text = "Home";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Home_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlOccupiedRooms.ResumeLayout(false);
            this.pnlOccupiedRooms.PerformLayout();
            this.pnlAvailableRooms.ResumeLayout(false);
            this.pnlAvailableRooms.PerformLayout();
            this.pnlRevenue.ResumeLayout(false);
            this.pnlRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookingBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupWst20DataSet1)).EndInit();
            this.panelBookings.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel pnlTotalRooms;
        private System.Windows.Forms.Panel pnlOccupiedRooms;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblOccupiedRooms;
        private System.Windows.Forms.Panel pnlAvailableRooms;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblAvailableRooms;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Timer timer1;
        private GroupWst20DataSet1 groupWst20DataSet1;
        private System.Windows.Forms.BindingSource bookingBindingSource;
        private GroupWst20DataSet1TableAdapters.BookingTableAdapter bookingTableAdapter;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelBookings;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookingdateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentdateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn checkindatetimeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn checkoutdatetimeDataGridViewTextBoxColumn;
        public System.Windows.Forms.Panel pnlRevenue;
    }
}
namespace WindowsFormsApp1
{
    partial class CleaningSchedule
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CleaningSchedule));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label13 = new System.Windows.Forms.Label();
            this.Roomview = new System.Windows.Forms.DataGridView();
            this.markbtn = new System.Windows.Forms.Button();
            this.Export = new System.Windows.Forms.Button();
            this.cmbCleaner = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Roomview)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1274, 75);
            this.panel1.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(118, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(249, 46);
            this.label3.TabIndex = 13;
            this.label3.Text = "alace Lodge";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label13.Location = new System.Drawing.Point(439, 16);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(497, 46);
            this.label13.TabIndex = 11;
            this.label13.Text = "Rooms Needing Cleaning";
            // 
            // Roomview
            // 
            this.Roomview.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Roomview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Roomview.Location = new System.Drawing.Point(155, 176);
            this.Roomview.Name = "Roomview";
            this.Roomview.RowHeadersWidth = 51;
            this.Roomview.RowTemplate.Height = 24;
            this.Roomview.Size = new System.Drawing.Size(883, 272);
            this.Roomview.TabIndex = 15;
            this.Roomview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Roomview_CellContentClick);
            // 
            // markbtn
            // 
            this.markbtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.markbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.markbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.markbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.markbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.markbtn.Location = new System.Drawing.Point(289, 487);
            this.markbtn.Name = "markbtn";
            this.markbtn.Size = new System.Drawing.Size(299, 55);
            this.markbtn.TabIndex = 16;
            this.markbtn.Text = "Mark As Clean ";
            this.markbtn.UseVisualStyleBackColor = false;
            this.markbtn.Click += new System.EventHandler(this.markbtn_Click);
            // 
            // Export
            // 
            this.Export.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Export.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Export.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.Export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Export.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Export.Location = new System.Drawing.Point(655, 487);
            this.Export.Name = "Export";
            this.Export.Size = new System.Drawing.Size(290, 55);
            this.Export.TabIndex = 17;
            this.Export.Text = "Export Schedule";
            this.Export.UseVisualStyleBackColor = false;
            this.Export.Click += new System.EventHandler(this.Export_Click);
            // 
            // cmbCleaner
            // 
            this.cmbCleaner.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbCleaner.FormattingEnabled = true;
            this.cmbCleaner.Location = new System.Drawing.Point(839, 146);
            this.cmbCleaner.Name = "cmbCleaner";
            this.cmbCleaner.Size = new System.Drawing.Size(199, 24);
            this.cmbCleaner.TabIndex = 18;
            this.cmbCleaner.SelectedIndexChanged += new System.EventHandler(this.cmbCleaner_SelectedIndexChanged);
            // 
            // CleaningSchedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1274, 570);
            this.Controls.Add(this.cmbCleaner);
            this.Controls.Add(this.Export);
            this.Controls.Add(this.markbtn);
            this.Controls.Add(this.Roomview);
            this.Controls.Add(this.panel1);
            this.Name = "CleaningSchedule";
            this.Text = "CleaningSchedule";
            this.Load += new System.EventHandler(this.CleaningSchedule_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Roomview)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView Roomview;
        private System.Windows.Forms.Button markbtn;
        private System.Windows.Forms.Button Export;
        private System.Windows.Forms.ComboBox cmbCleaner;
    }
}
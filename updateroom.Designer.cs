namespace WindowsFormsApp1
{
    partial class updateroom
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(updateroom));
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.txtDescription = new System.Windows.Forms.RichTextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.lblFilterTypeHint = new System.Windows.Forms.Label();
            this.lblFilterStatusHint = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.groupSearch = new System.Windows.Forms.GroupBox();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.groupRoom = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.groupRoom.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.Location = new System.Drawing.Point(30, 40);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(100, 23);
            this.lblRoomNo.TabIndex = 0;
            this.lblRoomNo.Text = "Room No:";
            this.lblRoomNo.Visible = false;
            // 
            // lblRoomType
            // 
            this.lblRoomType.Location = new System.Drawing.Point(30, 100);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(100, 23);
            this.lblRoomType.TabIndex = 1;
            this.lblRoomType.Text = "Room Type:";
            // 
            // lblPrice
            // 
            this.lblPrice.Location = new System.Drawing.Point(30, 153);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(100, 23);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Price:";
            // 
            // lblCapacity
            // 
            this.lblCapacity.Location = new System.Drawing.Point(30, 200);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(100, 23);
            this.lblCapacity.TabIndex = 4;
            this.lblCapacity.Text = "Capacity:";
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(30, 263);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(100, 23);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Status:";
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(30, 312);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(100, 23);
            this.lblDescription.TabIndex = 6;
            this.lblDescription.Text = "Description:";
            this.lblDescription.Click += new System.EventHandler(this.lblDescription_Click);
            // 
            // txtRoomNo
            // 
            this.txtRoomNo.Location = new System.Drawing.Point(180, 40);
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.ReadOnly = true;
            this.txtRoomNo.Size = new System.Drawing.Size(100, 22);
            this.txtRoomNo.TabIndex = 7;
            this.txtRoomNo.Visible = false;
            // 
            // cmbRoomType
            // 
            this.cmbRoomType.Location = new System.Drawing.Point(180, 100);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(121, 24);
            this.cmbRoomType.TabIndex = 8;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(180, 154);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 22);
            this.txtPrice.TabIndex = 10;
            // 
            // txtCapacity
            // 
            this.txtCapacity.Location = new System.Drawing.Point(180, 201);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(100, 22);
            this.txtCapacity.TabIndex = 11;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Location = new System.Drawing.Point(180, 263);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(121, 24);
            this.cmbStatus.TabIndex = 12;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(180, 309);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(250, 80);
            this.txtDescription.TabIndex = 13;
            this.txtDescription.Text = "";
            this.txtDescription.TextChanged += new System.EventHandler(this.txtDescription_TextChanged);
            this.txtDescription.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDescription_KeyPress);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnUpdate.Location = new System.Drawing.Point(180, 413);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(229, 43);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Save Changes";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // lblSearchHint
            // 
            this.lblSearchHint.AutoSize = true;
            this.lblSearchHint.ForeColor = System.Drawing.Color.Black;
            this.lblSearchHint.Location = new System.Drawing.Point(71, 15);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(162, 16);
            this.lblSearchHint.TabIndex = 0;
            this.lblSearchHint.Text = "Search by Room Number ";
            // 
            // lblFilterTypeHint
            // 
            this.lblFilterTypeHint.AutoSize = true;
            this.lblFilterTypeHint.Location = new System.Drawing.Point(350, 15);
            this.lblFilterTypeHint.Name = "lblFilterTypeHint";
            this.lblFilterTypeHint.Size = new System.Drawing.Size(129, 16);
            this.lblFilterTypeHint.TabIndex = 1;
            this.lblFilterTypeHint.Text = "Filter by Room Type";
            // 
            // lblFilterStatusHint
            // 
            this.lblFilterStatusHint.AutoSize = true;
            this.lblFilterStatusHint.Location = new System.Drawing.Point(580, 15);
            this.lblFilterStatusHint.Name = "lblFilterStatusHint";
            this.lblFilterStatusHint.Size = new System.Drawing.Size(94, 16);
            this.lblFilterStatusHint.TabIndex = 2;
            this.lblFilterStatusHint.Text = "Filter by Status";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(86, 42);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(83, 22);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.Items.AddRange(new object[] {
            "All",
            "Single",
            "Double",
            "Deluxe",
            "Suite"});
            this.cmbFilterType.Location = new System.Drawing.Point(350, 40);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(200, 24);
            this.cmbFilterType.TabIndex = 4;
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.Items.AddRange(new object[] {
            "All",
            "Available",
            "Occupied",
            "Maintenance"});
            this.cmbFilterStatus.Location = new System.Drawing.Point(580, 40);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(200, 24);
            this.cmbFilterStatus.TabIndex = 5;
            // 
            // groupSearch
            // 
            this.groupSearch.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupSearch.Controls.Add(this.lblSearchHint);
            this.groupSearch.Controls.Add(this.lblFilterTypeHint);
            this.groupSearch.Controls.Add(this.lblFilterStatusHint);
            this.groupSearch.Controls.Add(this.txtSearch);
            this.groupSearch.Controls.Add(this.cmbFilterType);
            this.groupSearch.Controls.Add(this.cmbFilterStatus);
            this.groupSearch.Location = new System.Drawing.Point(0, 93);
            this.groupSearch.Name = "groupSearch";
            this.groupSearch.Size = new System.Drawing.Size(1531, 99);
            this.groupSearch.TabIndex = 5;
            this.groupSearch.TabStop = false;
            this.groupSearch.Text = "Search & Filter";
            this.groupSearch.Enter += new System.EventHandler(this.groupSearch_Enter);
            // 
            // dgvRooms
            // 
            this.dgvRooms.Anchor = System.Windows.Forms.AnchorStyles.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRooms.ColumnHeadersHeight = 29;
            this.dgvRooms.Location = new System.Drawing.Point(0, 207);
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowHeadersWidth = 51;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(961, 534);
            this.dgvRooms.TabIndex = 6;
            // 
            // groupRoom
            // 
            this.groupRoom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupRoom.Controls.Add(this.lblRoomNo);
            this.groupRoom.Controls.Add(this.lblRoomType);
            this.groupRoom.Controls.Add(this.lblPrice);
            this.groupRoom.Controls.Add(this.lblCapacity);
            this.groupRoom.Controls.Add(this.lblStatus);
            this.groupRoom.Controls.Add(this.lblDescription);
            this.groupRoom.Controls.Add(this.txtRoomNo);
            this.groupRoom.Controls.Add(this.cmbRoomType);
            this.groupRoom.Controls.Add(this.txtPrice);
            this.groupRoom.Controls.Add(this.txtCapacity);
            this.groupRoom.Controls.Add(this.cmbStatus);
            this.groupRoom.Controls.Add(this.txtDescription);
            this.groupRoom.Controls.Add(this.btnUpdate);
            this.groupRoom.Location = new System.Drawing.Point(992, 206);
            this.groupRoom.Name = "groupRoom";
            this.groupRoom.Size = new System.Drawing.Size(500, 535);
            this.groupRoom.TabIndex = 7;
            this.groupRoom.TabStop = false;
            this.groupRoom.Text = "Room Details";
            this.groupRoom.Enter += new System.EventHandler(this.groupRoom_Enter);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1692, 75);
            this.panel1.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(135, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(249, 46);
            this.label3.TabIndex = 13;
            this.label3.Text = "alace Lodge";
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label13.Location = new System.Drawing.Point(684, 16);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(278, 46);
            this.label13.TabIndex = 11;
            this.label13.Text = "Update Room\r\n";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(42, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // updateroom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1692, 729);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupSearch);
            this.Controls.Add(this.dgvRooms);
            this.Controls.Add(this.groupRoom);
            this.Name = "updateroom";
            this.Text = "updateroom";
            this.Load += new System.EventHandler(this.updateroom_Load_1);
            this.groupSearch.ResumeLayout(false);
            this.groupSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.groupRoom.ResumeLayout(false);
            this.groupRoom.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.ComboBox cmbRoomType;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.RichTextBox txtDescription;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblSearchHint;
        private System.Windows.Forms.Label lblFilterTypeHint;
        private System.Windows.Forms.Label lblFilterStatusHint;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.GroupBox groupSearch;
        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.GroupBox groupRoom;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
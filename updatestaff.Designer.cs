namespace WindowsFormsApp1
{
    partial class updatestaff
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(updatestaff));
            this.lblStaffId = new System.Windows.Forms.Label();
            this.txtStaffId = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblStreet = new System.Windows.Forms.Label();
            this.txtStreet = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.cmbProvince = new System.Windows.Forms.ComboBox();
            this.lblPostal = new System.Windows.Forms.Label();
            this.txtPostal = new System.Windows.Forms.TextBox();
            this.lblRace = new System.Windows.Forms.Label();
            this.cmbRace = new System.Windows.Forms.ComboBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFilterTypeHint = new System.Windows.Forms.Label();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbFilterRole = new System.Windows.Forms.ComboBox();
            this.cmbFilterCity = new System.Windows.Forms.ComboBox();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.dgvStaff = new System.Windows.Forms.DataGridView();
            this.groupSearch = new System.Windows.Forms.GroupBox();
            this.groupDetails = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label13 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).BeginInit();
            this.groupSearch.SuspendLayout();
            this.groupDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStaffId
            // 
            this.lblStaffId.Location = new System.Drawing.Point(20, 38);
            this.lblStaffId.Name = "lblStaffId";
            this.lblStaffId.Size = new System.Drawing.Size(100, 23);
            this.lblStaffId.TabIndex = 0;
            this.lblStaffId.Text = "Staff ID";
            this.lblStaffId.Visible = false;
            // 
            // txtStaffId
            // 
            this.txtStaffId.Location = new System.Drawing.Point(180, 35);
            this.txtStaffId.Name = "txtStaffId";
            this.txtStaffId.ReadOnly = true;
            this.txtStaffId.Size = new System.Drawing.Size(250, 28);
            this.txtStaffId.TabIndex = 1;
            this.txtStaffId.Visible = false;
            // 
            // lblFullName
            // 
            this.lblFullName.Location = new System.Drawing.Point(20, 80);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(100, 23);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Full Name:";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(180, 75);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(250, 28);
            this.txtFullName.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.Location = new System.Drawing.Point(20, 120);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(100, 23);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "Role:";
            // 
            // cmbRole
            // 
            this.cmbRole.Location = new System.Drawing.Point(180, 115);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(250, 30);
            this.cmbRole.TabIndex = 5;
            // 
            // lblContact
            // 
            this.lblContact.Location = new System.Drawing.Point(20, 160);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(100, 23);
            this.lblContact.TabIndex = 6;
            this.lblContact.Text = "Contact:";
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(180, 155);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(250, 28);
            this.txtContact.TabIndex = 7;
            // 
            // lblStreet
            // 
            this.lblStreet.Location = new System.Drawing.Point(20, 200);
            this.lblStreet.Name = "lblStreet";
            this.lblStreet.Size = new System.Drawing.Size(154, 23);
            this.lblStreet.TabIndex = 8;
            this.lblStreet.Text = "Street Address:";
            // 
            // txtStreet
            // 
            this.txtStreet.Location = new System.Drawing.Point(180, 195);
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new System.Drawing.Size(250, 28);
            this.txtStreet.TabIndex = 9;
            // 
            // lblCity
            // 
            this.lblCity.Location = new System.Drawing.Point(20, 240);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(100, 23);
            this.lblCity.TabIndex = 10;
            this.lblCity.Text = "City:";
            // 
            // txtCity
            // 
            this.txtCity.Location = new System.Drawing.Point(180, 235);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(250, 28);
            this.txtCity.TabIndex = 11;
            // 
            // lblProvince
            // 
            this.lblProvince.Location = new System.Drawing.Point(20, 280);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(100, 23);
            this.lblProvince.TabIndex = 12;
            this.lblProvince.Text = "Province:";
            // 
            // cmbProvince
            // 
            this.cmbProvince.Location = new System.Drawing.Point(180, 275);
            this.cmbProvince.Name = "cmbProvince";
            this.cmbProvince.Size = new System.Drawing.Size(250, 30);
            this.cmbProvince.TabIndex = 13;
            // 
            // lblPostal
            // 
            this.lblPostal.Location = new System.Drawing.Point(20, 320);
            this.lblPostal.Name = "lblPostal";
            this.lblPostal.Size = new System.Drawing.Size(127, 23);
            this.lblPostal.TabIndex = 14;
            this.lblPostal.Text = "Postal Code:";
            // 
            // txtPostal
            // 
            this.txtPostal.Location = new System.Drawing.Point(180, 315);
            this.txtPostal.Name = "txtPostal";
            this.txtPostal.Size = new System.Drawing.Size(250, 28);
            this.txtPostal.TabIndex = 15;
            // 
            // lblRace
            // 
            this.lblRace.Location = new System.Drawing.Point(20, 360);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(100, 23);
            this.lblRace.TabIndex = 16;
            this.lblRace.Text = "Race:";
            // 
            // cmbRace
            // 
            this.cmbRace.Location = new System.Drawing.Point(180, 355);
            this.cmbRace.Name = "cmbRace";
            this.cmbRace.Size = new System.Drawing.Size(250, 30);
            this.cmbRace.TabIndex = 17;
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(20, 400);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(100, 23);
            this.lblEmail.TabIndex = 18;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(180, 395);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 28);
            this.txtEmail.TabIndex = 19;
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(20, 454);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(100, 23);
            this.lblStatus.TabIndex = 22;
            this.lblStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            this.cmbStatus.Location = new System.Drawing.Point(180, 454);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(250, 30);
            this.cmbStatus.TabIndex = 23;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.Green;
            this.btnUpdate.Location = new System.Drawing.Point(180, 534);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(164, 39);
            this.btnUpdate.TabIndex = 24;
            this.btnUpdate.Text = "Save Changes";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(717, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Filter by Staff Status: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(507, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Filter by City: ";
            // 
            // lblFilterTypeHint
            // 
            this.lblFilterTypeHint.AutoSize = true;
            this.lblFilterTypeHint.Location = new System.Drawing.Point(297, 18);
            this.lblFilterTypeHint.Name = "lblFilterTypeHint";
            this.lblFilterTypeHint.Size = new System.Drawing.Size(92, 16);
            this.lblFilterTypeHint.TabIndex = 5;
            this.lblFilterTypeHint.Text = "Filter by Role: ";
            // 
            // lblSearchHint
            // 
            this.lblSearchHint.AutoSize = true;
            this.lblSearchHint.ForeColor = System.Drawing.Color.Black;
            this.lblSearchHint.Location = new System.Drawing.Point(17, 18);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(182, 16);
            this.lblSearchHint.TabIndex = 4;
            this.lblSearchHint.Text = "Type to search by Full Name:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(20, 37);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 22);
            this.txtSearch.TabIndex = 0;
            // 
            // cmbFilterRole
            // 
            this.cmbFilterRole.Location = new System.Drawing.Point(300, 37);
            this.cmbFilterRole.Name = "cmbFilterRole";
            this.cmbFilterRole.Size = new System.Drawing.Size(180, 24);
            this.cmbFilterRole.TabIndex = 1;
            // 
            // cmbFilterCity
            // 
            this.cmbFilterCity.Location = new System.Drawing.Point(510, 37);
            this.cmbFilterCity.Name = "cmbFilterCity";
            this.cmbFilterCity.Size = new System.Drawing.Size(180, 24);
            this.cmbFilterCity.TabIndex = 2;
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.Location = new System.Drawing.Point(720, 35);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(180, 24);
            this.cmbFilterStatus.TabIndex = 3;
            // 
            // dgvStaff
            // 
            this.dgvStaff.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStaff.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvStaff.ColumnHeadersHeight = 29;
            this.dgvStaff.Location = new System.Drawing.Point(0, 166);
            this.dgvStaff.MultiSelect = false;
            this.dgvStaff.Name = "dgvStaff";
            this.dgvStaff.ReadOnly = true;
            this.dgvStaff.RowHeadersWidth = 51;
            this.dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStaff.Size = new System.Drawing.Size(1100, 584);
            this.dgvStaff.TabIndex = 6;
            // 
            // groupSearch
            // 
            this.groupSearch.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupSearch.Controls.Add(this.label2);
            this.groupSearch.Controls.Add(this.label1);
            this.groupSearch.Controls.Add(this.lblFilterTypeHint);
            this.groupSearch.Controls.Add(this.lblSearchHint);
            this.groupSearch.Controls.Add(this.txtSearch);
            this.groupSearch.Controls.Add(this.cmbFilterRole);
            this.groupSearch.Controls.Add(this.cmbFilterCity);
            this.groupSearch.Controls.Add(this.cmbFilterStatus);
            this.groupSearch.Location = new System.Drawing.Point(65, 81);
            this.groupSearch.Name = "groupSearch";
            this.groupSearch.Size = new System.Drawing.Size(1336, 79);
            this.groupSearch.TabIndex = 5;
            this.groupSearch.TabStop = false;
            this.groupSearch.Text = "Search & Filter";
            // 
            // groupDetails
            // 
            this.groupDetails.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupDetails.Controls.Add(this.btnUpdate);
            this.groupDetails.Controls.Add(this.lblStaffId);
            this.groupDetails.Controls.Add(this.txtStaffId);
            this.groupDetails.Controls.Add(this.lblFullName);
            this.groupDetails.Controls.Add(this.txtFullName);
            this.groupDetails.Controls.Add(this.lblRole);
            this.groupDetails.Controls.Add(this.cmbRole);
            this.groupDetails.Controls.Add(this.lblContact);
            this.groupDetails.Controls.Add(this.txtContact);
            this.groupDetails.Controls.Add(this.lblStreet);
            this.groupDetails.Controls.Add(this.txtStreet);
            this.groupDetails.Controls.Add(this.lblCity);
            this.groupDetails.Controls.Add(this.txtCity);
            this.groupDetails.Controls.Add(this.lblProvince);
            this.groupDetails.Controls.Add(this.cmbProvince);
            this.groupDetails.Controls.Add(this.lblPostal);
            this.groupDetails.Controls.Add(this.txtPostal);
            this.groupDetails.Controls.Add(this.lblRace);
            this.groupDetails.Controls.Add(this.cmbRace);
            this.groupDetails.Controls.Add(this.lblEmail);
            this.groupDetails.Controls.Add(this.txtEmail);
            this.groupDetails.Controls.Add(this.lblStatus);
            this.groupDetails.Controls.Add(this.cmbStatus);
            this.groupDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupDetails.Location = new System.Drawing.Point(1106, 177);
            this.groupDetails.Name = "groupDetails";
            this.groupDetails.Size = new System.Drawing.Size(613, 597);
            this.groupDetails.TabIndex = 7;
            this.groupDetails.TabStop = false;
            this.groupDetails.Text = "Staff Details";
            this.groupDetails.Enter += new System.EventHandler(this.groupDetails_Enter);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(52, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(87, 50);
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
            this.label13.Location = new System.Drawing.Point(613, 16);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(253, 46);
            this.label13.TabIndex = 11;
            this.label13.Text = "Update Staff";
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
            this.panel1.Size = new System.Drawing.Size(1551, 75);
            this.panel1.TabIndex = 12;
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
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(49, 714);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(100, 23);
            this.lblPassword.TabIndex = 20;
            this.lblPassword.Text = "Password";
            this.lblPassword.Visible = false;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(263, 711);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 22);
            this.txtPassword.TabIndex = 21;
            this.txtPassword.Visible = false;
            // 
            // updatestaff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1551, 768);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvStaff);
            this.Controls.Add(this.groupSearch);
            this.Controls.Add(this.groupDetails);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Name = "updatestaff";
            this.Text = "updatestaff";
            this.Load += new System.EventHandler(this.updatestaff_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).EndInit();
            this.groupSearch.ResumeLayout(false);
            this.groupSearch.PerformLayout();
            this.groupDetails.ResumeLayout(false);
            this.groupDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStaffId;
        private System.Windows.Forms.TextBox txtStaffId;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblStreet;
        private System.Windows.Forms.TextBox txtStreet;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.ComboBox cmbProvince;
        private System.Windows.Forms.Label lblPostal;
        private System.Windows.Forms.TextBox txtPostal;
        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.ComboBox cmbRace;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFilterTypeHint;
        private System.Windows.Forms.Label lblSearchHint;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbFilterRole;
        private System.Windows.Forms.ComboBox cmbFilterCity;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.DataGridView dgvStaff;
        private System.Windows.Forms.GroupBox groupSearch;
        private System.Windows.Forms.GroupBox groupDetails;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
    }
}
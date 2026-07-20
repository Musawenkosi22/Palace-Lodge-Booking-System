namespace WindowsFormsApp1
{
    partial class registerstaff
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(registerstaff));
            this.groupPersonal = new System.Windows.Forms.GroupBox();
            this.jobtitlecombo = new System.Windows.Forms.ComboBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblRace = new System.Windows.Forms.Label();
            this.cmbRace = new System.Windows.Forms.ComboBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.groupAddress = new System.Windows.Forms.GroupBox();
            this.lblStreet = new System.Windows.Forms.Label();
            this.txtStreet = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblProvince = new System.Windows.Forms.Label();
            this.cmbProvince = new System.Windows.Forms.ComboBox();
            this.lblPostal = new System.Windows.Forms.Label();
            this.txtPostalCode = new System.Windows.Forms.TextBox();
            this.groupAccount = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupPersonal.SuspendLayout();
            this.groupAddress.SuspendLayout();
            this.groupAccount.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupPersonal
            // 
            this.groupPersonal.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupPersonal.Controls.Add(this.jobtitlecombo);
            this.groupPersonal.Controls.Add(this.lblFullName);
            this.groupPersonal.Controls.Add(this.txtFullName);
            this.groupPersonal.Controls.Add(this.lblRole);
            this.groupPersonal.Controls.Add(this.lblContact);
            this.groupPersonal.Controls.Add(this.txtContact);
            this.groupPersonal.Controls.Add(this.lblRace);
            this.groupPersonal.Controls.Add(this.cmbRace);
            this.groupPersonal.Controls.Add(this.lblEmail);
            this.groupPersonal.Controls.Add(this.txtEmail);
            this.groupPersonal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupPersonal.Location = new System.Drawing.Point(12, 134);
            this.groupPersonal.Name = "groupPersonal";
            this.groupPersonal.Size = new System.Drawing.Size(599, 320);
            this.groupPersonal.TabIndex = 6;
            this.groupPersonal.TabStop = false;
            this.groupPersonal.Text = "Personal Information";
            // 
            // jobtitlecombo
            // 
            this.jobtitlecombo.Items.AddRange(new object[] {
            "Manager",
            "Receptionist",
            "Cleaner",
            "Maintenance",
            "Security Guard",
            "Driver"});
            this.jobtitlecombo.Location = new System.Drawing.Point(220, 92);
            this.jobtitlecombo.Name = "jobtitlecombo";
            this.jobtitlecombo.Size = new System.Drawing.Size(350, 31);
            this.jobtitlecombo.TabIndex = 10;
            // 
            // lblFullName
            // 
            this.lblFullName.Location = new System.Drawing.Point(30, 45);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(164, 23);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(220, 40);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(350, 30);
            this.txtFullName.TabIndex = 1;
            // 
            // lblRole
            // 
            this.lblRole.Location = new System.Drawing.Point(30, 95);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(100, 23);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "Role";
            // 
            // lblContact
            // 
            this.lblContact.Location = new System.Drawing.Point(30, 145);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(100, 23);
            this.lblContact.TabIndex = 4;
            this.lblContact.Text = "Contact";
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(220, 140);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(350, 30);
            this.txtContact.TabIndex = 5;
            // 
            // lblRace
            // 
            this.lblRace.Location = new System.Drawing.Point(30, 195);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(100, 23);
            this.lblRace.TabIndex = 6;
            this.lblRace.Text = "Race";
            // 
            // cmbRace
            // 
            this.cmbRace.Items.AddRange(new object[] {
            "Black African",
            "Coloured",
            "Indian/Asian",
            "White",
            "Other",
            "Prefer not to say"});
            this.cmbRace.Location = new System.Drawing.Point(220, 190);
            this.cmbRace.Name = "cmbRace";
            this.cmbRace.Size = new System.Drawing.Size(350, 31);
            this.cmbRace.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(30, 245);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(100, 23);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(220, 242);
            this.txtEmail.MaxLength = 200;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(350, 30);
            this.txtEmail.TabIndex = 9;
            // 
            // groupAddress
            // 
            this.groupAddress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupAddress.Controls.Add(this.lblStreet);
            this.groupAddress.Controls.Add(this.txtStreet);
            this.groupAddress.Controls.Add(this.lblCity);
            this.groupAddress.Controls.Add(this.txtCity);
            this.groupAddress.Controls.Add(this.lblProvince);
            this.groupAddress.Controls.Add(this.cmbProvince);
            this.groupAddress.Controls.Add(this.lblPostal);
            this.groupAddress.Controls.Add(this.txtPostalCode);
            this.groupAddress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupAddress.Location = new System.Drawing.Point(692, 134);
            this.groupAddress.Name = "groupAddress";
            this.groupAddress.Size = new System.Drawing.Size(599, 320);
            this.groupAddress.TabIndex = 7;
            this.groupAddress.TabStop = false;
            this.groupAddress.Text = "Address Information";
            // 
            // lblStreet
            // 
            this.lblStreet.Location = new System.Drawing.Point(30, 45);
            this.lblStreet.Name = "lblStreet";
            this.lblStreet.Size = new System.Drawing.Size(100, 23);
            this.lblStreet.TabIndex = 0;
            this.lblStreet.Text = "Street Address";
            // 
            // txtStreet
            // 
            this.txtStreet.Location = new System.Drawing.Point(220, 40);
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new System.Drawing.Size(350, 30);
            this.txtStreet.TabIndex = 1;
            // 
            // lblCity
            // 
            this.lblCity.Location = new System.Drawing.Point(30, 95);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(100, 23);
            this.lblCity.TabIndex = 2;
            this.lblCity.Text = "City";
            // 
            // txtCity
            // 
            this.txtCity.Location = new System.Drawing.Point(220, 90);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(350, 30);
            this.txtCity.TabIndex = 3;
            // 
            // lblProvince
            // 
            this.lblProvince.Location = new System.Drawing.Point(30, 145);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(100, 23);
            this.lblProvince.TabIndex = 4;
            this.lblProvince.Text = "Province";
            // 
            // cmbProvince
            // 
            this.cmbProvince.Items.AddRange(new object[] {
            "Eastern Cape",
            "Free State",
            "Gauteng",
            "KwaZulu-Natal",
            "Limpopo",
            "Mpumalanga",
            "Northern Cape",
            "North West",
            "Western Cape",
            "Other"});
            this.cmbProvince.Location = new System.Drawing.Point(220, 140);
            this.cmbProvince.Name = "cmbProvince";
            this.cmbProvince.Size = new System.Drawing.Size(350, 31);
            this.cmbProvince.TabIndex = 5;
            // 
            // lblPostal
            // 
            this.lblPostal.Location = new System.Drawing.Point(30, 195);
            this.lblPostal.Name = "lblPostal";
            this.lblPostal.Size = new System.Drawing.Size(100, 23);
            this.lblPostal.TabIndex = 6;
            this.lblPostal.Text = "Postal Code";
            // 
            // txtPostalCode
            // 
            this.txtPostalCode.Location = new System.Drawing.Point(220, 190);
            this.txtPostalCode.Name = "txtPostalCode";
            this.txtPostalCode.Size = new System.Drawing.Size(350, 30);
            this.txtPostalCode.TabIndex = 7;
            // 
            // groupAccount
            // 
            this.groupAccount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupAccount.Controls.Add(this.label3);
            this.groupAccount.Controls.Add(this.label2);
            this.groupAccount.Controls.Add(this.lblPassword);
            this.groupAccount.Controls.Add(this.txtPassword);
            this.groupAccount.Controls.Add(this.lblConfirmPassword);
            this.groupAccount.Controls.Add(this.txtConfirmPassword);
            this.groupAccount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupAccount.Location = new System.Drawing.Point(12, 475);
            this.groupAccount.Name = "groupAccount";
            this.groupAccount.Size = new System.Drawing.Size(1279, 223);
            this.groupAccount.TabIndex = 8;
            this.groupAccount.TabStop = false;
            this.groupAccount.Text = "Account Information";
            this.groupAccount.Enter += new System.EventHandler(this.groupAccount_Enter);
            // 
            // label3
            // 
            this.label3.AutoEllipsis = true;
            this.label3.Location = new System.Drawing.Point(216, 73);
            this.label3.MaximumSize = new System.Drawing.Size(1200, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(900, 60);
            this.label3.TabIndex = 13;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(30, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 23);
            this.label2.TabIndex = 12;
            this.label2.Text = "Username ";
            // 
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(30, 136);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(100, 23);
            this.lblPassword.TabIndex = 0;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(220, 136);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(300, 30);
            this.txtPassword.TabIndex = 1;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.Location = new System.Drawing.Point(30, 184);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(100, 23);
            this.lblConfirmPassword.TabIndex = 2;
            this.lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Location = new System.Drawing.Point(220, 184);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(300, 30);
            this.txtConfirmPassword.TabIndex = 3;
            // 
            // btnRegister
            // 
            this.btnRegister.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnRegister.Location = new System.Drawing.Point(425, 704);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(209, 50);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "REGISTER STAFF";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnClear.Location = new System.Drawing.Point(679, 704);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(199, 50);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1364, 75);
            this.panel1.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(135, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 46);
            this.label1.TabIndex = 13;
            this.label1.Text = "alace Lodge";
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label13.Location = new System.Drawing.Point(520, 16);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(275, 46);
            this.label13.TabIndex = 11;
            this.label13.Text = "Register Staff";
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
            // registerstaff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1364, 766);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupPersonal);
            this.Controls.Add(this.groupAddress);
            this.Controls.Add(this.groupAccount);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnClear);
            this.Name = "registerstaff";
            this.Text = "registerstaff";
            this.Load += new System.EventHandler(this.registerstaff_Load_1);
            this.groupPersonal.ResumeLayout(false);
            this.groupPersonal.PerformLayout();
            this.groupAddress.ResumeLayout(false);
            this.groupAddress.PerformLayout();
            this.groupAccount.ResumeLayout(false);
            this.groupAccount.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupPersonal;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.ComboBox cmbRace;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.GroupBox groupAddress;
        private System.Windows.Forms.Label lblStreet;
        private System.Windows.Forms.TextBox txtStreet;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.ComboBox cmbProvince;
        private System.Windows.Forms.Label lblPostal;
        private System.Windows.Forms.TextBox txtPostalCode;
        private System.Windows.Forms.GroupBox groupAccount;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ComboBox jobtitlecombo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
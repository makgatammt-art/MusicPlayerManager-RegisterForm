namespace Register
{
    partial class frmRegister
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
            this.ofdProfile = new System.Windows.Forms.OpenFileDialog();
            this.grpAccount_SetUp = new System.Windows.Forms.GroupBox();
            this.pbxProfile = new System.Windows.Forms.PictureBox();
            this.btnAddProfile = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblConfirm_Pass = new System.Windows.Forms.Label();
            this.lblPass = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.txtusername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirm_Pass = new System.Windows.Forms.TextBox();
            this.btnSignUP = new System.Windows.Forms.Button();
            this.btnBackToLogin = new System.Windows.Forms.Button();
            this.grpAccount_SetUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxProfile)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdProfile
            // 
            this.ofdProfile.FileName = "ProfilePath";
            // 
            // grpAccount_SetUp
            // 
            this.grpAccount_SetUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(2)))), ((int)(((byte)(47)))));
            this.grpAccount_SetUp.Controls.Add(this.btnBackToLogin);
            this.grpAccount_SetUp.Controls.Add(this.pbxProfile);
            this.grpAccount_SetUp.Controls.Add(this.btnAddProfile);
            this.grpAccount_SetUp.Controls.Add(this.txtEmail);
            this.grpAccount_SetUp.Controls.Add(this.lblEmail);
            this.grpAccount_SetUp.Controls.Add(this.lblConfirm_Pass);
            this.grpAccount_SetUp.Controls.Add(this.lblPass);
            this.grpAccount_SetUp.Controls.Add(this.lblUsername);
            this.grpAccount_SetUp.Controls.Add(this.lblSurname);
            this.grpAccount_SetUp.Controls.Add(this.lblName);
            this.grpAccount_SetUp.Controls.Add(this.txtName);
            this.grpAccount_SetUp.Controls.Add(this.txtSurname);
            this.grpAccount_SetUp.Controls.Add(this.txtusername);
            this.grpAccount_SetUp.Controls.Add(this.txtPassword);
            this.grpAccount_SetUp.Controls.Add(this.txtConfirm_Pass);
            this.grpAccount_SetUp.Controls.Add(this.btnSignUP);
            this.grpAccount_SetUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grpAccount_SetUp.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAccount_SetUp.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.grpAccount_SetUp.Location = new System.Drawing.Point(31, 40);
            this.grpAccount_SetUp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpAccount_SetUp.Name = "grpAccount_SetUp";
            this.grpAccount_SetUp.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpAccount_SetUp.Size = new System.Drawing.Size(651, 589);
            this.grpAccount_SetUp.TabIndex = 17;
            this.grpAccount_SetUp.TabStop = false;
            this.grpAccount_SetUp.Text = "Account Setup";
            this.grpAccount_SetUp.MouseCaptureChanged += new System.EventHandler(this.btnAddProfile_Click);
            // 
            // pbxProfile
            // 
            this.pbxProfile.Image = global::skeleton.Properties.Resources._8380015;
            this.pbxProfile.Location = new System.Drawing.Point(398, 175);
            this.pbxProfile.Name = "pbxProfile";
            this.pbxProfile.Size = new System.Drawing.Size(206, 171);
            this.pbxProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxProfile.TabIndex = 14;
            this.pbxProfile.TabStop = false;
            // 
            // btnAddProfile
            // 
            this.btnAddProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(64)))), ((int)(((byte)(114)))));
            this.btnAddProfile.FlatAppearance.BorderSize = 0;
            this.btnAddProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProfile.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddProfile.Location = new System.Drawing.Point(398, 390);
            this.btnAddProfile.Name = "btnAddProfile";
            this.btnAddProfile.Size = new System.Drawing.Size(206, 45);
            this.btnAddProfile.TabIndex = 13;
            this.btnAddProfile.Text = "Add Profile";
            this.btnAddProfile.UseVisualStyleBackColor = false;
            this.btnAddProfile.Click += new System.EventHandler(this.btnAddProfile_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.LightGray;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.ForeColor = System.Drawing.Color.Black;
            this.txtEmail.Location = new System.Drawing.Point(183, 206);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEmail.MaxLength = 50;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(168, 25);
            this.txtEmail.TabIndex = 12;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(12, 206);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(54, 23);
            this.lblEmail.TabIndex = 11;
            this.lblEmail.Text = "Email";
            // 
            // lblConfirm_Pass
            // 
            this.lblConfirm_Pass.AutoSize = true;
            this.lblConfirm_Pass.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirm_Pass.Location = new System.Drawing.Point(5, 424);
            this.lblConfirm_Pass.Name = "lblConfirm_Pass";
            this.lblConfirm_Pass.Size = new System.Drawing.Size(156, 23);
            this.lblConfirm_Pass.TabIndex = 10;
            this.lblConfirm_Pass.Text = "Confirm Password";
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPass.Location = new System.Drawing.Point(9, 353);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(85, 23);
            this.lblPass.TabIndex = 9;
            this.lblPass.Text = "Password";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(5, 286);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(89, 23);
            this.lblUsername.TabIndex = 8;
            this.lblUsername.Text = "Username";
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurname.Location = new System.Drawing.Point(6, 131);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(81, 23);
            this.lblSurname.TabIndex = 7;
            this.lblSurname.Text = "Surname";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(12, 56);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(57, 23);
            this.lblName.TabIndex = 6;
            this.lblName.Text = "Name";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.LightGray;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.ForeColor = System.Drawing.Color.Black;
            this.txtName.Location = new System.Drawing.Point(183, 54);
            this.txtName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtName.MaxLength = 25;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(168, 25);
            this.txtName.TabIndex = 5;
            // 
            // txtSurname
            // 
            this.txtSurname.BackColor = System.Drawing.Color.LightGray;
            this.txtSurname.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSurname.ForeColor = System.Drawing.Color.Black;
            this.txtSurname.Location = new System.Drawing.Point(183, 129);
            this.txtSurname.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSurname.MaxLength = 25;
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(168, 25);
            this.txtSurname.TabIndex = 4;
            // 
            // txtusername
            // 
            this.txtusername.BackColor = System.Drawing.Color.LightGray;
            this.txtusername.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtusername.ForeColor = System.Drawing.Color.Black;
            this.txtusername.Location = new System.Drawing.Point(183, 284);
            this.txtusername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtusername.MaxLength = 25;
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(168, 25);
            this.txtusername.TabIndex = 3;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.LightGray;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.Location = new System.Drawing.Point(183, 351);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(168, 25);
            this.txtPassword.TabIndex = 2;
            // 
            // txtConfirm_Pass
            // 
            this.txtConfirm_Pass.BackColor = System.Drawing.Color.LightGray;
            this.txtConfirm_Pass.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirm_Pass.ForeColor = System.Drawing.Color.Black;
            this.txtConfirm_Pass.Location = new System.Drawing.Point(183, 422);
            this.txtConfirm_Pass.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtConfirm_Pass.MaxLength = 20;
            this.txtConfirm_Pass.Name = "txtConfirm_Pass";
            this.txtConfirm_Pass.Size = new System.Drawing.Size(168, 25);
            this.txtConfirm_Pass.TabIndex = 1;
            // 
            // btnSignUP
            // 
            this.btnSignUP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(64)))), ((int)(((byte)(114)))));
            this.btnSignUP.FlatAppearance.BorderSize = 0;
            this.btnSignUP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignUP.Location = new System.Drawing.Point(48, 493);
            this.btnSignUP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSignUP.Name = "btnSignUP";
            this.btnSignUP.Size = new System.Drawing.Size(287, 46);
            this.btnSignUP.TabIndex = 0;
            this.btnSignUP.Text = "Sign Up";
            this.btnSignUP.UseVisualStyleBackColor = false;
            this.btnSignUP.Click += new System.EventHandler(this.btnSignUP_Click);
            // 
            // btnBackToLogin
            // 
            this.btnBackToLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(64)))), ((int)(((byte)(114)))));
            this.btnBackToLogin.FlatAppearance.BorderSize = 0;
            this.btnBackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToLogin.Location = new System.Drawing.Point(398, 493);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(206, 46);
            this.btnBackToLogin.TabIndex = 15;
            this.btnBackToLogin.Text = "Back to login";
            this.btnBackToLogin.UseVisualStyleBackColor = false;
            this.btnBackToLogin.Click += new System.EventHandler(this.btnBackToLogin_Click);
            // 
            // frmRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(1)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(725, 665);
            this.Controls.Add(this.grpAccount_SetUp);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account SetUp";
            this.TopMost = true;
            this.grpAccount_SetUp.ResumeLayout(false);
            this.grpAccount_SetUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxProfile)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog ofdProfile;
        private System.Windows.Forms.GroupBox grpAccount_SetUp;
        private System.Windows.Forms.PictureBox pbxProfile;
        private System.Windows.Forms.Button btnAddProfile;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblConfirm_Pass;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirm_Pass;
        private System.Windows.Forms.Button btnSignUP;
        private System.Windows.Forms.Button btnBackToLogin;
    }
}


namespace PetHealthManagement.Forms.SystemForms
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlBrand = new Panel();
            lblVersion = new Label();
            lblBrandSubtitle = new Label();
            lblBrandTitle = new Label();
            picLogo = new PictureBox();
            pnlForm = new Panel();
            lblDemoHint = new Label();
            btnExit = new Button();
            btnLogin = new Button();
            chkRemember = new CheckBox();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            errProvider = new ErrorProvider(components);
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(15, 41, 66);
            pnlBrand.Controls.Add(lblVersion);
            pnlBrand.Controls.Add(lblBrandSubtitle);
            pnlBrand.Controls.Add(lblBrandTitle);
            pnlBrand.Controls.Add(picLogo);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(340, 520);
            pnlBrand.TabIndex = 0;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 8.5F);
            lblVersion.ForeColor = Color.FromArgb(100, 116, 139);
            lblVersion.Location = new Point(40, 475);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(171, 15);
            lblVersion.TabIndex = 3;
            lblVersion.Text = "Phiên bản 1.0 • .NET WinForms";
            // 
            // lblBrandSubtitle
            // 
            lblBrandSubtitle.Font = new Font("Segoe UI", 10F);
            lblBrandSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSubtitle.Location = new Point(40, 275);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(265, 65);
            lblBrandSubtitle.TabIndex = 2;
            lblBrandSubtitle.Text = "Hệ thống quản lý phòng khám thú y, hồ sơ bệnh án, tiêm phòng và kho thuốc.";
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(36, 185);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(270, 82);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "PetHealth\r\nManagement";
            // 
            // picLogo
            // 
            picLogo.Location = new Point(40, 95);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(72, 72);
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            picLogo.Paint += picLogo_Paint;
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(lblDemoHint);
            pnlForm.Controls.Add(btnExit);
            pnlForm.Controls.Add(btnLogin);
            pnlForm.Controls.Add(chkRemember);
            pnlForm.Controls.Add(chkShowPassword);
            pnlForm.Controls.Add(txtPassword);
            pnlForm.Controls.Add(lblPassword);
            pnlForm.Controls.Add(txtUsername);
            pnlForm.Controls.Add(lblUsername);
            pnlForm.Controls.Add(lblSubtitle);
            pnlForm.Controls.Add(lblTitle);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(340, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(520, 520);
            pnlForm.TabIndex = 1;
            // 
            // lblDemoHint
            // 
            lblDemoHint.BackColor = Color.FromArgb(241, 245, 249);
            lblDemoHint.Font = new Font("Segoe UI", 8.5F);
            lblDemoHint.ForeColor = Color.FromArgb(71, 85, 105);
            lblDemoHint.Location = new Point(60, 412);
            lblDemoHint.Name = "lblDemoHint";
            lblDemoHint.Padding = new Padding(10, 8, 10, 8);
            lblDemoHint.Size = new Size(395, 52);
            lblDemoHint.TabIndex = 10;
            lblDemoHint.Text = "Tài khoản mẫu:\r\n• Quản trị: admin / 123456    • Bác sĩ: bacsi / 123456";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(342, 342);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(113, 42);
            btnExit.TabIndex = 9;
            btnExit.Text = "Thoát";
            btnExit.Click += btnExit_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(60, 342);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(270, 42);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.Click += btnLogin_Click;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Font = new Font("Segoe UI", 9F);
            chkRemember.ForeColor = Color.FromArgb(71, 85, 105);
            chkRemember.Location = new Point(315, 290);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(128, 19);
            chkRemember.TabIndex = 7;
            chkRemember.Text = "Ghi nhớ đăng nhập";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
            chkShowPassword.Location = new Point(60, 290);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(104, 19);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(60, 246);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Nhập mật khẩu";
            txtPassword.Size = new Size(395, 27);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
            lblPassword.Location = new Point(57, 222);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(66, 17);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật khẩu";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(60, 172);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nhập tên đăng nhập (vd: admin)";
            txtUsername.Size = new Size(395, 27);
            txtUsername.TabIndex = 3;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(30, 41, 59);
            lblUsername.Location = new Point(57, 148);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(100, 17);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Tên đăng nhập";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(57, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(271, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Vui lòng nhập tài khoản được cấp để tiếp tục";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(55, 62);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(248, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Đăng nhập hệ thống";
            // 
            // errProvider
            // 
            errProvider.ContainerControl = this;
            // 
            // frmLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 520);
            Controls.Add(pnlForm);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PetHealth Management - Đăng nhập";
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlBrand = null!;
        private PictureBox picLogo = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private Label lblVersion = null!;
        private Panel pnlForm = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private CheckBox chkRemember = null!;
        private Button btnLogin = null!;
        private Button btnExit = null!;
        private Label lblDemoHint = null!;
        private ErrorProvider errProvider = null!;
    }
}

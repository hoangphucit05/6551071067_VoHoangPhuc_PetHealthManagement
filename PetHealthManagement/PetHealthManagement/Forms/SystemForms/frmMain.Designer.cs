namespace PetHealthManagement.Forms.SystemForms
{
    partial class frmMain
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
            pnlSidebar = new Panel();
            pnlMenu = new Panel();
            pnlSidebarFooter = new Panel();
            btnLogout = new Button();
            pnlLogo = new Panel();
            picClinicLogo = new PictureBox();
            lblClinicName = new Label();
            lblClinicSub = new Label();
            pnlTopBar = new Panel();
            lblCurrentModule = new Label();
            txtQuickSearch = new TextBox();
            pnlUserBadge = new Panel();
            picAvatar = new PictureBox();
            lblUserName = new Label();
            lblUserRole = new Label();
            pnlContent = new Panel();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();
            tsslSpacer = new ToolStripStatusLabel();
            tsslDateTime = new ToolStripStatusLabel();
            clockTimer = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            pnlSidebarFooter.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picClinicLogo).BeginInit();
            pnlTopBar.SuspendLayout();
            pnlUserBadge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(15, 41, 66);
            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(pnlSidebarFooter);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 760);
            pnlSidebar.TabIndex = 0;

            // pnlLogo
            pnlLogo.BackColor = Color.FromArgb(11, 31, 51);
            pnlLogo.Controls.Add(lblClinicSub);
            pnlLogo.Controls.Add(lblClinicName);
            pnlLogo.Controls.Add(picClinicLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(250, 68);
            pnlLogo.TabIndex = 0;

            // picClinicLogo
            picClinicLogo.Location = new Point(16, 15);
            picClinicLogo.Name = "picClinicLogo";
            picClinicLogo.Size = new Size(38, 38);
            picClinicLogo.TabIndex = 0;
            picClinicLogo.TabStop = false;
            picClinicLogo.Paint += picClinicLogo_Paint;

            // lblClinicName
            lblClinicName.AutoSize = true;
            lblClinicName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblClinicName.ForeColor = Color.White;
            lblClinicName.Location = new Point(62, 13);
            lblClinicName.Name = "lblClinicName";
            lblClinicName.Size = new Size(88, 21);
            lblClinicName.TabIndex = 1;
            lblClinicName.Text = "PetHealth";

            // lblClinicSub
            lblClinicSub.AutoSize = true;
            lblClinicSub.Font = new Font("Segoe UI", 8.5F);
            lblClinicSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblClinicSub.Location = new Point(63, 35);
            lblClinicSub.Name = "lblClinicSub";
            lblClinicSub.Size = new Size(125, 15);
            lblClinicSub.TabIndex = 2;
            lblClinicSub.Text = "Quản lý phòng khám";

            // pnlSidebarFooter
            pnlSidebarFooter.BackColor = Color.FromArgb(11, 31, 51);
            pnlSidebarFooter.Controls.Add(btnLogout);
            pnlSidebarFooter.Dock = DockStyle.Bottom;
            pnlSidebarFooter.Location = new Point(0, 706);
            pnlSidebarFooter.Name = "pnlSidebarFooter";
            pnlSidebarFooter.Padding = new Padding(12, 8, 12, 8);
            pnlSidebarFooter.Size = new Size(250, 54);
            pnlSidebarFooter.TabIndex = 1;

            // btnLogout
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(248, 113, 113);
            btnLogout.Location = new Point(12, 8);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(226, 38);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += btnLogout_Click;

            // pnlMenu
            pnlMenu.AutoScroll = true;
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 68);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Padding = new Padding(0, 8, 0, 12);
            pnlMenu.Size = new Size(250, 638);
            pnlMenu.TabIndex = 2;

            // pnlTopBar
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(pnlUserBadge);
            pnlTopBar.Controls.Add(txtQuickSearch);
            pnlTopBar.Controls.Add(lblCurrentModule);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(250, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1030, 64);
            pnlTopBar.TabIndex = 1;

            // lblCurrentModule
            lblCurrentModule.AutoSize = true;
            lblCurrentModule.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCurrentModule.ForeColor = Color.FromArgb(30, 41, 59);
            lblCurrentModule.Location = new Point(22, 20);
            lblCurrentModule.Name = "lblCurrentModule";
            lblCurrentModule.Size = new Size(165, 21);
            lblCurrentModule.TabIndex = 0;
            lblCurrentModule.Text = "Tổng quan hệ thống";

            // txtQuickSearch
            txtQuickSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtQuickSearch.BorderStyle = BorderStyle.FixedSingle;
            txtQuickSearch.Font = new Font("Segoe UI", 9.5F);
            txtQuickSearch.Location = new Point(510, 18);
            txtQuickSearch.Name = "txtQuickSearch";
            txtQuickSearch.PlaceholderText = "Tìm nhanh chức năng hoặc hồ sơ...";
            txtQuickSearch.Size = new Size(270, 25);
            txtQuickSearch.TabIndex = 1;
            txtQuickSearch.KeyDown += txtQuickSearch_KeyDown;

            // pnlUserBadge
            pnlUserBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlUserBadge.Controls.Add(lblUserRole);
            pnlUserBadge.Controls.Add(lblUserName);
            pnlUserBadge.Controls.Add(picAvatar);
            pnlUserBadge.Location = new Point(798, 10);
            pnlUserBadge.Name = "pnlUserBadge";
            pnlUserBadge.Size = new Size(218, 44);
            pnlUserBadge.TabIndex = 2;

            // picAvatar
            picAvatar.Location = new Point(6, 4);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(36, 36);
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            picAvatar.Paint += picAvatar_Paint;

            // lblUserName
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(30, 41, 59);
            lblUserName.Location = new Point(48, 4);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(118, 17);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Nguyễn Minh Anh";

            // lblUserRole
            lblUserRole.AutoSize = true;
            lblUserRole.Font = new Font("Segoe UI", 8F);
            lblUserRole.ForeColor = Color.FromArgb(100, 116, 139);
            lblUserRole.Location = new Point(49, 23);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(78, 13);
            lblUserRole.TabIndex = 2;
            lblUserRole.Text = "Quản trị viên";

            // pnlContent
            pnlContent.BackColor = Color.FromArgb(245, 247, 250);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(250, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1030, 672);
            pnlContent.TabIndex = 2;

            // statusStrip
            statusStrip.BackColor = Color.White;
            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus, tsslSpacer, tsslDateTime });
            statusStrip.Location = new Point(250, 736);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1030, 24);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 3;

            // tsslStatus
            tsslStatus.ForeColor = Color.FromArgb(100, 116, 139);
            tsslStatus.Name = "tsslStatus";
            tsslStatus.Size = new Size(180, 19);
            tsslStatus.Text = "Sẵn sàng • Phòng khám PetHealth";

            // tsslSpacer
            tsslSpacer.Name = "tsslSpacer";
            tsslSpacer.Size = new Size(730, 19);
            tsslSpacer.Spring = true;

            // tsslDateTime
            tsslDateTime.ForeColor = Color.FromArgb(100, 116, 139);
            tsslDateTime.Name = "tsslDateTime";
            tsslDateTime.Size = new Size(105, 19);
            tsslDateTime.Text = "07/12/2026 08:30";

            // clockTimer
            clockTimer.Enabled = true;
            clockTimer.Interval = 1000;
            clockTimer.Tick += clockTimer_Tick;

            // frmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlContent);
            Controls.Add(statusStrip);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1180, 700);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PetHealth Management - Hệ thống quản lý phòng khám thú y";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebarFooter.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picClinicLogo).EndInit();
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlUserBadge.ResumeLayout(false);
            pnlUserBadge.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlSidebar = null!;
        private Panel pnlLogo = null!;
        private PictureBox picClinicLogo = null!;
        private Label lblClinicName = null!;
        private Label lblClinicSub = null!;
        private Panel pnlSidebarFooter = null!;
        private Button btnLogout = null!;
        private Panel pnlMenu = null!;
        private Panel pnlTopBar = null!;
        private Label lblCurrentModule = null!;
        private TextBox txtQuickSearch = null!;
        private Panel pnlUserBadge = null!;
        private PictureBox picAvatar = null!;
        private Label lblUserName = null!;
        private Label lblUserRole = null!;
        private Panel pnlContent = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel tsslStatus = null!;
        private ToolStripStatusLabel tsslSpacer = null!;
        private ToolStripStatusLabel tsslDateTime = null!;
        private System.Windows.Forms.Timer clockTimer = null!;
    }
}

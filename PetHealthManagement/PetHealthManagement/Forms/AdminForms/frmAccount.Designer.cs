namespace PetHealthManagement.Forms.AdminForms
{
    partial class frmAccount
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
            pnlHeader = new Panel();
            btnAddNew = new Button();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlBody = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            dgvAccounts = new DataGridView();
            lblListTitle = new Label();
            pnlFormCard = new Panel();
            btnDelete = new Button();
            btnSave = new Button();
            tvPermissions = new TreeView();
            lblPermissions = new Label();
            chkIsActive = new CheckBox();
            cboRole = new ComboBox();
            lblRole = new Label();
            cboEmployee = new ComboBox();
            lblEmployee = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblFormTitle = new Label();
            errProvider = new ErrorProvider(components);
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1030, 68);
            pnlHeader.TabIndex = 1;
            // 
            // btnAddNew
            // 
            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(868, 18);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(140, 29);
            btnAddNew.TabIndex = 0;
            btnAddNew.Text = "+ Tạo tài khoản";
            btnAddNew.Click += btnAddNew_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(447, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Cấp tài khoản đăng nhập, gán vai trò và phân quyền truy cập từng phân hệ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(325, 28);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Quản lý tài khoản và phân quyền";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(18);
            pnlBody.Size = new Size(1030, 640);
            pnlBody.TabIndex = 0;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.Location = new Point(18, 18);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(pnlListCard);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlFormCard);
            splitMain.Size = new Size(994, 604);
            splitMain.SplitterDistance = 957;
            splitMain.SplitterWidth = 12;
            splitMain.TabIndex = 0;
            // 
            // pnlListCard
            // 
            pnlListCard.Controls.Add(dgvAccounts);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Location = new Point(0, 0);
            pnlListCard.Name = "pnlListCard";
            pnlListCard.Padding = new Padding(16);
            pnlListCard.Size = new Size(957, 604);
            pnlListCard.TabIndex = 0;
            // 
            // dgvAccounts
            // 
            dgvAccounts.Dock = DockStyle.Fill;
            dgvAccounts.Location = new Point(16, 48);
            dgvAccounts.Name = "dgvAccounts";
            dgvAccounts.Size = new Size(925, 540);
            dgvAccounts.TabIndex = 0;
            dgvAccounts.SelectionChanged += dgvAccounts_SelectionChanged;
            // 
            // lblListTitle
            // 
            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Location = new Point(16, 16);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(925, 32);
            lblListTitle.TabIndex = 1;
            lblListTitle.Text = "Danh sách tài khoản hệ thống";
            // 
            // pnlFormCard
            // 
            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(tvPermissions);
            pnlFormCard.Controls.Add(lblPermissions);
            pnlFormCard.Controls.Add(chkIsActive);
            pnlFormCard.Controls.Add(cboRole);
            pnlFormCard.Controls.Add(lblRole);
            pnlFormCard.Controls.Add(cboEmployee);
            pnlFormCard.Controls.Add(lblEmployee);
            pnlFormCard.Controls.Add(txtPassword);
            pnlFormCard.Controls.Add(lblPassword);
            pnlFormCard.Controls.Add(txtUsername);
            pnlFormCard.Controls.Add(lblUsername);
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Location = new Point(0, 0);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Padding = new Padding(18);
            pnlFormCard.Size = new Size(25, 604);
            pnlFormCard.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(194, 420);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(166, 34);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(18, 420);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(166, 34);
            btnSave.TabIndex = 1;
            btnSave.Text = "Lưu tài khoản";
            btnSave.Click += btnSave_Click;
            // 
            // tvPermissions
            // 
            tvPermissions.BorderStyle = BorderStyle.FixedSingle;
            tvPermissions.CheckBoxes = true;
            tvPermissions.Location = new Point(18, 220);
            tvPermissions.Name = "tvPermissions";
            tvPermissions.Size = new Size(342, 184);
            tvPermissions.TabIndex = 2;
            // 
            // lblPermissions
            // 
            lblPermissions.AutoSize = true;
            lblPermissions.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPermissions.Location = new Point(18, 196);
            lblPermissions.Name = "lblPermissions";
            lblPermissions.Size = new Size(189, 17);
            lblPermissions.TabIndex = 3;
            lblPermissions.Text = "Phân quyền truy cập phân hệ";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(18, 164);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(165, 19);
            chkIsActive.TabIndex = 4;
            chkIsActive.Text = "Tài khoản đang hoạt động";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Items.AddRange(new object[] { "Quản trị viên", "Bác sĩ thú y", "Lễ tân", "Thủ kho", "Kế toán" });
            cboRole.Location = new Point(212, 128);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(148, 23);
            cboRole.TabIndex = 5;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(212, 108);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(40, 15);
            lblRole.TabIndex = 6;
            lblRole.Text = "Vai trò";
            // 
            // cboEmployee
            // 
            cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployee.Location = new Point(18, 128);
            cboEmployee.Name = "cboEmployee";
            cboEmployee.Size = new Size(184, 23);
            cboEmployee.TabIndex = 7;
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(18, 108);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(100, 15);
            lblEmployee.TabIndex = 8;
            lblEmployee.Text = "Nhân viên sở hữu";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(200, 72);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(160, 23);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(200, 52);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 15);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Mật khẩu *";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(18, 72);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(172, 23);
            txtUsername.TabIndex = 11;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(18, 52);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(94, 15);
            lblUsername.TabIndex = 12;
            lblUsername.Text = "Tên đăng nhập *";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitle.Location = new Point(18, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(229, 20);
            lblFormTitle.TabIndex = 13;
            lblFormTitle.Text = "Thông tin tài khoản & Quyền hạn";
            // 
            // errProvider
            // 
            errProvider.ContainerControl = this;
            // 
            // frmAccount
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmAccount";
            Text = "Quản lý tài khoản và phân quyền";
            Load += frmAccount_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Button btnAddNew = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvAccounts = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblEmployee = null!;
        private ComboBox cboEmployee = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private CheckBox chkIsActive = null!;
        private Label lblPermissions = null!;
        private TreeView tvPermissions = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private ErrorProvider errProvider = null!;
    }
}

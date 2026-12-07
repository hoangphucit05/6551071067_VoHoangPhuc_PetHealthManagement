namespace PetHealthManagement.Forms.CustomerForms
{
    partial class frmOwner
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            txtSearch = new TextBox();
            cboGroupFilter = new ComboBox();
            btnAddNew = new Button();
            pnlBody = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvOwners = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            mtxtPhone = new MaskedTextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblGroup = new Label();
            cboCustomerGroup = new ComboBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblNote = new Label();
            txtNote = new TextBox();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOwners).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(cboGroupFilter);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1030, 68);
            pnlHeader.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý chủ nuôi";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Quản lý thông tin khách hàng, liên hệ và phân nhóm khách hàng";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(520, 20);
            txtSearch.PlaceholderText = "Tìm theo tên, mã hoặc SĐT...";
            txtSearch.Size = new Size(220, 25);
            txtSearch.TextChanged += FilterChanged;

            cboGroupFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboGroupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGroupFilter.Font = new Font("Segoe UI", 9.5F);
            cboGroupFilter.Items.AddRange(new object[] { "Tất cả nhóm", "Thường", "VIP" });
            cboGroupFilter.Location = new Point(750, 20);
            cboGroupFilter.Size = new Size(128, 24);
            cboGroupFilter.SelectedIndexChanged += FilterChanged;

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(888, 18);
            btnAddNew.Size = new Size(120, 29);
            btnAddNew.Text = "+ Thêm mới";
            btnAddNew.Click += btnAddNew_Click;

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.SplitterDistance = 610;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlFormCard);

            // pnlListCard
            pnlListCard.Controls.Add(dgvOwners);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh sách chủ nuôi";

            dgvOwners.Dock = DockStyle.Fill;
            dgvOwners.SelectionChanged += dgvOwners_SelectionChanged;

            // pnlFormCard
            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnClear);
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(txtNote);
            pnlFormCard.Controls.Add(lblNote);
            pnlFormCard.Controls.Add(txtAddress);
            pnlFormCard.Controls.Add(lblAddress);
            pnlFormCard.Controls.Add(cboCustomerGroup);
            pnlFormCard.Controls.Add(lblGroup);
            pnlFormCard.Controls.Add(txtEmail);
            pnlFormCard.Controls.Add(lblEmail);
            pnlFormCard.Controls.Add(mtxtPhone);
            pnlFormCard.Controls.Add(lblPhone);
            pnlFormCard.Controls.Add(txtFullName);
            pnlFormCard.Controls.Add(lblFullName);
            pnlFormCard.Controls.Add(txtId);
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Padding = new Padding(18);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitle.Location = new Point(18, 16);
            lblFormTitle.Text = "Thông tin chi tiết";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 52);
            lblId.Text = "Mã chủ nuôi";
            txtId.Location = new Point(18, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(330, 25);

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(18, 108);
            lblFullName.Text = "Họ và tên *";
            txtFullName.Location = new Point(18, 128);
            txtFullName.Size = new Size(330, 25);

            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(18, 164);
            lblPhone.Text = "Số điện thoại *";
            mtxtPhone.Location = new Point(18, 184);
            mtxtPhone.Mask = "0000000000";
            mtxtPhone.Size = new Size(160, 25);

            lblGroup.AutoSize = true;
            lblGroup.Location = new Point(192, 164);
            lblGroup.Text = "Nhóm khách hàng";
            cboCustomerGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomerGroup.Items.AddRange(new object[] { "Thường", "VIP" });
            cboCustomerGroup.Location = new Point(192, 184);
            cboCustomerGroup.Size = new Size(156, 25);

            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(18, 220);
            lblEmail.Text = "Email";
            txtEmail.Location = new Point(18, 240);
            txtEmail.Size = new Size(330, 25);

            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(18, 276);
            lblAddress.Text = "Địa chỉ";
            txtAddress.Location = new Point(18, 296);
            txtAddress.Size = new Size(330, 25);

            lblNote.AutoSize = true;
            lblNote.Location = new Point(18, 332);
            lblNote.Text = "Ghi chú";
            txtNote.Location = new Point(18, 352);
            txtNote.Multiline = true;
            txtNote.Size = new Size(330, 68);

            btnSave.Location = new Point(18, 440);
            btnSave.Size = new Size(124, 34);
            btnSave.Text = "Lưu thông tin";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(150, 440);
            btnDelete.Size = new Size(94, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            btnClear.Location = new Point(252, 440);
            btnClear.Size = new Size(96, 34);
            btnClear.Text = "Làm mới";
            btnClear.Click += btnAddNew_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmOwner";
            Text = "Quản lý chủ nuôi";
            Load += frmOwner_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOwners).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboGroupFilter = null!;
        private Button btnAddNew = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvOwners = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPhone = null!;
        private MaskedTextBox mtxtPhone = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblGroup = null!;
        private ComboBox cboCustomerGroup = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private ErrorProvider errProvider = null!;
    }
}

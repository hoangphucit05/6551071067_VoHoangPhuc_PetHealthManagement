namespace PetHealthManagement.Forms.FinanceForms
{
    partial class frmService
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
            dgvServices = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblGroup = new Label();
            cboGroup = new ComboBox();
            lblDuration = new Label();
            nudDuration = new NumericUpDown();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            btnDelete = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServices).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(cboGroupFilter);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý dịch vụ";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Thiết lập bảng giá dịch vụ khám, cận lâm sàng, tiêm phòng và chăm sóc";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(510, 20);
            txtSearch.PlaceholderText = "Tìm mã hoặc tên dịch vụ...";
            txtSearch.Size = new Size(210, 25);
            txtSearch.TextChanged += FilterChanged;

            cboGroupFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboGroupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGroupFilter.Font = new Font("Segoe UI", 9.5F);
            cboGroupFilter.Items.AddRange(new object[] { "Tất cả nhóm", "Khám bệnh", "Cận lâm sàng", "Tiêm phòng", "Chăm sóc" });
            cboGroupFilter.Location = new Point(730, 20);
            cboGroupFilter.Size = new Size(146, 24);
            cboGroupFilter.SelectedIndexChanged += FilterChanged;

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(886, 18);
            btnAddNew.Size = new Size(122, 29);
            btnAddNew.Text = "+ Thêm dịch vụ";
            btnAddNew.Click += btnAddNew_Click;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.SplitterDistance = 610;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlFormCard);

            pnlListCard.Controls.Add(dgvServices);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Bảng giá dịch vụ thú y";

            dgvServices.Dock = DockStyle.Fill;
            dgvServices.SelectionChanged += dgvServices_SelectionChanged;

            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(chkIsActive);
            pnlFormCard.Controls.Add(nudPrice);
            pnlFormCard.Controls.Add(lblPrice);
            pnlFormCard.Controls.Add(nudDuration);
            pnlFormCard.Controls.Add(lblDuration);
            pnlFormCard.Controls.Add(cboGroup);
            pnlFormCard.Controls.Add(lblGroup);
            pnlFormCard.Controls.Add(txtName);
            pnlFormCard.Controls.Add(lblName);
            pnlFormCard.Controls.Add(txtId);
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Padding = new Padding(18);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitle.Location = new Point(18, 16);
            lblFormTitle.Text = "Chi tiết dịch vụ";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 52);
            lblId.Text = "Mã dịch vụ";
            txtId.Location = new Point(18, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(330, 25);

            lblName.AutoSize = true;
            lblName.Location = new Point(18, 108);
            lblName.Text = "Tên dịch vụ *";
            txtName.Location = new Point(18, 128);
            txtName.Size = new Size(330, 25);

            lblGroup.AutoSize = true;
            lblGroup.Location = new Point(18, 164);
            lblGroup.Text = "Nhóm dịch vụ";
            cboGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGroup.Items.AddRange(new object[] { "Khám bệnh", "Cận lâm sàng", "Tiêm phòng", "Chăm sóc" });
            cboGroup.Location = new Point(18, 184);
            cboGroup.Size = new Size(180, 25);

            lblDuration.AutoSize = true;
            lblDuration.Location = new Point(210, 164);
            lblDuration.Text = "Thời lượng (phút)";
            nudDuration.Increment = 5;
            nudDuration.Location = new Point(210, 184);
            nudDuration.Maximum = 300;
            nudDuration.Minimum = 5;
            nudDuration.Size = new Size(138, 25);
            nudDuration.Value = 30;

            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(18, 220);
            lblPrice.Text = "Đơn giá (đ)";
            nudPrice.Increment = 10000m;
            nudPrice.Location = new Point(18, 240);
            nudPrice.Maximum = 100000000m;
            nudPrice.ThousandsSeparator = true;
            nudPrice.Size = new Size(330, 25);

            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.Location = new Point(18, 282);
            chkIsActive.Text = "Đang cung cấp dịch vụ";

            btnSave.Location = new Point(18, 324);
            btnSave.Size = new Size(160, 34);
            btnSave.Text = "Lưu dịch vụ";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(190, 324);
            btnDelete.Size = new Size(158, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmService";
            Text = "Quản lý dịch vụ";
            Load += frmService_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvServices).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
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
        private DataGridView dgvServices = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblGroup = null!;
        private ComboBox cboGroup = null!;
        private Label lblDuration = null!;
        private NumericUpDown nudDuration = null!;
        private Label lblPrice = null!;
        private NumericUpDown nudPrice = null!;
        private CheckBox chkIsActive = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private ErrorProvider errProvider = null!;
    }
}

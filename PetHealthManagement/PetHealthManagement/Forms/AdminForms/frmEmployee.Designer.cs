namespace PetHealthManagement.Forms.AdminForms
{
    partial class frmEmployee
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
            btnAddNew = new Button();
            pnlBody = new Panel();
            splitOuter = new SplitContainer();
            pnlTreeCard = new Panel();
            lblTreeTitle = new Label();
            tvDepartments = new TreeView();
            splitRight = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvEmployees = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtFullName = new TextBox();
            lblDept = new Label();
            cboDepartment = new ComboBox();
            lblPos = new Label();
            txtPosition = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblHireDate = new Label();
            dtpHireDate = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnSave = new Button();
            btnDelete = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitOuter).BeginInit();
            splitOuter.Panel1.SuspendLayout();
            splitOuter.Panel2.SuspendLayout();
            splitOuter.SuspendLayout();
            pnlTreeCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitRight).BeginInit();
            splitRight.Panel1.SuspendLayout();
            splitRight.Panel2.SuspendLayout();
            splitRight.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý nhân viên";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Quản lý hồ sơ nhân sự phòng khám theo phòng ban và chức vụ";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(620, 20);
            txtSearch.PlaceholderText = "Tìm mã, tên nhân viên, SĐT...";
            txtSearch.Size = new Size(256, 25);
            txtSearch.TextChanged += FilterChanged;

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(886, 18);
            btnAddNew.Size = new Size(122, 29);
            btnAddNew.Text = "+ Thêm nhân viên";
            btnAddNew.Click += btnAddNew_Click;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitOuter);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            splitOuter.Dock = DockStyle.Fill;
            splitOuter.FixedPanel = FixedPanel.Panel1;
            splitOuter.SplitterDistance = 215;
            splitOuter.SplitterWidth = 12;
            splitOuter.Panel1.Controls.Add(pnlTreeCard);
            splitOuter.Panel2.Controls.Add(splitRight);

            pnlTreeCard.Controls.Add(tvDepartments);
            pnlTreeCard.Controls.Add(lblTreeTitle);
            pnlTreeCard.Dock = DockStyle.Fill;
            pnlTreeCard.Padding = new Padding(12);

            lblTreeTitle.Dock = DockStyle.Top;
            lblTreeTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTreeTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTreeTitle.Height = 28;
            lblTreeTitle.Text = "Phòng ban";

            tvDepartments.BorderStyle = BorderStyle.None;
            tvDepartments.Dock = DockStyle.Fill;
            tvDepartments.Font = new Font("Segoe UI", 9.5F);
            tvDepartments.HideSelection = false;
            tvDepartments.AfterSelect += tvDepartments_AfterSelect;

            splitRight.Dock = DockStyle.Fill;
            splitRight.FixedPanel = FixedPanel.Panel2;
            splitRight.SplitterDistance = 420;
            splitRight.SplitterWidth = 12;
            splitRight.Panel1.Controls.Add(pnlListCard);
            splitRight.Panel2.Controls.Add(pnlFormCard);

            pnlListCard.Controls.Add(dgvEmployees);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(14);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 30;
            lblListTitle.Text = "Danh sách nhân viên";

            dgvEmployees.Dock = DockStyle.Fill;
            dgvEmployees.SelectionChanged += dgvEmployees_SelectionChanged;

            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(cboStatus);
            pnlFormCard.Controls.Add(lblStatus);
            pnlFormCard.Controls.Add(dtpHireDate);
            pnlFormCard.Controls.Add(lblHireDate);
            pnlFormCard.Controls.Add(txtPhone);
            pnlFormCard.Controls.Add(lblPhone);
            pnlFormCard.Controls.Add(txtPosition);
            pnlFormCard.Controls.Add(lblPos);
            pnlFormCard.Controls.Add(cboDepartment);
            pnlFormCard.Controls.Add(lblDept);
            pnlFormCard.Controls.Add(txtFullName);
            pnlFormCard.Controls.Add(lblName);
            pnlFormCard.Controls.Add(txtId);
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Padding = new Padding(16);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitle.Location = new Point(16, 14);
            lblFormTitle.Text = "Thông tin nhân viên";

            lblId.AutoSize = true;
            lblId.Location = new Point(16, 48);
            lblId.Text = "Mã nhân viên";
            txtId.Location = new Point(16, 68);
            txtId.ReadOnly = true;
            txtId.Size = new Size(300, 25);

            lblName.AutoSize = true;
            lblName.Location = new Point(16, 104);
            lblName.Text = "Họ và tên *";
            txtFullName.Location = new Point(16, 124);
            txtFullName.Size = new Size(300, 25);

            lblDept.AutoSize = true;
            lblDept.Location = new Point(16, 160);
            lblDept.Text = "Phòng ban";
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartment.Items.AddRange(new object[] { "Ban Giám đốc", "Bác sĩ thú y", "Lễ tân & CSKH", "Dược & Kho", "Kế toán" });
            cboDepartment.Location = new Point(16, 180);
            cboDepartment.Size = new Size(300, 25);

            lblPos.AutoSize = true;
            lblPos.Location = new Point(16, 216);
            lblPos.Text = "Chức vụ";
            txtPosition.Location = new Point(16, 236);
            txtPosition.Size = new Size(300, 25);

            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(16, 272);
            lblPhone.Text = "Số điện thoại *";
            txtPhone.Location = new Point(16, 292);
            txtPhone.Size = new Size(300, 25);

            lblHireDate.AutoSize = true;
            lblHireDate.Location = new Point(16, 328);
            lblHireDate.Text = "Ngày vào làm";
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dtpHireDate.Location = new Point(16, 348);
            dtpHireDate.Size = new Size(144, 25);

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(172, 328);
            lblStatus.Text = "Trạng thái";
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Đang làm việc", "Nghỉ phép", "Đã nghỉ việc" });
            cboStatus.Location = new Point(172, 348);
            cboStatus.Size = new Size(144, 25);

            btnSave.Location = new Point(16, 396);
            btnSave.Size = new Size(144, 34);
            btnSave.Text = "Lưu nhân viên";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(172, 396);
            btnDelete.Size = new Size(144, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmEmployee";
            Text = "Quản lý nhân viên";
            Load += frmEmployee_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitOuter.Panel1.ResumeLayout(false);
            splitOuter.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitOuter).EndInit();
            splitOuter.ResumeLayout(false);
            pnlTreeCard.ResumeLayout(false);
            splitRight.Panel1.ResumeLayout(false);
            splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitRight).EndInit();
            splitRight.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private TextBox txtSearch = null!;
        private Button btnAddNew = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitOuter = null!;
        private Panel pnlTreeCard = null!;
        private Label lblTreeTitle = null!;
        private TreeView tvDepartments = null!;
        private SplitContainer splitRight = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvEmployees = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblName = null!;
        private TextBox txtFullName = null!;
        private Label lblDept = null!;
        private ComboBox cboDepartment = null!;
        private Label lblPos = null!;
        private TextBox txtPosition = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblHireDate = null!;
        private DateTimePicker dtpHireDate = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private ErrorProvider errProvider = null!;
    }
}

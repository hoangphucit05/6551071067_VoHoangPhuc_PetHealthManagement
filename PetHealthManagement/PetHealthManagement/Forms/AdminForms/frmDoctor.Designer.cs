namespace PetHealthManagement.Forms.AdminForms
{
    partial class frmDoctor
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
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvDoctors = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtFullName = new TextBox();
            lblSpecialty = new Label();
            cboSpecialty = new ComboBox();
            lblLicense = new Label();
            txtLicense = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblCases = new Label();
            nudCases = new NumericUpDown();
            lblSchedule = new Label();
            clbWorkDays = new CheckedListBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCases).BeginInit();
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
            lblTitle.Text = "Quản lý bác sĩ thú y";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Chuyên khoa, chứng chỉ hành nghề, lịch trực tuần và hiệu suất khám";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(620, 20);
            txtSearch.PlaceholderText = "Tìm bác sĩ hoặc chuyên khoa...";
            txtSearch.Size = new Size(256, 25);
            txtSearch.TextChanged += FilterChanged;

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(886, 18);
            btnAddNew.Size = new Size(122, 29);
            btnAddNew.Text = "+ Thêm bác sĩ";
            btnAddNew.Click += btnAddNew_Click;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.SplitterDistance = 605;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlFormCard);

            pnlListCard.Controls.Add(dgvDoctors);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh sách bác sĩ thú y";

            dgvDoctors.Dock = DockStyle.Fill;
            dgvDoctors.SelectionChanged += dgvDoctors_SelectionChanged;

            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(chkIsActive);
            pnlFormCard.Controls.Add(clbWorkDays);
            pnlFormCard.Controls.Add(lblSchedule);
            pnlFormCard.Controls.Add(nudCases);
            pnlFormCard.Controls.Add(lblCases);
            pnlFormCard.Controls.Add(txtPhone);
            pnlFormCard.Controls.Add(lblPhone);
            pnlFormCard.Controls.Add(txtLicense);
            pnlFormCard.Controls.Add(lblLicense);
            pnlFormCard.Controls.Add(cboSpecialty);
            pnlFormCard.Controls.Add(lblSpecialty);
            pnlFormCard.Controls.Add(txtFullName);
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
            lblFormTitle.Text = "Hồ sơ bác sĩ";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 52);
            lblId.Text = "Mã bác sĩ";
            txtId.Location = new Point(18, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(110, 25);

            lblName.AutoSize = true;
            lblName.Location = new Point(138, 52);
            lblName.Text = "Họ tên bác sĩ *";
            txtFullName.Location = new Point(138, 72);
            txtFullName.Size = new Size(216, 25);

            lblSpecialty.AutoSize = true;
            lblSpecialty.Location = new Point(18, 108);
            lblSpecialty.Text = "Chuyên khoa";
            cboSpecialty.Items.AddRange(new object[] { "Nội khoa & Tiêm phòng", "Da liễu & Ngoại khoa", "Chẩn đoán hình ảnh", "Cấp cứu & Hồi sức" });
            cboSpecialty.Location = new Point(18, 128);
            cboSpecialty.Size = new Size(336, 25);

            lblLicense.AutoSize = true;
            lblLicense.Location = new Point(18, 164);
            lblLicense.Text = "Số chứng chỉ hành nghề";
            txtLicense.Location = new Point(18, 184);
            txtLicense.Size = new Size(180, 25);

            lblCases.AutoSize = true;
            lblCases.Location = new Point(210, 164);
            lblCases.Text = "Ca khám / tháng";
            nudCases.Location = new Point(210, 184);
            nudCases.Maximum = 1000;
            nudCases.Size = new Size(144, 25);

            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(18, 220);
            lblPhone.Text = "Số điện thoại *";
            txtPhone.Location = new Point(18, 240);
            txtPhone.Size = new Size(336, 25);

            lblSchedule.AutoSize = true;
            lblSchedule.Location = new Point(18, 276);
            lblSchedule.Text = "Lịch trực trong tuần";
            clbWorkDays.BorderStyle = BorderStyle.FixedSingle;
            clbWorkDays.CheckOnClick = true;
            clbWorkDays.Items.AddRange(new object[] { "T2", "T3", "T4", "T5", "T6", "T7", "CN" });
            clbWorkDays.Location = new Point(18, 296);
            clbWorkDays.MultiColumn = true;
            clbWorkDays.Size = new Size(336, 68);

            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.Location = new Point(18, 376);
            chkIsActive.Text = "Đang trực khám tại phòng mạch";

            btnSave.Location = new Point(18, 414);
            btnSave.Size = new Size(162, 34);
            btnSave.Text = "Lưu bác sĩ";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(192, 414);
            btnDelete.Size = new Size(162, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmDoctor";
            Text = "Quản lý bác sĩ thú y";
            Load += frmDoctor_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCases).EndInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private TextBox txtSearch = null!;
        private Button btnAddNew = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvDoctors = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblName = null!;
        private TextBox txtFullName = null!;
        private Label lblSpecialty = null!;
        private ComboBox cboSpecialty = null!;
        private Label lblLicense = null!;
        private TextBox txtLicense = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblCases = null!;
        private NumericUpDown nudCases = null!;
        private Label lblSchedule = null!;
        private CheckedListBox clbWorkDays = null!;
        private CheckBox chkIsActive = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private ErrorProvider errProvider = null!;
    }
}

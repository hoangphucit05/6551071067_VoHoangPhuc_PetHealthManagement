namespace PetHealthManagement.Forms.MedicalForms
{
    partial class frmVaccination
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
            tlpKpi = new TableLayoutPanel();
            pnlKpi1 = new Panel();
            pnlKpi2 = new Panel();
            pnlKpi3 = new Panel();
            pnlKpi4 = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvVaccinations = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblPet = new Label();
            cboPet = new ComboBox();
            lblVaccine = new Label();
            cboVaccine = new ComboBox();
            lblDose = new Label();
            cboDose = new ComboBox();
            lblAdminDate = new Label();
            dtpAdminDate = new DateTimePicker();
            lblNextDate = new Label();
            dtpNextDate = new DateTimePicker();
            lblDoctor = new Label();
            cboDoctor = new ComboBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnSave = new Button();
            btnDelete = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpKpi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVaccinations).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            // pnlHeader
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
            lblTitle.Text = "Quản lý tiêm phòng";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Theo dõi mũi tiêm Vaccine, lịch nhắc lại và cảnh báo quá hạn";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(620, 20);
            txtSearch.PlaceholderText = "Tìm thú cưng hoặc tên vaccine...";
            txtSearch.Size = new Size(256, 25);
            txtSearch.TextChanged += (_, _) => BindGrid();

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(886, 18);
            btnAddNew.Size = new Size(122, 29);
            btnAddNew.Text = "+ Ghi nhận tiêm";
            btnAddNew.Click += (_, _) => PrepareNewEntry();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Controls.Add(tlpKpi);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            // tlpKpi
            tlpKpi.ColumnCount = 4;
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.Controls.Add(pnlKpi1, 0, 0);
            tlpKpi.Controls.Add(pnlKpi2, 1, 0);
            tlpKpi.Controls.Add(pnlKpi3, 2, 0);
            tlpKpi.Controls.Add(pnlKpi4, 3, 0);
            tlpKpi.Dock = DockStyle.Top;
            tlpKpi.Height = 104;
            tlpKpi.Padding = new Padding(0, 0, 0, 12);
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlKpi1.Dock = DockStyle.Fill;
            pnlKpi1.Margin = new Padding(0, 0, 10, 0);
            pnlKpi2.Dock = DockStyle.Fill;
            pnlKpi2.Margin = new Padding(4, 0, 8, 0);
            pnlKpi3.Dock = DockStyle.Fill;
            pnlKpi3.Margin = new Padding(6, 0, 6, 0);
            pnlKpi4.Dock = DockStyle.Fill;
            pnlKpi4.Margin = new Padding(10, 0, 0, 0);

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.SplitterDistance = 610;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlFormCard);

            // pnlListCard
            pnlListCard.Controls.Add(dgvVaccinations);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh sách mũi tiêm phòng";

            dgvVaccinations.Dock = DockStyle.Fill;
            dgvVaccinations.SelectionChanged += dgvVaccinations_SelectionChanged;

            // pnlFormCard
            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(cboStatus);
            pnlFormCard.Controls.Add(lblStatus);
            pnlFormCard.Controls.Add(cboDoctor);
            pnlFormCard.Controls.Add(lblDoctor);
            pnlFormCard.Controls.Add(dtpNextDate);
            pnlFormCard.Controls.Add(lblNextDate);
            pnlFormCard.Controls.Add(dtpAdminDate);
            pnlFormCard.Controls.Add(lblAdminDate);
            pnlFormCard.Controls.Add(cboDose);
            pnlFormCard.Controls.Add(lblDose);
            pnlFormCard.Controls.Add(cboVaccine);
            pnlFormCard.Controls.Add(lblVaccine);
            pnlFormCard.Controls.Add(cboPet);
            pnlFormCard.Controls.Add(lblPet);
            pnlFormCard.Controls.Add(txtId);
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Padding = new Padding(18);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitle.Location = new Point(18, 16);
            lblFormTitle.Text = "Thông tin mũi tiêm";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 52);
            lblId.Text = "Mã phiếu tiêm";
            txtId.Location = new Point(18, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(330, 25);

            lblPet.AutoSize = true;
            lblPet.Location = new Point(18, 108);
            lblPet.Text = "Thú cưng *";
            cboPet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPet.Location = new Point(18, 128);
            cboPet.Size = new Size(330, 25);

            lblVaccine.AutoSize = true;
            lblVaccine.Location = new Point(18, 164);
            lblVaccine.Text = "Loại Vaccine *";
            cboVaccine.Items.AddRange(new object[]
            {
                "Rabies (Phòng dại)",
                "Vaccine 7 bệnh (DHPP)",
                "Vaccine 5 bệnh chó",
                "Vaccine 4 bệnh mèo",
                "Bordetella (Ho cũi chó)"
            });
            cboVaccine.Location = new Point(18, 184);
            cboVaccine.Size = new Size(204, 25);

            lblDose.AutoSize = true;
            lblDose.Location = new Point(232, 164);
            lblDose.Text = "Mũi số";
            cboDose.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDose.Items.AddRange(new object[] { "Mũi 1", "Mũi 2", "Mũi 3", "Mũi nhắc năm" });
            cboDose.Location = new Point(232, 184);
            cboDose.Size = new Size(116, 25);

            lblAdminDate.AutoSize = true;
            lblAdminDate.Location = new Point(18, 220);
            lblAdminDate.Text = "Ngày tiêm";
            dtpAdminDate.Format = DateTimePickerFormat.Short;
            dtpAdminDate.Location = new Point(18, 240);
            dtpAdminDate.Size = new Size(158, 25);

            lblNextDate.AutoSize = true;
            lblNextDate.Location = new Point(188, 220);
            lblNextDate.Text = "Ngày nhắc lại";
            dtpNextDate.Format = DateTimePickerFormat.Short;
            dtpNextDate.Location = new Point(188, 240);
            dtpNextDate.Size = new Size(160, 25);

            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(18, 276);
            lblDoctor.Text = "Bác sĩ thực hiện";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Location = new Point(18, 296);
            cboDoctor.Size = new Size(188, 25);

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(216, 276);
            lblStatus.Text = "Trạng thái";
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Đã tiêm", "Sắp đến hạn", "Quá hạn" });
            cboStatus.Location = new Point(216, 296);
            cboStatus.Size = new Size(132, 25);

            btnSave.Location = new Point(18, 344);
            btnSave.Size = new Size(160, 34);
            btnSave.Text = "Lưu mũi tiêm";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(190, 344);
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
            Name = "frmVaccination";
            Text = "Quản lý tiêm phòng";
            Load += frmVaccination_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVaccinations).EndInit();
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
        private TableLayoutPanel tlpKpi = null!;
        private Panel pnlKpi1 = null!;
        private Panel pnlKpi2 = null!;
        private Panel pnlKpi3 = null!;
        private Panel pnlKpi4 = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvVaccinations = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblPet = null!;
        private ComboBox cboPet = null!;
        private Label lblVaccine = null!;
        private ComboBox cboVaccine = null!;
        private Label lblDose = null!;
        private ComboBox cboDose = null!;
        private Label lblAdminDate = null!;
        private DateTimePicker dtpAdminDate = null!;
        private Label lblNextDate = null!;
        private DateTimePicker dtpNextDate = null!;
        private Label lblDoctor = null!;
        private ComboBox cboDoctor = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private ErrorProvider errProvider = null!;
    }
}

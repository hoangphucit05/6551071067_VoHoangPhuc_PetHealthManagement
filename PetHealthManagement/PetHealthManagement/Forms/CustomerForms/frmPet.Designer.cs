namespace PetHealthManagement.Forms.CustomerForms
{
    partial class frmPet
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
            cboSpeciesFilter = new ComboBox();
            btnViewDetail = new Button();
            btnAddNew = new Button();
            pnlBody = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvPets = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            picPetAvatar = new PictureBox();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblSpecies = new Label();
            cboSpecies = new ComboBox();
            lblBreed = new Label();
            txtBreed = new TextBox();
            lblGender = new Label();
            cboGender = new ComboBox();
            lblBirthDate = new Label();
            dtpBirthDate = new DateTimePicker();
            lblWeight = new Label();
            nudWeight = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblOwner = new Label();
            cboOwner = new ComboBox();
            lblMicrochip = new Label();
            txtMicrochip = new TextBox();
            lblAllergies = new Label();
            txtAllergies = new TextBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvPets).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPetAvatar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(btnViewDetail);
            pnlHeader.Controls.Add(cboSpeciesFilter);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý thú cưng";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Theo dõi danh sách thú cưng, chủ nuôi và mở nhanh hồ sơ chi tiết";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(410, 20);
            txtSearch.PlaceholderText = "Tìm tên thú cưng, mã, chủ nuôi...";
            txtSearch.Size = new Size(210, 25);
            txtSearch.TextChanged += FilterChanged;

            cboSpeciesFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboSpeciesFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeciesFilter.Font = new Font("Segoe UI", 9.5F);
            cboSpeciesFilter.Items.AddRange(new object[] { "Tất cả loài", "Chó", "Mèo", "Khác" });
            cboSpeciesFilter.Location = new Point(630, 20);
            cboSpeciesFilter.Size = new Size(116, 24);
            cboSpeciesFilter.SelectedIndexChanged += FilterChanged;

            btnViewDetail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewDetail.Location = new Point(756, 18);
            btnViewDetail.Size = new Size(124, 29);
            btnViewDetail.Text = "Xem hồ sơ";
            btnViewDetail.Click += btnViewDetail_Click;

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(890, 18);
            btnAddNew.Size = new Size(118, 29);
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
            splitMain.SplitterDistance = 600;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlFormCard);

            // pnlListCard
            pnlListCard.Controls.Add(dgvPets);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh sách thú cưng (Nhấp đúp để xem hồ sơ)";

            dgvPets.Dock = DockStyle.Fill;
            dgvPets.SelectionChanged += dgvPets_SelectionChanged;
            dgvPets.CellDoubleClick += (_, _) => OpenSelectedPetDetail();

            // pnlFormCard
            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnClear);
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(txtAllergies);
            pnlFormCard.Controls.Add(lblAllergies);
            pnlFormCard.Controls.Add(txtMicrochip);
            pnlFormCard.Controls.Add(lblMicrochip);
            pnlFormCard.Controls.Add(cboOwner);
            pnlFormCard.Controls.Add(lblOwner);
            pnlFormCard.Controls.Add(cboStatus);
            pnlFormCard.Controls.Add(lblStatus);
            pnlFormCard.Controls.Add(nudWeight);
            pnlFormCard.Controls.Add(lblWeight);
            pnlFormCard.Controls.Add(dtpBirthDate);
            pnlFormCard.Controls.Add(lblBirthDate);
            pnlFormCard.Controls.Add(cboGender);
            pnlFormCard.Controls.Add(lblGender);
            pnlFormCard.Controls.Add(txtBreed);
            pnlFormCard.Controls.Add(lblBreed);
            pnlFormCard.Controls.Add(cboSpecies);
            pnlFormCard.Controls.Add(lblSpecies);
            pnlFormCard.Controls.Add(txtName);
            pnlFormCard.Controls.Add(lblName);
            pnlFormCard.Controls.Add(txtId);
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(picPetAvatar);
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Padding = new Padding(18);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitle.Location = new Point(18, 16);
            lblFormTitle.Text = "Thông tin thú cưng";

            picPetAvatar.Location = new Point(18, 48);
            picPetAvatar.Size = new Size(54, 54);
            picPetAvatar.TabStop = false;
            picPetAvatar.Paint += picPetAvatar_Paint;

            lblId.AutoSize = true;
            lblId.Location = new Point(84, 48);
            lblId.Text = "Mã thú cưng";
            txtId.Location = new Point(84, 68);
            txtId.ReadOnly = true;
            txtId.Size = new Size(110, 25);

            lblName.AutoSize = true;
            lblName.Location = new Point(204, 48);
            lblName.Text = "Tên thú cưng *";
            txtName.Location = new Point(204, 68);
            txtName.Size = new Size(156, 25);

            lblSpecies.AutoSize = true;
            lblSpecies.Location = new Point(18, 110);
            lblSpecies.Text = "Loài";
            cboSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpecies.Items.AddRange(new object[] { "Chó", "Mèo", "Khác" });
            cboSpecies.Location = new Point(18, 130);
            cboSpecies.Size = new Size(164, 25);

            lblBreed.AutoSize = true;
            lblBreed.Location = new Point(194, 110);
            lblBreed.Text = "Giống";
            txtBreed.Location = new Point(194, 130);
            txtBreed.Size = new Size(166, 25);

            lblGender.AutoSize = true;
            lblGender.Location = new Point(18, 166);
            lblGender.Text = "Giới tính";
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.Items.AddRange(new object[] { "Đực", "Cái" });
            cboGender.Location = new Point(18, 186);
            cboGender.Size = new Size(164, 25);

            lblBirthDate.AutoSize = true;
            lblBirthDate.Location = new Point(194, 166);
            lblBirthDate.Text = "Ngày sinh";
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(194, 186);
            dtpBirthDate.Size = new Size(166, 25);

            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(18, 222);
            lblWeight.Text = "Cân nặng (kg)";
            nudWeight.DecimalPlaces = 1;
            nudWeight.Increment = 0.5m;
            nudWeight.Location = new Point(18, 242);
            nudWeight.Maximum = 150m;
            nudWeight.Minimum = 0.2m;
            nudWeight.Size = new Size(164, 25);
            nudWeight.Value = 5.0m;

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(194, 222);
            lblStatus.Text = "Trạng thái";
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Đang theo dõi", "Điều trị", "Ngừng theo dõi" });
            cboStatus.Location = new Point(194, 242);
            cboStatus.Size = new Size(166, 25);

            lblOwner.AutoSize = true;
            lblOwner.Location = new Point(18, 278);
            lblOwner.Text = "Chủ nuôi *";
            cboOwner.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOwner.Location = new Point(18, 298);
            cboOwner.Size = new Size(342, 25);

            lblMicrochip.AutoSize = true;
            lblMicrochip.Location = new Point(18, 334);
            lblMicrochip.Text = "Mã Microchip";
            txtMicrochip.Location = new Point(18, 354);
            txtMicrochip.Size = new Size(342, 25);

            lblAllergies.AutoSize = true;
            lblAllergies.Location = new Point(18, 390);
            lblAllergies.Text = "Tiền sử dị ứng / Lưu ý";
            txtAllergies.Location = new Point(18, 410);
            txtAllergies.Size = new Size(342, 25);

            btnSave.Location = new Point(18, 456);
            btnSave.Size = new Size(132, 34);
            btnSave.Text = "Lưu thú cưng";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(158, 456);
            btnDelete.Size = new Size(94, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            btnClear.Location = new Point(260, 456);
            btnClear.Size = new Size(100, 34);
            btnClear.Text = "Làm mới";
            btnClear.Click += btnAddNew_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmPet";
            Text = "Quản lý thú cưng";
            Load += frmPet_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPets).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPetAvatar).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboSpeciesFilter = null!;
        private Button btnViewDetail = null!;
        private Button btnAddNew = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvPets = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private PictureBox picPetAvatar = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblSpecies = null!;
        private ComboBox cboSpecies = null!;
        private Label lblBreed = null!;
        private TextBox txtBreed = null!;
        private Label lblGender = null!;
        private ComboBox cboGender = null!;
        private Label lblBirthDate = null!;
        private DateTimePicker dtpBirthDate = null!;
        private Label lblWeight = null!;
        private NumericUpDown nudWeight = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Label lblOwner = null!;
        private ComboBox cboOwner = null!;
        private Label lblMicrochip = null!;
        private TextBox txtMicrochip = null!;
        private Label lblAllergies = null!;
        private TextBox txtAllergies = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private ErrorProvider errProvider = null!;
    }
}

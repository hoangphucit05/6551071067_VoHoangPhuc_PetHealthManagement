namespace PetHealthManagement.Forms.CustomerForms
{
    partial class frmPetDetail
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            cboSelectPet = new ComboBox();
            btnBackToPets = new Button();
            pnlBody = new Panel();
            tlpTopCards = new TableLayoutPanel();
            pnlPetCard = new Panel();
            picPetAvatar = new PictureBox();
            lblPetName = new Label();
            lblPetMeta = new Label();
            lblPetMicrochip = new Label();
            lblPetAllergy = new Label();
            pnlOwnerCard = new Panel();
            lblOwnerHeading = new Label();
            lblOwnerName = new Label();
            lblOwnerContact = new Label();
            lblOwnerAddress = new Label();
            lblOwnerGroup = new Label();
            pnlTabsCard = new Panel();
            tabDetail = new TabControl();
            tabMedical = new TabPage();
            dgvMedicalHistory = new DataGridView();
            tabVaccination = new TabPage();
            dgvVaccinationHistory = new DataGridView();
            tabWeight = new TabPage();
            pnlWeightChart = new Panel();
            tabPrescription = new TabPage();
            dgvPrescriptions = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpTopCards.SuspendLayout();
            pnlPetCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPetAvatar).BeginInit();
            pnlOwnerCard.SuspendLayout();
            pnlTabsCard.SuspendLayout();
            tabDetail.SuspendLayout();
            tabMedical.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicalHistory).BeginInit();
            tabVaccination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVaccinationHistory).BeginInit();
            tabWeight.SuspendLayout();
            tabPrescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnBackToPets);
            pnlHeader.Controls.Add(cboSelectPet);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Chi tiết hồ sơ thú cưng";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Thông tin tổng hợp bệnh án, tiêm phòng, cân nặng và đơn thuốc";

            cboSelectPet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboSelectPet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSelectPet.Font = new Font("Segoe UI", 9.5F);
            cboSelectPet.Location = new Point(626, 20);
            cboSelectPet.Size = new Size(230, 24);
            cboSelectPet.SelectedIndexChanged += cboSelectPet_SelectedIndexChanged;

            btnBackToPets.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBackToPets.Location = new Point(866, 18);
            btnBackToPets.Size = new Size(142, 29);
            btnBackToPets.Text = "← Danh sách thú cưng";
            btnBackToPets.Click += (_, _) => BackToPetListRequested?.Invoke();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(pnlTabsCard);
            pnlBody.Controls.Add(tlpTopCards);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            // tlpTopCards
            tlpTopCards.ColumnCount = 2;
            tlpTopCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tlpTopCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlpTopCards.Controls.Add(pnlPetCard, 0, 0);
            tlpTopCards.Controls.Add(pnlOwnerCard, 1, 0);
            tlpTopCards.Dock = DockStyle.Top;
            tlpTopCards.Height = 166;
            tlpTopCards.RowCount = 1;
            tlpTopCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // pnlPetCard
            pnlPetCard.Controls.Add(lblPetAllergy);
            pnlPetCard.Controls.Add(lblPetMicrochip);
            pnlPetCard.Controls.Add(lblPetMeta);
            pnlPetCard.Controls.Add(lblPetName);
            pnlPetCard.Controls.Add(picPetAvatar);
            pnlPetCard.Dock = DockStyle.Fill;
            pnlPetCard.Margin = new Padding(0, 0, 10, 12);
            pnlPetCard.Padding = new Padding(16);

            picPetAvatar.Location = new Point(18, 22);
            picPetAvatar.Size = new Size(80, 80);
            picPetAvatar.TabStop = false;
            picPetAvatar.Paint += picPetAvatar_Paint;

            lblPetName.AutoSize = true;
            lblPetName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPetName.ForeColor = Color.FromArgb(30, 41, 59);
            lblPetName.Location = new Point(116, 18);
            lblPetName.Text = "Milu (TC001)";

            lblPetMeta.AutoSize = true;
            lblPetMeta.Font = new Font("Segoe UI", 9.5F);
            lblPetMeta.ForeColor = Color.FromArgb(71, 85, 105);
            lblPetMeta.Location = new Point(118, 52);
            lblPetMeta.Text = "Chó • Poodle • Đực • 6.2 kg";

            lblPetMicrochip.AutoSize = true;
            lblPetMicrochip.Font = new Font("Segoe UI", 9F);
            lblPetMicrochip.ForeColor = Color.FromArgb(100, 116, 139);
            lblPetMicrochip.Location = new Point(118, 78);
            lblPetMicrochip.Text = "Microchip: MC-900112";

            lblPetAllergy.AutoSize = true;
            lblPetAllergy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPetAllergy.ForeColor = Color.FromArgb(220, 38, 38);
            lblPetAllergy.Location = new Point(118, 104);
            lblPetAllergy.Text = "Lưu ý dị ứng: Không";

            // pnlOwnerCard
            pnlOwnerCard.Controls.Add(lblOwnerGroup);
            pnlOwnerCard.Controls.Add(lblOwnerAddress);
            pnlOwnerCard.Controls.Add(lblOwnerContact);
            pnlOwnerCard.Controls.Add(lblOwnerName);
            pnlOwnerCard.Controls.Add(lblOwnerHeading);
            pnlOwnerCard.Dock = DockStyle.Fill;
            pnlOwnerCard.Margin = new Padding(4, 0, 0, 12);
            pnlOwnerCard.Padding = new Padding(16);

            lblOwnerHeading.AutoSize = true;
            lblOwnerHeading.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOwnerHeading.ForeColor = Color.FromArgb(100, 116, 139);
            lblOwnerHeading.Location = new Point(18, 16);
            lblOwnerHeading.Text = "THÔNG TIN CHỦ NUÔI";

            lblOwnerName.AutoSize = true;
            lblOwnerName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblOwnerName.ForeColor = Color.FromArgb(30, 41, 59);
            lblOwnerName.Location = new Point(18, 42);
            lblOwnerName.Text = "Nguyễn Văn An";

            lblOwnerContact.AutoSize = true;
            lblOwnerContact.Font = new Font("Segoe UI", 9.5F);
            lblOwnerContact.ForeColor = Color.FromArgb(71, 85, 105);
            lblOwnerContact.Location = new Point(18, 74);
            lblOwnerContact.Text = "SĐT: 0901234567 • Email: an.nguyen@gmail.com";

            lblOwnerAddress.AutoSize = true;
            lblOwnerAddress.Font = new Font("Segoe UI", 9F);
            lblOwnerAddress.ForeColor = Color.FromArgb(100, 116, 139);
            lblOwnerAddress.Location = new Point(18, 98);
            lblOwnerAddress.Text = "Địa chỉ: 123 Lê Lợi, Q.1, TP.HCM";

            lblOwnerGroup.AutoSize = true;
            lblOwnerGroup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOwnerGroup.ForeColor = Color.FromArgb(13, 148, 136);
            lblOwnerGroup.Location = new Point(18, 122);
            lblOwnerGroup.Text = "Nhóm khách hàng: VIP";

            // pnlTabsCard
            pnlTabsCard.Controls.Add(tabDetail);
            pnlTabsCard.Dock = DockStyle.Fill;
            pnlTabsCard.Padding = new Padding(14);

            tabDetail.Controls.Add(tabMedical);
            tabDetail.Controls.Add(tabVaccination);
            tabDetail.Controls.Add(tabWeight);
            tabDetail.Controls.Add(tabPrescription);
            tabDetail.Dock = DockStyle.Fill;
            tabDetail.Font = new Font("Segoe UI", 9.5F);

            tabMedical.BackColor = Color.White;
            tabMedical.Controls.Add(dgvMedicalHistory);
            tabMedical.Padding = new Padding(8);
            tabMedical.Text = "Lịch sử khám bệnh";
            dgvMedicalHistory.Dock = DockStyle.Fill;

            tabVaccination.BackColor = Color.White;
            tabVaccination.Controls.Add(dgvVaccinationHistory);
            tabVaccination.Padding = new Padding(8);
            tabVaccination.Text = "Lịch sử tiêm phòng";
            dgvVaccinationHistory.Dock = DockStyle.Fill;

            tabWeight.BackColor = Color.White;
            tabWeight.Controls.Add(pnlWeightChart);
            tabWeight.Padding = new Padding(8);
            tabWeight.Text = "Biểu đồ cân nặng";
            pnlWeightChart.Dock = DockStyle.Fill;
            pnlWeightChart.Paint += pnlWeightChart_Paint;
            pnlWeightChart.Resize += (_, _) => pnlWeightChart.Invalidate();

            tabPrescription.BackColor = Color.White;
            tabPrescription.Controls.Add(dgvPrescriptions);
            tabPrescription.Padding = new Padding(8);
            tabPrescription.Text = "Đơn thuốc đã kê";
            dgvPrescriptions.Dock = DockStyle.Fill;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmPetDetail";
            Text = "Chi tiết hồ sơ thú cưng";
            Load += frmPetDetail_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpTopCards.ResumeLayout(false);
            pnlPetCard.ResumeLayout(false);
            pnlPetCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPetAvatar).EndInit();
            pnlOwnerCard.ResumeLayout(false);
            pnlOwnerCard.PerformLayout();
            pnlTabsCard.ResumeLayout(false);
            tabDetail.ResumeLayout(false);
            tabMedical.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMedicalHistory).EndInit();
            tabVaccination.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVaccinationHistory).EndInit();
            tabWeight.ResumeLayout(false);
            tabPrescription.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private ComboBox cboSelectPet = null!;
        private Button btnBackToPets = null!;
        private Panel pnlBody = null!;
        private TableLayoutPanel tlpTopCards = null!;
        private Panel pnlPetCard = null!;
        private PictureBox picPetAvatar = null!;
        private Label lblPetName = null!;
        private Label lblPetMeta = null!;
        private Label lblPetMicrochip = null!;
        private Label lblPetAllergy = null!;
        private Panel pnlOwnerCard = null!;
        private Label lblOwnerHeading = null!;
        private Label lblOwnerName = null!;
        private Label lblOwnerContact = null!;
        private Label lblOwnerAddress = null!;
        private Label lblOwnerGroup = null!;
        private Panel pnlTabsCard = null!;
        private TabControl tabDetail = null!;
        private TabPage tabMedical = null!;
        private DataGridView dgvMedicalHistory = null!;
        private TabPage tabVaccination = null!;
        private DataGridView dgvVaccinationHistory = null!;
        private TabPage tabWeight = null!;
        private Panel pnlWeightChart = null!;
        private TabPage tabPrescription = null!;
        private DataGridView dgvPrescriptions = null!;
    }
}

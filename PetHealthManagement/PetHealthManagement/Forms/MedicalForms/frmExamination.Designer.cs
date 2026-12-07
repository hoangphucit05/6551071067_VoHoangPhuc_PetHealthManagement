namespace PetHealthManagement.Forms.MedicalForms
{
    partial class frmExamination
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
            cboPet = new ComboBox();
            cboDoctor = new ComboBox();
            btnSaveRecord = new Button();
            pnlBody = new Panel();
            tlpMain = new TableLayoutPanel();
            pnlIntakeCard = new Panel();
            lblIntakeTitle = new Label();
            grpVitals = new GroupBox();
            lblWeight = new Label();
            nudWeight = new NumericUpDown();
            lblTemp = new Label();
            nudTemp = new NumericUpDown();
            lblHeartRate = new Label();
            nudHeartRate = new NumericUpDown();
            lblSymptoms = new Label();
            rtbSymptoms = new RichTextBox();
            lblServices = new Label();
            clbServices = new CheckedListBox();
            pnlDiagnosisCard = new Panel();
            lblDiagnosisTitle = new Label();
            lblRecordId = new Label();
            txtRecordId = new TextBox();
            lblExamDate = new Label();
            dtpExamDate = new DateTimePicker();
            lblPetSummary = new Label();
            lblDiagnosis = new Label();
            txtDiagnosis = new TextBox();
            lblTreatment = new Label();
            rtbTreatment = new RichTextBox();
            btnGoPrescription = new Button();
            btnReset = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlIntakeCard.SuspendLayout();
            grpVitals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTemp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeartRate).BeginInit();
            pnlDiagnosisCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnSaveRecord);
            pnlHeader.Controls.Add(cboDoctor);
            pnlHeader.Controls.Add(cboPet);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Tiếp nhận & Khám bệnh";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Ghi nhận sinh hiệu, triệu chứng lâm sàng, chẩn đoán và hướng điều trị";

            cboPet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboPet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPet.Font = new Font("Segoe UI", 9.5F);
            cboPet.Location = new Point(470, 20);
            cboPet.Size = new Size(215, 24);
            cboPet.SelectedIndexChanged += cboPet_SelectedIndexChanged;

            cboDoctor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Segoe UI", 9.5F);
            cboDoctor.Location = new Point(695, 20);
            cboDoctor.Size = new Size(175, 24);

            btnSaveRecord.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveRecord.Location = new Point(880, 18);
            btnSaveRecord.Size = new Size(128, 29);
            btnSaveRecord.Text = "Lưu bệnh án";
            btnSaveRecord.Click += btnSaveRecord_Click;

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(tlpMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpMain.Controls.Add(pnlIntakeCard, 0, 0);
            tlpMain.Controls.Add(pnlDiagnosisCard, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // pnlIntakeCard
            pnlIntakeCard.AutoScroll = true;
            pnlIntakeCard.Controls.Add(clbServices);
            pnlIntakeCard.Controls.Add(lblServices);
            pnlIntakeCard.Controls.Add(rtbSymptoms);
            pnlIntakeCard.Controls.Add(lblSymptoms);
            pnlIntakeCard.Controls.Add(grpVitals);
            pnlIntakeCard.Controls.Add(lblIntakeTitle);
            pnlIntakeCard.Dock = DockStyle.Fill;
            pnlIntakeCard.Margin = new Padding(0, 0, 10, 0);
            pnlIntakeCard.Padding = new Padding(18);

            lblIntakeTitle.AutoSize = true;
            lblIntakeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblIntakeTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblIntakeTitle.Location = new Point(18, 16);
            lblIntakeTitle.Text = "1. Tiếp nhận & Chỉ số sinh tồn";

            grpVitals.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpVitals.Location = new Point(18, 50);
            grpVitals.Size = new Size(430, 88);
            grpVitals.Text = "Sinh hiệu hiện tại";
            grpVitals.Controls.Add(nudHeartRate);
            grpVitals.Controls.Add(lblHeartRate);
            grpVitals.Controls.Add(nudTemp);
            grpVitals.Controls.Add(lblTemp);
            grpVitals.Controls.Add(nudWeight);
            grpVitals.Controls.Add(lblWeight);

            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Segoe UI", 9F);
            lblWeight.Location = new Point(14, 26);
            lblWeight.Text = "Cân nặng (kg)";
            nudWeight.DecimalPlaces = 1;
            nudWeight.Font = new Font("Segoe UI", 9.5F);
            nudWeight.Increment = 0.5m;
            nudWeight.Location = new Point(14, 48);
            nudWeight.Maximum = 150m;
            nudWeight.Size = new Size(120, 25);

            lblTemp.AutoSize = true;
            lblTemp.Font = new Font("Segoe UI", 9F);
            lblTemp.Location = new Point(152, 26);
            lblTemp.Text = "Nhiệt độ (°C)";
            nudTemp.DecimalPlaces = 1;
            nudTemp.Font = new Font("Segoe UI", 9.5F);
            nudTemp.Increment = 0.1m;
            nudTemp.Location = new Point(152, 48);
            nudTemp.Maximum = 45m;
            nudTemp.Minimum = 34m;
            nudTemp.Size = new Size(120, 25);
            nudTemp.Value = 38.5m;

            lblHeartRate.AutoSize = true;
            lblHeartRate.Font = new Font("Segoe UI", 9F);
            lblHeartRate.Location = new Point(290, 26);
            lblHeartRate.Text = "Nhịp tim (bpm)";
            nudHeartRate.Font = new Font("Segoe UI", 9.5F);
            nudHeartRate.Location = new Point(290, 48);
            nudHeartRate.Maximum = 260;
            nudHeartRate.Minimum = 40;
            nudHeartRate.Size = new Size(120, 25);
            nudHeartRate.Value = 96;

            lblSymptoms.AutoSize = true;
            lblSymptoms.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSymptoms.Location = new Point(18, 152);
            lblSymptoms.Text = "Triệu chứng lâm sàng *";

            rtbSymptoms.BorderStyle = BorderStyle.FixedSingle;
            rtbSymptoms.Font = new Font("Segoe UI", 9.5F);
            rtbSymptoms.Location = new Point(18, 176);
            rtbSymptoms.Size = new Size(430, 125);

            lblServices.AutoSize = true;
            lblServices.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblServices.Location = new Point(18, 316);
            lblServices.Text = "Chỉ định dịch vụ / Cận lâm sàng";

            clbServices.BorderStyle = BorderStyle.FixedSingle;
            clbServices.CheckOnClick = true;
            clbServices.Font = new Font("Segoe UI", 9.5F);
            clbServices.Items.AddRange(new object[]
            {
                "Khám tổng quát",
                "Xét nghiệm máu (CBC)",
                "Siêu âm ổ bụng",
                "Soi kính hiển vi (Da/Tai)",
                "Chụp X-Quang",
                "Test nhanh Parvo / Care"
            });
            clbServices.Location = new Point(18, 340);
            clbServices.Size = new Size(430, 170);

            // pnlDiagnosisCard
            pnlDiagnosisCard.AutoScroll = true;
            pnlDiagnosisCard.Controls.Add(btnReset);
            pnlDiagnosisCard.Controls.Add(btnGoPrescription);
            pnlDiagnosisCard.Controls.Add(rtbTreatment);
            pnlDiagnosisCard.Controls.Add(lblTreatment);
            pnlDiagnosisCard.Controls.Add(txtDiagnosis);
            pnlDiagnosisCard.Controls.Add(lblDiagnosis);
            pnlDiagnosisCard.Controls.Add(lblPetSummary);
            pnlDiagnosisCard.Controls.Add(dtpExamDate);
            pnlDiagnosisCard.Controls.Add(lblExamDate);
            pnlDiagnosisCard.Controls.Add(txtRecordId);
            pnlDiagnosisCard.Controls.Add(lblRecordId);
            pnlDiagnosisCard.Controls.Add(lblDiagnosisTitle);
            pnlDiagnosisCard.Dock = DockStyle.Fill;
            pnlDiagnosisCard.Margin = new Padding(6, 0, 0, 0);
            pnlDiagnosisCard.Padding = new Padding(18);

            lblDiagnosisTitle.AutoSize = true;
            lblDiagnosisTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDiagnosisTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblDiagnosisTitle.Location = new Point(18, 16);
            lblDiagnosisTitle.Text = "2. Chẩn đoán & Kết luận điều trị";

            lblRecordId.AutoSize = true;
            lblRecordId.Location = new Point(18, 52);
            lblRecordId.Text = "Mã bệnh án";
            txtRecordId.Location = new Point(18, 72);
            txtRecordId.ReadOnly = true;
            txtRecordId.Size = new Size(200, 25);

            lblExamDate.AutoSize = true;
            lblExamDate.Location = new Point(236, 52);
            lblExamDate.Text = "Ngày giờ khám";
            dtpExamDate.Format = DateTimePickerFormat.Custom;
            dtpExamDate.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpExamDate.Location = new Point(236, 72);
            dtpExamDate.Size = new Size(218, 25);

            lblPetSummary.AutoSize = false;
            lblPetSummary.BackColor = Color.FromArgb(241, 245, 249);
            lblPetSummary.Font = new Font("Segoe UI", 9F);
            lblPetSummary.ForeColor = Color.FromArgb(51, 65, 85);
            lblPetSummary.Location = new Point(18, 112);
            lblPetSummary.Padding = new Padding(10, 8, 10, 8);
            lblPetSummary.Size = new Size(436, 48);

            lblDiagnosis.AutoSize = true;
            lblDiagnosis.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDiagnosis.Location = new Point(18, 174);
            lblDiagnosis.Text = "Chẩn đoán chính *";
            txtDiagnosis.Font = new Font("Segoe UI", 10F);
            txtDiagnosis.Location = new Point(18, 198);
            txtDiagnosis.Size = new Size(436, 25);

            lblTreatment.AutoSize = true;
            lblTreatment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTreatment.Location = new Point(18, 238);
            lblTreatment.Text = "Hướng điều trị & Dặn dò chủ nuôi";
            rtbTreatment.BorderStyle = BorderStyle.FixedSingle;
            rtbTreatment.Font = new Font("Segoe UI", 9.5F);
            rtbTreatment.Location = new Point(18, 262);
            rtbTreatment.Size = new Size(436, 176);

            btnGoPrescription.Location = new Point(18, 456);
            btnGoPrescription.Size = new Size(190, 36);
            btnGoPrescription.Text = "Kê đơn thuốc ngay →";
            btnGoPrescription.Click += btnGoPrescription_Click;

            btnReset.Location = new Point(220, 456);
            btnReset.Size = new Size(120, 36);
            btnReset.Text = "Làm mới phiếu";
            btnReset.Click += (_, _) => PrepareNewExam();

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmExamination";
            Text = "Tiếp nhận và khám bệnh";
            Load += frmExamination_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlIntakeCard.ResumeLayout(false);
            pnlIntakeCard.PerformLayout();
            grpVitals.ResumeLayout(false);
            grpVitals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTemp).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeartRate).EndInit();
            pnlDiagnosisCard.ResumeLayout(false);
            pnlDiagnosisCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private ComboBox cboPet = null!;
        private ComboBox cboDoctor = null!;
        private Button btnSaveRecord = null!;
        private Panel pnlBody = null!;
        private TableLayoutPanel tlpMain = null!;
        private Panel pnlIntakeCard = null!;
        private Label lblIntakeTitle = null!;
        private GroupBox grpVitals = null!;
        private Label lblWeight = null!;
        private NumericUpDown nudWeight = null!;
        private Label lblTemp = null!;
        private NumericUpDown nudTemp = null!;
        private Label lblHeartRate = null!;
        private NumericUpDown nudHeartRate = null!;
        private Label lblSymptoms = null!;
        private RichTextBox rtbSymptoms = null!;
        private Label lblServices = null!;
        private CheckedListBox clbServices = null!;
        private Panel pnlDiagnosisCard = null!;
        private Label lblDiagnosisTitle = null!;
        private Label lblRecordId = null!;
        private TextBox txtRecordId = null!;
        private Label lblExamDate = null!;
        private DateTimePicker dtpExamDate = null!;
        private Label lblPetSummary = null!;
        private Label lblDiagnosis = null!;
        private TextBox txtDiagnosis = null!;
        private Label lblTreatment = null!;
        private RichTextBox rtbTreatment = null!;
        private Button btnGoPrescription = null!;
        private Button btnReset = null!;
        private ErrorProvider errProvider = null!;
    }
}

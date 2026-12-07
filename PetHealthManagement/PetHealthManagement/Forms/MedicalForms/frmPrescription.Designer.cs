namespace PetHealthManagement.Forms.MedicalForms
{
    partial class frmPrescription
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
            btnNew = new Button();
            pnlBody = new Panel();
            pnlEntryCard = new Panel();
            lblEntryTitle = new Label();
            lblId = new Label();
            txtPrescriptionId = new TextBox();
            lblMedicine = new Label();
            cboMedicine = new ComboBox();
            lblStockInfo = new Label();
            lblQty = new Label();
            nudQuantity = new NumericUpDown();
            lblDays = new Label();
            nudDays = new NumericUpDown();
            lblDosage = new Label();
            txtDosage = new TextBox();
            btnAddItem = new Button();
            pnlGridCard = new Panel();
            lblGridTitle = new Label();
            dgvItems = new DataGridView();
            pnlFooterBar = new Panel();
            btnRemoveItem = new Button();
            lblTotalAmount = new Label();
            btnSavePrescription = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlEntryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDays).BeginInit();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlFooterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnNew);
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
            lblTitle.Text = "Kê đơn thuốc";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Chọn thuốc theo tồn kho, chỉ định liều dùng và lưu đơn thuốc cho thú cưng";

            cboPet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboPet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPet.Font = new Font("Segoe UI", 9.5F);
            cboPet.Location = new Point(470, 20);
            cboPet.Size = new Size(215, 24);

            cboDoctor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Segoe UI", 9.5F);
            cboDoctor.Location = new Point(695, 20);
            cboDoctor.Size = new Size(175, 24);

            btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNew.Location = new Point(880, 18);
            btnNew.Size = new Size(128, 29);
            btnNew.Text = "+ Tạo đơn mới";
            btnNew.Click += (_, _) => PrepareNewPrescription();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(pnlGridCard);
            pnlBody.Controls.Add(pnlEntryCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            // pnlEntryCard
            pnlEntryCard.Controls.Add(btnAddItem);
            pnlEntryCard.Controls.Add(txtDosage);
            pnlEntryCard.Controls.Add(lblDosage);
            pnlEntryCard.Controls.Add(nudDays);
            pnlEntryCard.Controls.Add(lblDays);
            pnlEntryCard.Controls.Add(nudQuantity);
            pnlEntryCard.Controls.Add(lblQty);
            pnlEntryCard.Controls.Add(lblStockInfo);
            pnlEntryCard.Controls.Add(cboMedicine);
            pnlEntryCard.Controls.Add(lblMedicine);
            pnlEntryCard.Controls.Add(txtPrescriptionId);
            pnlEntryCard.Controls.Add(lblId);
            pnlEntryCard.Controls.Add(lblEntryTitle);
            pnlEntryCard.Dock = DockStyle.Top;
            pnlEntryCard.Height = 166;
            pnlEntryCard.Padding = new Padding(16);

            lblEntryTitle.AutoSize = true;
            lblEntryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEntryTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblEntryTitle.Location = new Point(16, 14);
            lblEntryTitle.Text = "Thêm thuốc vào đơn";

            lblId.AutoSize = true;
            lblId.Location = new Point(16, 48);
            lblId.Text = "Mã đơn thuốc";
            txtPrescriptionId.Location = new Point(16, 68);
            txtPrescriptionId.ReadOnly = true;
            txtPrescriptionId.Size = new Size(130, 25);

            lblMedicine.AutoSize = true;
            lblMedicine.Location = new Point(160, 48);
            lblMedicine.Text = "Chọn thuốc *";
            cboMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMedicine.Location = new Point(160, 68);
            cboMedicine.Size = new Size(290, 25);
            cboMedicine.SelectedIndexChanged += cboMedicine_SelectedIndexChanged;

            lblStockInfo.AutoSize = true;
            lblStockInfo.Font = new Font("Segoe UI", 8.5F);
            lblStockInfo.ForeColor = Color.FromArgb(13, 148, 136);
            lblStockInfo.Location = new Point(160, 96);
            lblStockInfo.Text = "Tồn kho: 120 Viên • Đơn giá: 8,000 đ";

            lblQty.AutoSize = true;
            lblQty.Location = new Point(464, 48);
            lblQty.Text = "Số lượng";
            nudQuantity.Location = new Point(464, 68);
            nudQuantity.Maximum = 500;
            nudQuantity.Minimum = 1;
            nudQuantity.Size = new Size(92, 25);
            nudQuantity.Value = 10;

            lblDays.AutoSize = true;
            lblDays.Location = new Point(568, 48);
            lblDays.Text = "Số ngày";
            nudDays.Location = new Point(568, 68);
            nudDays.Maximum = 90;
            nudDays.Minimum = 1;
            nudDays.Size = new Size(88, 25);
            nudDays.Value = 5;

            lblDosage.AutoSize = true;
            lblDosage.Location = new Point(668, 48);
            lblDosage.Text = "Liều dùng & Cách uống *";
            txtDosage.Location = new Point(668, 68);
            txtDosage.PlaceholderText = "Vd: 1 viên x 2 lần/ngày sau ăn";
            txtDosage.Size = new Size(304, 25);

            btnAddItem.Location = new Point(822, 108);
            btnAddItem.Size = new Size(150, 34);
            btnAddItem.Text = "+ Thêm vào đơn";
            btnAddItem.Click += btnAddItem_Click;

            // pnlGridCard
            pnlGridCard.Controls.Add(dgvItems);
            pnlGridCard.Controls.Add(pnlFooterBar);
            pnlGridCard.Controls.Add(lblGridTitle);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Padding = new Padding(16);

            lblGridTitle.Dock = DockStyle.Top;
            lblGridTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblGridTitle.Height = 32;
            lblGridTitle.Text = "Chi tiết đơn thuốc";

            dgvItems.Dock = DockStyle.Fill;

            pnlFooterBar.Dock = DockStyle.Bottom;
            pnlFooterBar.Height = 52;
            pnlFooterBar.Controls.Add(btnSavePrescription);
            pnlFooterBar.Controls.Add(lblTotalAmount);
            pnlFooterBar.Controls.Add(btnRemoveItem);

            btnRemoveItem.Location = new Point(0, 10);
            btnRemoveItem.Size = new Size(146, 34);
            btnRemoveItem.Text = "Xóa dòng đã chọn";
            btnRemoveItem.Click += btnRemoveItem_Click;

            lblTotalAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalAmount.AutoSize = false;
            lblTotalAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(13, 148, 136);
            lblTotalAmount.Location = new Point(510, 12);
            lblTotalAmount.Size = new Size(280, 28);
            lblTotalAmount.Text = "Tổng tiền thuốc: 0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;

            btnSavePrescription.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSavePrescription.Location = new Point(802, 8);
            btnSavePrescription.Size = new Size(160, 36);
            btnSavePrescription.Text = "Lưu đơn thuốc";
            btnSavePrescription.Click += btnSavePrescription_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmPrescription";
            Text = "Kê đơn thuốc";
            Load += frmPrescription_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlEntryCard.ResumeLayout(false);
            pnlEntryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDays).EndInit();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlFooterBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private ComboBox cboPet = null!;
        private ComboBox cboDoctor = null!;
        private Button btnNew = null!;
        private Panel pnlBody = null!;
        private Panel pnlEntryCard = null!;
        private Label lblEntryTitle = null!;
        private Label lblId = null!;
        private TextBox txtPrescriptionId = null!;
        private Label lblMedicine = null!;
        private ComboBox cboMedicine = null!;
        private Label lblStockInfo = null!;
        private Label lblQty = null!;
        private NumericUpDown nudQuantity = null!;
        private Label lblDays = null!;
        private NumericUpDown nudDays = null!;
        private Label lblDosage = null!;
        private TextBox txtDosage = null!;
        private Button btnAddItem = null!;
        private Panel pnlGridCard = null!;
        private Label lblGridTitle = null!;
        private DataGridView dgvItems = null!;
        private Panel pnlFooterBar = null!;
        private Button btnRemoveItem = null!;
        private Label lblTotalAmount = null!;
        private Button btnSavePrescription = null!;
        private ErrorProvider errProvider = null!;
    }
}

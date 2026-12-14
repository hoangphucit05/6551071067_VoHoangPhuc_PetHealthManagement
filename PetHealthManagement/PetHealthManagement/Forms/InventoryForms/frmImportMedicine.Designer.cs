namespace PetHealthManagement.Forms.InventoryForms
{
    partial class frmImportMedicine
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
            btnNewReceipt = new Button();
            pnlBody = new Panel();
            pnlEntryCard = new Panel();
            lblEntryTitle = new Label();
            lblReceiptId = new Label();
            txtReceiptId = new TextBox();
            lblSupplier = new Label();
            cboSupplier = new ComboBox();
            lblImportDate = new Label();
            dtpImportDate = new DateTimePicker();
            lblMedicine = new Label();
            cboMedicine = new ComboBox();
            lblBatch = new Label();
            txtBatch = new TextBox();
            lblExpiry = new Label();
            dtpExpiry = new DateTimePicker();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            lblImportPrice = new Label();
            nudImportPrice = new NumericUpDown();
            btnAddItem = new Button();
            pnlGridCard = new Panel();
            lblGridTitle = new Label();
            dgvItems = new DataGridView();
            pnlFooterBar = new Panel();
            btnRemoveItem = new Button();
            lblTotalAmount = new Label();
            btnConfirmImport = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlEntryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudImportPrice).BeginInit();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlFooterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnNewReceipt);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý nhập thuốc";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Lập phiếu nhập kho từ nhà cung cấp, cập nhật số lô, hạn dùng và tồn kho";

            btnNewReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewReceipt.Location = new Point(868, 18);
            btnNewReceipt.Size = new Size(140, 29);
            btnNewReceipt.Text = "+ Phiếu nhập mới";
            btnNewReceipt.Click += btnNewReceipt_Click;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(pnlGridCard);
            pnlBody.Controls.Add(pnlEntryCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            pnlEntryCard.Controls.Add(btnAddItem);
            pnlEntryCard.Controls.Add(nudImportPrice);
            pnlEntryCard.Controls.Add(lblImportPrice);
            pnlEntryCard.Controls.Add(nudQty);
            pnlEntryCard.Controls.Add(lblQty);
            pnlEntryCard.Controls.Add(dtpExpiry);
            pnlEntryCard.Controls.Add(lblExpiry);
            pnlEntryCard.Controls.Add(txtBatch);
            pnlEntryCard.Controls.Add(lblBatch);
            pnlEntryCard.Controls.Add(cboMedicine);
            pnlEntryCard.Controls.Add(lblMedicine);
            pnlEntryCard.Controls.Add(dtpImportDate);
            pnlEntryCard.Controls.Add(lblImportDate);
            pnlEntryCard.Controls.Add(cboSupplier);
            pnlEntryCard.Controls.Add(lblSupplier);
            pnlEntryCard.Controls.Add(txtReceiptId);
            pnlEntryCard.Controls.Add(lblReceiptId);
            pnlEntryCard.Controls.Add(lblEntryTitle);
            pnlEntryCard.Dock = DockStyle.Top;
            pnlEntryCard.Height = 192;
            pnlEntryCard.Padding = new Padding(16);

            lblEntryTitle.AutoSize = true;
            lblEntryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEntryTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblEntryTitle.Location = new Point(16, 12);
            lblEntryTitle.Text = "Thông tin phiếu nhập & Chi tiết hàng hóa";

            lblReceiptId.AutoSize = true;
            lblReceiptId.Location = new Point(16, 42);
            lblReceiptId.Text = "Số phiếu nhập";
            txtReceiptId.Location = new Point(16, 62);
            txtReceiptId.ReadOnly = true;
            txtReceiptId.Size = new Size(140, 25);

            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(170, 42);
            lblSupplier.Text = "Nhà cung cấp *";
            cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSupplier.Location = new Point(170, 62);
            cboSupplier.Size = new Size(340, 25);

            lblImportDate.AutoSize = true;
            lblImportDate.Location = new Point(524, 42);
            lblImportDate.Text = "Ngày nhập kho";
            dtpImportDate.Format = DateTimePickerFormat.Short;
            dtpImportDate.Location = new Point(524, 62);
            dtpImportDate.Size = new Size(150, 25);

            lblMedicine.AutoSize = true;
            lblMedicine.Location = new Point(16, 102);
            lblMedicine.Text = "Thuốc nhập *";
            cboMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMedicine.Location = new Point(16, 122);
            cboMedicine.Size = new Size(240, 25);
            cboMedicine.SelectedIndexChanged += cboMedicine_SelectedIndexChanged;

            lblBatch.AutoSize = true;
            lblBatch.Location = new Point(268, 102);
            lblBatch.Text = "Số lô";
            txtBatch.Location = new Point(268, 122);
            txtBatch.Size = new Size(110, 25);

            lblExpiry.AutoSize = true;
            lblExpiry.Location = new Point(390, 102);
            lblExpiry.Text = "Hạn dùng";
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Location = new Point(390, 122);
            dtpExpiry.Size = new Size(120, 25);

            lblQty.AutoSize = true;
            lblQty.Location = new Point(522, 102);
            lblQty.Text = "Số lượng";
            nudQty.Location = new Point(522, 122);
            nudQty.Maximum = 10000;
            nudQty.Minimum = 1;
            nudQty.Size = new Size(92, 25);
            nudQty.Value = 20;

            lblImportPrice.AutoSize = true;
            lblImportPrice.Location = new Point(626, 102);
            lblImportPrice.Text = "Đơn giá nhập (đ)";
            nudImportPrice.Increment = 1000m;
            nudImportPrice.Location = new Point(626, 122);
            nudImportPrice.Maximum = 100000000m;
            nudImportPrice.ThousandsSeparator = true;
            nudImportPrice.Size = new Size(150, 25);

            btnAddItem.Location = new Point(792, 118);
            btnAddItem.Size = new Size(168, 32);
            btnAddItem.Text = "+ Thêm vào phiếu";
            btnAddItem.Click += btnAddItem_Click;

            pnlGridCard.Controls.Add(dgvItems);
            pnlGridCard.Controls.Add(pnlFooterBar);
            pnlGridCard.Controls.Add(lblGridTitle);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Padding = new Padding(16);

            lblGridTitle.Dock = DockStyle.Top;
            lblGridTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblGridTitle.Height = 32;
            lblGridTitle.Text = "Chi tiết hàng nhập kho";

            dgvItems.Dock = DockStyle.Fill;

            pnlFooterBar.Dock = DockStyle.Bottom;
            pnlFooterBar.Height = 52;
            pnlFooterBar.Controls.Add(btnConfirmImport);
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
            lblTotalAmount.Location = new Point(500, 12);
            lblTotalAmount.Size = new Size(276, 28);
            lblTotalAmount.Text = "Tổng tiền nhập: 0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;

            btnConfirmImport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirmImport.Location = new Point(788, 8);
            btnConfirmImport.Size = new Size(174, 36);
            btnConfirmImport.Text = "Xác nhận nhập kho";
            btnConfirmImport.Click += btnConfirmImport_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmImportMedicine";
            Text = "Quản lý nhập thuốc";
            Load += frmImportMedicine_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlEntryCard.ResumeLayout(false);
            pnlEntryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudImportPrice).EndInit();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlFooterBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Button btnNewReceipt = null!;
        private Panel pnlBody = null!;
        private Panel pnlEntryCard = null!;
        private Label lblEntryTitle = null!;
        private Label lblReceiptId = null!;
        private TextBox txtReceiptId = null!;
        private Label lblSupplier = null!;
        private ComboBox cboSupplier = null!;
        private Label lblImportDate = null!;
        private DateTimePicker dtpImportDate = null!;
        private Label lblMedicine = null!;
        private ComboBox cboMedicine = null!;
        private Label lblBatch = null!;
        private TextBox txtBatch = null!;
        private Label lblExpiry = null!;
        private DateTimePicker dtpExpiry = null!;
        private Label lblQty = null!;
        private NumericUpDown nudQty = null!;
        private Label lblImportPrice = null!;
        private NumericUpDown nudImportPrice = null!;
        private Button btnAddItem = null!;
        private Panel pnlGridCard = null!;
        private Label lblGridTitle = null!;
        private DataGridView dgvItems = null!;
        private Panel pnlFooterBar = null!;
        private Button btnRemoveItem = null!;
        private Label lblTotalAmount = null!;
        private Button btnConfirmImport = null!;
        private ErrorProvider errProvider = null!;
    }
}

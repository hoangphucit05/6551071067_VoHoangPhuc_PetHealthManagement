namespace PetHealthManagement.Forms.FinanceForms
{
    partial class frmInvoice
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
            btnNewInvoice = new Button();
            pnlBody = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvInvoices = new DataGridView();
            pnlDetailCard = new Panel();
            lblDetailTitle = new Label();
            lblInvoiceId = new Label();
            txtInvoiceId = new TextBox();
            lblPet = new Label();
            cboPet = new ComboBox();
            lblItemType = new Label();
            cboItemType = new ComboBox();
            lblItem = new Label();
            cboItem = new ComboBox();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            btnAddLine = new Button();
            dgvInvoiceItems = new DataGridView();
            pnlSummary = new Panel();
            lblDiscount = new Label();
            nudDiscount = new NumericUpDown();
            lblFinalAmount = new Label();
            btnSaveInvoice = new Button();
            btnPayNow = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            pnlDetailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceItems).BeginInit();
            pnlSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiscount).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnNewInvoice);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý hóa đơn";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Tổng hợp chi phí dịch vụ thú y, thuốc kê đơn và lập hóa đơn thu tiền";

            btnNewInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewInvoice.Location = new Point(868, 18);
            btnNewInvoice.Size = new Size(140, 29);
            btnNewInvoice.Text = "+ Lập hóa đơn mới";
            btnNewInvoice.Click += btnNewInvoice_Click;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            splitMain.Dock = DockStyle.Fill;
            splitMain.SplitterDistance = 420;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlDetailCard);

            pnlListCard.Controls.Add(dgvInvoices);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh sách hóa đơn";

            dgvInvoices.Dock = DockStyle.Fill;
            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;

            pnlDetailCard.Controls.Add(dgvInvoiceItems);
            pnlDetailCard.Controls.Add(pnlSummary);
            pnlDetailCard.Controls.Add(btnAddLine);
            pnlDetailCard.Controls.Add(nudQty);
            pnlDetailCard.Controls.Add(lblQty);
            pnlDetailCard.Controls.Add(cboItem);
            pnlDetailCard.Controls.Add(lblItem);
            pnlDetailCard.Controls.Add(cboItemType);
            pnlDetailCard.Controls.Add(lblItemType);
            pnlDetailCard.Controls.Add(cboPet);
            pnlDetailCard.Controls.Add(lblPet);
            pnlDetailCard.Controls.Add(txtInvoiceId);
            pnlDetailCard.Controls.Add(lblInvoiceId);
            pnlDetailCard.Controls.Add(lblDetailTitle);
            pnlDetailCard.Dock = DockStyle.Fill;
            pnlDetailCard.Padding = new Padding(16);

            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblDetailTitle.Location = new Point(16, 14);
            lblDetailTitle.Text = "Chi tiết hóa đơn";

            lblInvoiceId.AutoSize = true;
            lblInvoiceId.Location = new Point(16, 46);
            lblInvoiceId.Text = "Mã hóa đơn";
            txtInvoiceId.Location = new Point(16, 66);
            txtInvoiceId.ReadOnly = true;
            txtInvoiceId.Size = new Size(120, 25);

            lblPet.AutoSize = true;
            lblPet.Location = new Point(148, 46);
            lblPet.Text = "Thú cưng / Khách hàng";
            cboPet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPet.Location = new Point(148, 66);
            cboPet.Size = new Size(390, 25);

            lblItemType.AutoSize = true;
            lblItemType.Location = new Point(16, 102);
            lblItemType.Text = "Loại mục";
            cboItemType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboItemType.Items.AddRange(new object[] { "Dịch vụ", "Thuốc" });
            cboItemType.Location = new Point(16, 122);
            cboItemType.Size = new Size(100, 25);
            cboItemType.SelectedIndexChanged += cboItemType_SelectedIndexChanged;

            lblItem.AutoSize = true;
            lblItem.Location = new Point(126, 102);
            lblItem.Text = "Chọn dịch vụ / thuốc";
            cboItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cboItem.Location = new Point(126, 122);
            cboItem.Size = new Size(216, 25);

            lblQty.AutoSize = true;
            lblQty.Location = new Point(352, 102);
            lblQty.Text = "SL";
            nudQty.Location = new Point(352, 122);
            nudQty.Maximum = 500;
            nudQty.Minimum = 1;
            nudQty.Size = new Size(64, 25);
            nudQty.Value = 1;

            btnAddLine.Location = new Point(426, 120);
            btnAddLine.Size = new Size(112, 28);
            btnAddLine.Text = "+ Thêm dòng";
            btnAddLine.Click += btnAddLine_Click;

            dgvInvoiceItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInvoiceItems.Location = new Point(16, 162);
            dgvInvoiceItems.Size = new Size(522, 330);

            pnlSummary.Dock = DockStyle.Bottom;
            pnlSummary.Height = 90;
            pnlSummary.Controls.Add(btnPayNow);
            pnlSummary.Controls.Add(btnSaveInvoice);
            pnlSummary.Controls.Add(lblFinalAmount);
            pnlSummary.Controls.Add(nudDiscount);
            pnlSummary.Controls.Add(lblDiscount);

            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(0, 12);
            lblDiscount.Text = "Giảm giá (%):";

            nudDiscount.Location = new Point(92, 9);
            nudDiscount.Maximum = 100;
            nudDiscount.Size = new Size(70, 25);
            nudDiscount.ValueChanged += nudDiscount_ValueChanged;

            lblFinalAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFinalAmount.AutoSize = false;
            lblFinalAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFinalAmount.ForeColor = Color.FromArgb(13, 148, 136);
            lblFinalAmount.Location = new Point(220, 8);
            lblFinalAmount.Size = new Size(300, 28);
            lblFinalAmount.Text = "Thành tiền: 0 đ";
            lblFinalAmount.TextAlign = ContentAlignment.MiddleRight;

            btnSaveInvoice.Location = new Point(0, 46);
            btnSaveInvoice.Size = new Size(154, 34);
            btnSaveInvoice.Text = "Lưu hóa đơn";
            btnSaveInvoice.Click += btnSaveInvoice_Click;

            btnPayNow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPayNow.Location = new Point(350, 46);
            btnPayNow.Size = new Size(170, 34);
            btnPayNow.Text = "Thanh toán ngay →";
            btnPayNow.Click += btnPayNow_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmInvoice";
            Text = "Quản lý hóa đơn";
            Load += frmInvoice_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            pnlDetailCard.ResumeLayout(false);
            pnlDetailCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceItems).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiscount).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Button btnNewInvoice = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvInvoices = null!;
        private Panel pnlDetailCard = null!;
        private Label lblDetailTitle = null!;
        private Label lblInvoiceId = null!;
        private TextBox txtInvoiceId = null!;
        private Label lblPet = null!;
        private ComboBox cboPet = null!;
        private Label lblItemType = null!;
        private ComboBox cboItemType = null!;
        private Label lblItem = null!;
        private ComboBox cboItem = null!;
        private Label lblQty = null!;
        private NumericUpDown nudQty = null!;
        private Button btnAddLine = null!;
        private DataGridView dgvInvoiceItems = null!;
        private Panel pnlSummary = null!;
        private Label lblDiscount = null!;
        private NumericUpDown nudDiscount = null!;
        private Label lblFinalAmount = null!;
        private Button btnSaveInvoice = null!;
        private Button btnPayNow = null!;
    }
}

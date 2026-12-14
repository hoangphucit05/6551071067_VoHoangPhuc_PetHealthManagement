namespace PetHealthManagement.Forms.FinanceForms
{
    partial class frmPayment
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
            rdoAll = new RadioButton();
            rdoUnpaid = new RadioButton();
            rdoPaid = new RadioButton();
            pnlBody = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvInvoices = new DataGridView();
            pnlHistoryTitle = new Label();
            dgvPayments = new DataGridView();
            pnlPayCard = new Panel();
            lblPayTitle = new Label();
            lblInvoiceInfo = new Label();
            lblMethod = new Label();
            cboMethod = new ComboBox();
            lblAmountDue = new Label();
            txtAmountDue = new TextBox();
            lblTendered = new Label();
            nudTendered = new NumericUpDown();
            lblChange = new Label();
            lblRef = new Label();
            txtReference = new TextBox();
            lblNote = new Label();
            txtNote = new TextBox();
            btnConfirmPay = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            pnlPayCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTendered).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(rdoPaid);
            pnlHeader.Controls.Add(rdoUnpaid);
            pnlHeader.Controls.Add(rdoAll);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý thanh toán";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Thu tiền hóa đơn (Tiền mặt, Chuyển khoản, Thẻ) và tra cứu biên lai";

            rdoAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoAll.AutoSize = true;
            rdoAll.Checked = true;
            rdoAll.Location = new Point(660, 22);
            rdoAll.Text = "Tất cả";
            rdoAll.CheckedChanged += FilterChanged;

            rdoUnpaid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoUnpaid.AutoSize = true;
            rdoUnpaid.Location = new Point(735, 22);
            rdoUnpaid.Text = "Chưa thanh toán";
            rdoUnpaid.CheckedChanged += FilterChanged;

            rdoPaid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoPaid.AutoSize = true;
            rdoPaid.Location = new Point(868, 22);
            rdoPaid.Text = "Đã thanh toán";
            rdoPaid.CheckedChanged += FilterChanged;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.SplitterDistance = 610;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlPayCard);

            pnlListCard.Controls.Add(dgvPayments);
            pnlListCard.Controls.Add(pnlHistoryTitle);
            pnlListCard.Controls.Add(dgvInvoices);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 30;
            lblListTitle.Text = "Hóa đơn cần xử lý";

            dgvInvoices.Dock = DockStyle.Top;
            dgvInvoices.Height = 250;
            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;

            pnlHistoryTitle.Dock = DockStyle.Top;
            pnlHistoryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            pnlHistoryTitle.ForeColor = Color.FromArgb(30, 41, 59);
            pnlHistoryTitle.Height = 36;
            pnlHistoryTitle.Padding = new Padding(0, 10, 0, 0);
            pnlHistoryTitle.Text = "Lịch sử biên lai thu tiền";

            dgvPayments.Dock = DockStyle.Fill;

            pnlPayCard.AutoScroll = true;
            pnlPayCard.Controls.Add(btnConfirmPay);
            pnlPayCard.Controls.Add(txtNote);
            pnlPayCard.Controls.Add(lblNote);
            pnlPayCard.Controls.Add(txtReference);
            pnlPayCard.Controls.Add(lblRef);
            pnlPayCard.Controls.Add(lblChange);
            pnlPayCard.Controls.Add(nudTendered);
            pnlPayCard.Controls.Add(lblTendered);
            pnlPayCard.Controls.Add(txtAmountDue);
            pnlPayCard.Controls.Add(lblAmountDue);
            pnlPayCard.Controls.Add(cboMethod);
            pnlPayCard.Controls.Add(lblMethod);
            pnlPayCard.Controls.Add(lblInvoiceInfo);
            pnlPayCard.Controls.Add(lblPayTitle);
            pnlPayCard.Dock = DockStyle.Fill;
            pnlPayCard.Padding = new Padding(18);

            lblPayTitle.AutoSize = true;
            lblPayTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPayTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblPayTitle.Location = new Point(18, 16);
            lblPayTitle.Text = "Thông tin thu tiền";

            lblInvoiceInfo.AutoSize = false;
            lblInvoiceInfo.BackColor = Color.FromArgb(241, 245, 249);
            lblInvoiceInfo.Font = new Font("Segoe UI", 9.5F);
            lblInvoiceInfo.Location = new Point(18, 50);
            lblInvoiceInfo.Padding = new Padding(10, 8, 10, 8);
            lblInvoiceInfo.Size = new Size(330, 56);
            lblInvoiceInfo.Text = "Chọn một hóa đơn bên trái để thanh toán";

            lblMethod.AutoSize = true;
            lblMethod.Location = new Point(18, 120);
            lblMethod.Text = "Phương thức thanh toán";
            cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ (POS)" });
            cboMethod.Location = new Point(18, 140);
            cboMethod.Size = new Size(330, 25);

            lblAmountDue.AutoSize = true;
            lblAmountDue.Location = new Point(18, 178);
            lblAmountDue.Text = "Số tiền phải thu (đ)";
            txtAmountDue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtAmountDue.Location = new Point(18, 198);
            txtAmountDue.ReadOnly = true;
            txtAmountDue.Size = new Size(330, 27);

            lblTendered.AutoSize = true;
            lblTendered.Location = new Point(18, 238);
            lblTendered.Text = "Tiền khách đưa (đ)";
            nudTendered.Increment = 10000m;
            nudTendered.Location = new Point(18, 258);
            nudTendered.Maximum = 500000000m;
            nudTendered.ThousandsSeparator = true;
            nudTendered.Size = new Size(330, 25);
            nudTendered.ValueChanged += nudTendered_ValueChanged;

            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(13, 148, 136);
            lblChange.Location = new Point(18, 292);
            lblChange.Text = "Tiền thối lại: 0 đ";

            lblRef.AutoSize = true;
            lblRef.Location = new Point(18, 326);
            lblRef.Text = "Mã giao dịch / Tham chiếu";
            txtReference.Location = new Point(18, 346);
            txtReference.Size = new Size(330, 25);

            lblNote.AutoSize = true;
            lblNote.Location = new Point(18, 382);
            lblNote.Text = "Ghi chú";
            txtNote.Location = new Point(18, 402);
            txtNote.Size = new Size(330, 25);

            btnConfirmPay.Location = new Point(18, 448);
            btnConfirmPay.Size = new Size(330, 38);
            btnConfirmPay.Text = "Xác nhận thanh toán";
            btnConfirmPay.Click += btnConfirmPay_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmPayment";
            Text = "Quản lý thanh toán";
            Load += frmPayment_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            pnlPayCard.ResumeLayout(false);
            pnlPayCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTendered).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private RadioButton rdoAll = null!;
        private RadioButton rdoUnpaid = null!;
        private RadioButton rdoPaid = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvInvoices = null!;
        private Label pnlHistoryTitle = null!;
        private DataGridView dgvPayments = null!;
        private Panel pnlPayCard = null!;
        private Label lblPayTitle = null!;
        private Label lblInvoiceInfo = null!;
        private Label lblMethod = null!;
        private ComboBox cboMethod = null!;
        private Label lblAmountDue = null!;
        private TextBox txtAmountDue = null!;
        private Label lblTendered = null!;
        private NumericUpDown nudTendered = null!;
        private Label lblChange = null!;
        private Label lblRef = null!;
        private TextBox txtReference = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private Button btnConfirmPay = null!;
    }
}

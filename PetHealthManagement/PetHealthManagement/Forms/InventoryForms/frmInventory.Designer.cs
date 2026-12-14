namespace PetHealthManagement.Forms.InventoryForms
{
    partial class frmInventory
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
            txtSearch = new TextBox();
            cboStockFilter = new ComboBox();
            btnOpenImport = new Button();
            pnlBody = new Panel();
            tlpKpi = new TableLayoutPanel();
            pnlKpi1 = new Panel();
            pnlKpi2 = new Panel();
            pnlKpi3 = new Panel();
            pnlKpi4 = new Panel();
            pnlGridCard = new Panel();
            lblListTitle = new Label();
            dgvInventory = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpKpi.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnOpenImport);
            pnlHeader.Controls.Add(cboStockFilter);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý tồn kho";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Giám sát số lượng tồn, cảnh báo dưới định mức và thuốc sắp hết hạn";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(492, 20);
            txtSearch.PlaceholderText = "Tìm tên thuốc hoặc vị trí kệ...";
            txtSearch.Size = new Size(216, 25);
            txtSearch.TextChanged += FilterChanged;

            cboStockFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboStockFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStockFilter.Font = new Font("Segoe UI", 9.5F);
            cboStockFilter.Items.AddRange(new object[] { "Tất cả tồn kho", "Sắp hết hàng", "Cận hạn 30 ngày", "Hết hàng" });
            cboStockFilter.Location = new Point(718, 20);
            cboStockFilter.Size = new Size(156, 24);
            cboStockFilter.SelectedIndexChanged += FilterChanged;

            btnOpenImport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenImport.Location = new Point(884, 18);
            btnOpenImport.Size = new Size(124, 29);
            btnOpenImport.Text = "+ Nhập kho ngay";
            btnOpenImport.Click += btnOpenImport_Click;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(pnlGridCard);
            pnlBody.Controls.Add(tlpKpi);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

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

            pnlGridCard.Controls.Add(dgvInventory);
            pnlGridCard.Controls.Add(lblListTitle);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Chi tiết tồn kho thuốc";

            dgvInventory.Dock = DockStyle.Fill;
            dgvInventory.CellFormatting += dgvInventory_CellFormatting;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmInventory";
            Text = "Quản lý tồn kho";
            Load += frmInventory_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboStockFilter = null!;
        private Button btnOpenImport = null!;
        private Panel pnlBody = null!;
        private TableLayoutPanel tlpKpi = null!;
        private Panel pnlKpi1 = null!;
        private Panel pnlKpi2 = null!;
        private Panel pnlKpi3 = null!;
        private Panel pnlKpi4 = null!;
        private Panel pnlGridCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvInventory = null!;
    }
}

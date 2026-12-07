namespace PetHealthManagement.Forms.InventoryForms
{
    partial class frmMedicine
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
            cboCategoryFilter = new ComboBox();
            btnAddNew = new Button();
            pnlBody = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvMedicines = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblUnit = new Label();
            cboUnit = new ComboBox();
            lblImportPrice = new Label();
            nudImportPrice = new NumericUpDown();
            lblSellPrice = new Label();
            nudSellPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblMinStock = new Label();
            nudMinStock = new NumericUpDown();
            lblShelf = new Label();
            txtShelf = new TextBox();
            lblExpiry = new Label();
            dtpExpiry = new DateTimePicker();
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
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudImportPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSellPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(cboCategoryFilter);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý thuốc";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Danh sách thuốc, giá nhập/bán, định mức tồn tối thiểu và hạn sử dụng";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(510, 20);
            txtSearch.PlaceholderText = "Tìm mã hoặc tên thuốc...";
            txtSearch.Size = new Size(210, 25);
            txtSearch.TextChanged += (_, _) => BindGrid();

            cboCategoryFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoryFilter.Font = new Font("Segoe UI", 9.5F);
            cboCategoryFilter.Location = new Point(730, 20);
            cboCategoryFilter.Size = new Size(146, 24);
            cboCategoryFilter.SelectedIndexChanged += (_, _) => BindGrid();

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(886, 18);
            btnAddNew.Size = new Size(122, 29);
            btnAddNew.Text = "+ Thêm thuốc";
            btnAddNew.Click += (_, _) => PrepareNewEntry();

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

            pnlListCard.Controls.Add(dgvMedicines);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh mục thuốc hiện có";

            dgvMedicines.Dock = DockStyle.Fill;
            dgvMedicines.SelectionChanged += dgvMedicines_SelectionChanged;

            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(dtpExpiry);
            pnlFormCard.Controls.Add(lblExpiry);
            pnlFormCard.Controls.Add(txtShelf);
            pnlFormCard.Controls.Add(lblShelf);
            pnlFormCard.Controls.Add(nudMinStock);
            pnlFormCard.Controls.Add(lblMinStock);
            pnlFormCard.Controls.Add(nudStock);
            pnlFormCard.Controls.Add(lblStock);
            pnlFormCard.Controls.Add(nudSellPrice);
            pnlFormCard.Controls.Add(lblSellPrice);
            pnlFormCard.Controls.Add(nudImportPrice);
            pnlFormCard.Controls.Add(lblImportPrice);
            pnlFormCard.Controls.Add(cboUnit);
            pnlFormCard.Controls.Add(lblUnit);
            pnlFormCard.Controls.Add(cboCategory);
            pnlFormCard.Controls.Add(lblCategory);
            pnlFormCard.Controls.Add(txtName);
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
            lblFormTitle.Text = "Thông tin chi tiết thuốc";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 52);
            lblId.Text = "Mã thuốc";
            txtId.Location = new Point(18, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(110, 25);

            lblName.AutoSize = true;
            lblName.Location = new Point(138, 52);
            lblName.Text = "Tên thuốc *";
            txtName.Location = new Point(138, 72);
            txtName.Size = new Size(216, 25);

            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(18, 108);
            lblCategory.Text = "Danh mục thuốc";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(18, 128);
            cboCategory.Size = new Size(210, 25);

            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(238, 108);
            lblUnit.Text = "Đơn vị tính";
            cboUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnit.Items.AddRange(new object[] { "Viên", "Hộp", "Lọ", "Liều", "Gói", "Tuýp", "Chai" });
            cboUnit.Location = new Point(238, 128);
            cboUnit.Size = new Size(116, 25);

            lblImportPrice.AutoSize = true;
            lblImportPrice.Location = new Point(18, 164);
            lblImportPrice.Text = "Giá nhập (đ)";
            nudImportPrice.Increment = 1000m;
            nudImportPrice.Location = new Point(18, 184);
            nudImportPrice.Maximum = 100000000m;
            nudImportPrice.ThousandsSeparator = true;
            nudImportPrice.Size = new Size(162, 25);

            lblSellPrice.AutoSize = true;
            lblSellPrice.Location = new Point(192, 164);
            lblSellPrice.Text = "Giá bán (đ)";
            nudSellPrice.Increment = 1000m;
            nudSellPrice.Location = new Point(192, 184);
            nudSellPrice.Maximum = 100000000m;
            nudSellPrice.ThousandsSeparator = true;
            nudSellPrice.Size = new Size(162, 25);

            lblStock.AutoSize = true;
            lblStock.Location = new Point(18, 220);
            lblStock.Text = "Tồn hiện tại";
            nudStock.Location = new Point(18, 240);
            nudStock.Maximum = 100000m;
            nudStock.Size = new Size(162, 25);

            lblMinStock.AutoSize = true;
            lblMinStock.Location = new Point(192, 220);
            lblMinStock.Text = "Tồn tối thiểu";
            nudMinStock.Location = new Point(192, 240);
            nudMinStock.Maximum = 10000m;
            nudMinStock.Size = new Size(162, 25);
            nudMinStock.Value = 10;

            lblShelf.AutoSize = true;
            lblShelf.Location = new Point(18, 276);
            lblShelf.Text = "Vị trí kệ / Tủ";
            txtShelf.Location = new Point(18, 296);
            txtShelf.Size = new Size(162, 25);

            lblExpiry.AutoSize = true;
            lblExpiry.Location = new Point(192, 276);
            lblExpiry.Text = "Hạn sử dụng";
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Location = new Point(192, 296);
            dtpExpiry.Size = new Size(162, 25);

            btnSave.Location = new Point(18, 344);
            btnSave.Size = new Size(164, 34);
            btnSave.Text = "Lưu thông tin thuốc";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(194, 344);
            btnDelete.Size = new Size(160, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmMedicine";
            Text = "Quản lý thuốc";
            Load += frmMedicine_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudImportPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSellPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboCategoryFilter = null!;
        private Button btnAddNew = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvMedicines = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblUnit = null!;
        private ComboBox cboUnit = null!;
        private Label lblImportPrice = null!;
        private NumericUpDown nudImportPrice = null!;
        private Label lblSellPrice = null!;
        private NumericUpDown nudSellPrice = null!;
        private Label lblStock = null!;
        private NumericUpDown nudStock = null!;
        private Label lblMinStock = null!;
        private NumericUpDown nudMinStock = null!;
        private Label lblShelf = null!;
        private TextBox txtShelf = null!;
        private Label lblExpiry = null!;
        private DateTimePicker dtpExpiry = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private ErrorProvider errProvider = null!;
    }
}

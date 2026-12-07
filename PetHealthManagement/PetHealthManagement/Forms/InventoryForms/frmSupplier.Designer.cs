namespace PetHealthManagement.Forms.InventoryForms
{
    partial class frmSupplier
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
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvSuppliers = new DataGridView();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblContact = new Label();
            txtContact = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            chkIsActive = new CheckBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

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
            lblTitle.Text = "Quản lý nhà cung cấp";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Thông tin đối tác cung cấp thuốc, vaccine và vật tư thú y";

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(620, 20);
            txtSearch.PlaceholderText = "Tìm tên NCC, người liên hệ, SĐT...";
            txtSearch.Size = new Size(256, 25);
            txtSearch.TextChanged += (_, _) => BindGrid();

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(886, 18);
            btnAddNew.Size = new Size(122, 29);
            btnAddNew.Text = "+ Thêm NCC";
            btnAddNew.Click += (_, _) => PrepareNewEntry();

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(splitMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.SplitterDistance = 610;
            splitMain.SplitterWidth = 12;
            splitMain.Panel1.Controls.Add(pnlListCard);
            splitMain.Panel2.Controls.Add(pnlFormCard);

            pnlListCard.Controls.Add(dgvSuppliers);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh sách nhà cung cấp";

            dgvSuppliers.Dock = DockStyle.Fill;
            dgvSuppliers.SelectionChanged += dgvSuppliers_SelectionChanged;

            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(chkIsActive);
            pnlFormCard.Controls.Add(txtAddress);
            pnlFormCard.Controls.Add(lblAddress);
            pnlFormCard.Controls.Add(txtEmail);
            pnlFormCard.Controls.Add(lblEmail);
            pnlFormCard.Controls.Add(txtPhone);
            pnlFormCard.Controls.Add(lblPhone);
            pnlFormCard.Controls.Add(txtContact);
            pnlFormCard.Controls.Add(lblContact);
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
            lblFormTitle.Text = "Thông tin nhà cung cấp";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 52);
            lblId.Text = "Mã NCC";
            txtId.Location = new Point(18, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(330, 25);

            lblName.AutoSize = true;
            lblName.Location = new Point(18, 108);
            lblName.Text = "Tên nhà cung cấp *";
            txtName.Location = new Point(18, 128);
            txtName.Size = new Size(330, 25);

            lblContact.AutoSize = true;
            lblContact.Location = new Point(18, 164);
            lblContact.Text = "Người liên hệ";
            txtContact.Location = new Point(18, 184);
            txtContact.Size = new Size(162, 25);

            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(190, 164);
            lblPhone.Text = "Số điện thoại *";
            txtPhone.Location = new Point(190, 184);
            txtPhone.Size = new Size(158, 25);

            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(18, 220);
            lblEmail.Text = "Email";
            txtEmail.Location = new Point(18, 240);
            txtEmail.Size = new Size(330, 25);

            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(18, 276);
            lblAddress.Text = "Địa chỉ";
            txtAddress.Location = new Point(18, 296);
            txtAddress.Size = new Size(330, 25);

            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.Location = new Point(18, 336);
            chkIsActive.Text = "Đang hợp tác cung ứng";

            btnSave.Location = new Point(18, 378);
            btnSave.Size = new Size(160, 34);
            btnSave.Text = "Lưu nhà cung cấp";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(190, 378);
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
            Name = "frmSupplier";
            Text = "Quản lý nhà cung cấp";
            Load += frmSupplier_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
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
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvSuppliers = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblContact = null!;
        private TextBox txtContact = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private CheckBox chkIsActive = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private ErrorProvider errProvider = null!;
    }
}

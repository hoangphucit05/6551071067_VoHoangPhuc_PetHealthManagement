namespace PetHealthManagement.Forms.MedicalForms
{
    partial class frmAppointment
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
            cboStatusFilter = new ComboBox();
            btnAddNew = new Button();
            pnlBody = new Panel();
            splitMain = new SplitContainer();
            pnlListCard = new Panel();
            lblListTitle = new Label();
            dgvAppointments = new DataGridView();
            pnlCalendarWrap = new Panel();
            calAppointments = new MonthCalendar();
            chkFilterByDate = new CheckBox();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblPet = new Label();
            cboPet = new ComboBox();
            lblDoctor = new Label();
            cboDoctor = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblTime = new Label();
            dtpTime = new DateTimePicker();
            lblService = new Label();
            cboService = new ComboBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblNote = new Label();
            txtNote = new TextBox();
            btnSave = new Button();
            btnDelete = new Button();
            btnStartExam = new Button();
            errProvider = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            pnlCalendarWrap.SuspendLayout();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(cboStatusFilter);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Quản lý lịch hẹn";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Đặt lịch khám, phân công bác sĩ và điều phối tiếp nhận bệnh nhân";

            cboStatusFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Font = new Font("Segoe UI", 9.5F);
            cboStatusFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ khám", "Đang khám", "Hoàn thành", "Đã hủy" });
            cboStatusFilter.Location = new Point(734, 20);
            cboStatusFilter.Size = new Size(144, 24);
            cboStatusFilter.SelectedIndexChanged += (_, _) => BindGrid();

            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(888, 18);
            btnAddNew.Size = new Size(120, 29);
            btnAddNew.Text = "+ Đặt lịch mới";
            btnAddNew.Click += (_, _) => PrepareNewEntry();

            // pnlBody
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

            // pnlListCard
            pnlListCard.Controls.Add(dgvAppointments);
            pnlListCard.Controls.Add(lblListTitle);
            pnlListCard.Controls.Add(pnlCalendarWrap);
            pnlListCard.Dock = DockStyle.Fill;
            pnlListCard.Padding = new Padding(16);

            pnlCalendarWrap.Dock = DockStyle.Top;
            pnlCalendarWrap.Height = 180;
            pnlCalendarWrap.Controls.Add(chkFilterByDate);
            pnlCalendarWrap.Controls.Add(calAppointments);

            calAppointments.Location = new Point(0, 0);
            calAppointments.MaxSelectionCount = 1;
            calAppointments.DateChanged += (_, _) => BindGrid();

            chkFilterByDate.AutoSize = true;
            chkFilterByDate.Location = new Point(250, 12);
            chkFilterByDate.Text = "Chỉ hiển thị lịch hẹn theo ngày đã chọn";
            chkFilterByDate.CheckedChanged += (_, _) => BindGrid();

            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblListTitle.Height = 32;
            lblListTitle.Text = "Danh sách lịch hẹn";

            dgvAppointments.Dock = DockStyle.Fill;
            dgvAppointments.SelectionChanged += dgvAppointments_SelectionChanged;

            // pnlFormCard
            pnlFormCard.AutoScroll = true;
            pnlFormCard.Controls.Add(btnStartExam);
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(txtNote);
            pnlFormCard.Controls.Add(lblNote);
            pnlFormCard.Controls.Add(cboStatus);
            pnlFormCard.Controls.Add(lblStatus);
            pnlFormCard.Controls.Add(cboService);
            pnlFormCard.Controls.Add(lblService);
            pnlFormCard.Controls.Add(dtpTime);
            pnlFormCard.Controls.Add(lblTime);
            pnlFormCard.Controls.Add(dtpDate);
            pnlFormCard.Controls.Add(lblDate);
            pnlFormCard.Controls.Add(cboDoctor);
            pnlFormCard.Controls.Add(lblDoctor);
            pnlFormCard.Controls.Add(cboPet);
            pnlFormCard.Controls.Add(lblPet);
            pnlFormCard.Controls.Add(txtId);
            pnlFormCard.Controls.Add(lblId);
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.Padding = new Padding(18);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblFormTitle.Location = new Point(18, 16);
            lblFormTitle.Text = "Thông tin lịch hẹn";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 52);
            lblId.Text = "Mã lịch hẹn";
            txtId.Location = new Point(18, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(336, 25);

            lblPet.AutoSize = true;
            lblPet.Location = new Point(18, 108);
            lblPet.Text = "Thú cưng *";
            cboPet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPet.Location = new Point(18, 128);
            cboPet.Size = new Size(336, 25);

            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(18, 164);
            lblDoctor.Text = "Bác sĩ phụ trách *";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Location = new Point(18, 184);
            cboDoctor.Size = new Size(336, 25);

            lblDate.AutoSize = true;
            lblDate.Location = new Point(18, 220);
            lblDate.Text = "Ngày hẹn";
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(18, 240);
            dtpDate.Size = new Size(164, 25);

            lblTime.AutoSize = true;
            lblTime.Location = new Point(194, 220);
            lblTime.Text = "Giờ hẹn";
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.ShowUpDown = true;
            dtpTime.Location = new Point(194, 240);
            dtpTime.Size = new Size(160, 25);

            lblService.AutoSize = true;
            lblService.Location = new Point(18, 276);
            lblService.Text = "Dịch vụ dự kiến";
            cboService.DropDownStyle = ComboBoxStyle.DropDownList;
            cboService.Items.AddRange(new object[] { "Khám tổng quát", "Khám da liễu", "Tiêm phòng", "Siêu âm tổng quát", "Tái khám" });
            cboService.Location = new Point(18, 296);
            cboService.Size = new Size(164, 25);

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(194, 276);
            lblStatus.Text = "Trạng thái";
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Chờ khám", "Đang khám", "Hoàn thành", "Đã hủy" });
            cboStatus.Location = new Point(194, 296);
            cboStatus.Size = new Size(160, 25);

            lblNote.AutoSize = true;
            lblNote.Location = new Point(18, 332);
            lblNote.Text = "Ghi chú tiếp nhận";
            txtNote.Location = new Point(18, 352);
            txtNote.Multiline = true;
            txtNote.Size = new Size(336, 64);

            btnSave.Location = new Point(18, 434);
            btnSave.Size = new Size(124, 34);
            btnSave.Text = "Lưu lịch hẹn";
            btnSave.Click += btnSave_Click;

            btnDelete.Location = new Point(150, 434);
            btnDelete.Size = new Size(80, 34);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            btnStartExam.Location = new Point(238, 434);
            btnStartExam.Size = new Size(116, 34);
            btnStartExam.Text = "Tiếp nhận khám →";
            btnStartExam.Click += btnStartExam_Click;

            errProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmAppointment";
            Text = "Quản lý lịch hẹn";
            Load += frmAppointment_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlListCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            pnlCalendarWrap.ResumeLayout(false);
            pnlCalendarWrap.PerformLayout();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errProvider).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private ComboBox cboStatusFilter = null!;
        private Button btnAddNew = null!;
        private Panel pnlBody = null!;
        private SplitContainer splitMain = null!;
        private Panel pnlListCard = null!;
        private Panel pnlCalendarWrap = null!;
        private MonthCalendar calAppointments = null!;
        private CheckBox chkFilterByDate = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvAppointments = null!;
        private Panel pnlFormCard = null!;
        private Label lblFormTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblPet = null!;
        private ComboBox cboPet = null!;
        private Label lblDoctor = null!;
        private ComboBox cboDoctor = null!;
        private Label lblDate = null!;
        private DateTimePicker dtpDate = null!;
        private Label lblTime = null!;
        private DateTimePicker dtpTime = null!;
        private Label lblService = null!;
        private ComboBox cboService = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private Button btnStartExam = null!;
        private ErrorProvider errProvider = null!;
    }
}

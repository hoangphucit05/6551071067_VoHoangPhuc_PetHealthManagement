namespace PetHealthManagement.Forms.SystemForms
{
    partial class frmDashboard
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
            cboPeriod = new ComboBox();
            btnRefresh = new Button();
            pnlBody = new Panel();
            tlpMain = new TableLayoutPanel();
            tlpKpi = new TableLayoutPanel();
            pnlKpi1 = new Panel();
            pnlKpi2 = new Panel();
            pnlKpi3 = new Panel();
            pnlKpi4 = new Panel();
            tlpMiddle = new TableLayoutPanel();
            pnlChartCard = new Panel();
            lblChartTitle = new Label();
            pnlBarChart = new Panel();
            pnlScheduleCard = new Panel();
            lblScheduleTitle = new Label();
            dgvAppointments = new DataGridView();
            tlpBottom = new TableLayoutPanel();
            pnlTreatmentCard = new Panel();
            lblTreatmentTitle = new Label();
            pnlGauge = new Panel();
            pnlLowStockCard = new Panel();
            lblLowStockTitle = new Label();
            pnlLowStockList = new Panel();
            pnlRecentCard = new Panel();
            lblRecentTitle = new Label();
            dgvRecentPatients = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpMain.SuspendLayout();
            tlpKpi.SuspendLayout();
            tlpMiddle.SuspendLayout();
            pnlChartCard.SuspendLayout();
            pnlScheduleCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            tlpBottom.SuspendLayout();
            pnlTreatmentCard.SuspendLayout();
            pnlLowStockCard.SuspendLayout();
            pnlRecentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentPatients).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(cboPeriod);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1030, 68);
            pnlHeader.TabIndex = 0;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(218, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Tổng quan phòng khám";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(412, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Theo dõi nhanh lượng thú cưng, lịch hẹn, tiêm phòng và tồn kho thuốc";

            // cboPeriod
            cboPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriod.Font = new Font("Segoe UI", 9.5F);
            cboPeriod.FormattingEnabled = true;
            cboPeriod.Items.AddRange(new object[] { "Hôm nay", "Tuần này", "Tháng này" });
            cboPeriod.Location = new Point(772, 20);
            cboPeriod.Name = "cboPeriod";
            cboPeriod.Size = new Size(132, 24);
            cboPeriod.TabIndex = 2;
            cboPeriod.SelectedIndexChanged += cboPeriod_SelectedIndexChanged;

            // btnRefresh
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(914, 18);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Làm mới";
            btnRefresh.Click += btnRefresh_Click;

            // pnlBody
            pnlBody.AutoScroll = true;
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(tlpMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(18);
            pnlBody.Size = new Size(1030, 640);
            pnlBody.TabIndex = 1;

            // tlpMain
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpKpi, 0, 0);
            tlpMain.Controls.Add(tlpMiddle, 0, 1);
            tlpMain.Controls.Add(tlpBottom, 0, 2);
            tlpMain.Dock = DockStyle.Top;
            tlpMain.Location = new Point(18, 18);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 248F));
            tlpMain.Size = new Size(994, 674);
            tlpMain.TabIndex = 0;

            // tlpKpi
            tlpKpi.ColumnCount = 4;
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.Controls.Add(pnlKpi1, 0, 0);
            tlpKpi.Controls.Add(pnlKpi2, 1, 0);
            tlpKpi.Controls.Add(pnlKpi3, 2, 0);
            tlpKpi.Controls.Add(pnlKpi4, 3, 0);
            tlpKpi.Dock = DockStyle.Fill;
            tlpKpi.Margin = new Padding(0, 0, 0, 12);
            tlpKpi.Name = "tlpKpi";
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlKpi1.Dock = DockStyle.Fill;
            pnlKpi1.Margin = new Padding(0, 0, 10, 0);
            pnlKpi1.Name = "pnlKpi1";

            pnlKpi2.Dock = DockStyle.Fill;
            pnlKpi2.Margin = new Padding(4, 0, 8, 0);
            pnlKpi2.Name = "pnlKpi2";

            pnlKpi3.Dock = DockStyle.Fill;
            pnlKpi3.Margin = new Padding(6, 0, 6, 0);
            pnlKpi3.Name = "pnlKpi3";

            pnlKpi4.Dock = DockStyle.Fill;
            pnlKpi4.Margin = new Padding(10, 0, 0, 0);
            pnlKpi4.Name = "pnlKpi4";

            // tlpMiddle
            tlpMiddle.ColumnCount = 2;
            tlpMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tlpMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlpMiddle.Controls.Add(pnlChartCard, 0, 0);
            tlpMiddle.Controls.Add(pnlScheduleCard, 1, 0);
            tlpMiddle.Dock = DockStyle.Fill;
            tlpMiddle.Margin = new Padding(0, 0, 0, 12);
            tlpMiddle.Name = "tlpMiddle";
            tlpMiddle.RowCount = 1;
            tlpMiddle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // pnlChartCard
            pnlChartCard.Controls.Add(pnlBarChart);
            pnlChartCard.Controls.Add(lblChartTitle);
            pnlChartCard.Dock = DockStyle.Fill;
            pnlChartCard.Margin = new Padding(0, 0, 10, 0);
            pnlChartCard.Name = "pnlChartCard";
            pnlChartCard.Padding = new Padding(16);

            lblChartTitle.Dock = DockStyle.Top;
            lblChartTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblChartTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblChartTitle.Height = 30;
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Text = "Thống kê lượt khám theo tháng";

            pnlBarChart.Dock = DockStyle.Fill;
            pnlBarChart.Name = "pnlBarChart";
            pnlBarChart.Paint += pnlBarChart_Paint;
            pnlBarChart.Resize += (_, _) => pnlBarChart.Invalidate();

            // pnlScheduleCard
            pnlScheduleCard.Controls.Add(dgvAppointments);
            pnlScheduleCard.Controls.Add(lblScheduleTitle);
            pnlScheduleCard.Dock = DockStyle.Fill;
            pnlScheduleCard.Margin = new Padding(6, 0, 0, 0);
            pnlScheduleCard.Name = "pnlScheduleCard";
            pnlScheduleCard.Padding = new Padding(16);

            lblScheduleTitle.Dock = DockStyle.Top;
            lblScheduleTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblScheduleTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblScheduleTitle.Height = 30;
            lblScheduleTitle.Name = "lblScheduleTitle";
            lblScheduleTitle.Text = "Lịch hẹn hôm nay";

            dgvAppointments.Dock = DockStyle.Fill;
            dgvAppointments.Name = "dgvAppointments";

            // tlpBottom
            tlpBottom.ColumnCount = 3;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpBottom.Controls.Add(pnlTreatmentCard, 0, 0);
            tlpBottom.Controls.Add(pnlLowStockCard, 1, 0);
            tlpBottom.Controls.Add(pnlRecentCard, 2, 0);
            tlpBottom.Dock = DockStyle.Fill;
            tlpBottom.Margin = new Padding(0);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // pnlTreatmentCard
            pnlTreatmentCard.Controls.Add(pnlGauge);
            pnlTreatmentCard.Controls.Add(lblTreatmentTitle);
            pnlTreatmentCard.Dock = DockStyle.Fill;
            pnlTreatmentCard.Margin = new Padding(0, 0, 10, 0);
            pnlTreatmentCard.Name = "pnlTreatmentCard";
            pnlTreatmentCard.Padding = new Padding(16);

            lblTreatmentTitle.Dock = DockStyle.Top;
            lblTreatmentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTreatmentTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTreatmentTitle.Height = 28;
            lblTreatmentTitle.Name = "lblTreatmentTitle";
            lblTreatmentTitle.Text = "Tiến độ điều trị hôm nay";

            pnlGauge.Dock = DockStyle.Fill;
            pnlGauge.Name = "pnlGauge";
            pnlGauge.Paint += pnlGauge_Paint;
            pnlGauge.Resize += (_, _) => pnlGauge.Invalidate();

            // pnlLowStockCard
            pnlLowStockCard.Controls.Add(pnlLowStockList);
            pnlLowStockCard.Controls.Add(lblLowStockTitle);
            pnlLowStockCard.Dock = DockStyle.Fill;
            pnlLowStockCard.Margin = new Padding(4, 0, 6, 0);
            pnlLowStockCard.Name = "pnlLowStockCard";
            pnlLowStockCard.Padding = new Padding(16);

            lblLowStockTitle.Dock = DockStyle.Top;
            lblLowStockTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLowStockTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblLowStockTitle.Height = 28;
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Text = "Cảnh báo thuốc sắp hết";

            pnlLowStockList.Dock = DockStyle.Fill;
            pnlLowStockList.Name = "pnlLowStockList";

            // pnlRecentCard
            pnlRecentCard.Controls.Add(dgvRecentPatients);
            pnlRecentCard.Controls.Add(lblRecentTitle);
            pnlRecentCard.Dock = DockStyle.Fill;
            pnlRecentCard.Margin = new Padding(8, 0, 0, 0);
            pnlRecentCard.Name = "pnlRecentCard";
            pnlRecentCard.Padding = new Padding(16);

            lblRecentTitle.Dock = DockStyle.Top;
            lblRecentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblRecentTitle.Height = 28;
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Text = "Tiếp nhận gần đây";

            dgvRecentPatients.Dock = DockStyle.Fill;
            dgvRecentPatients.Name = "dgvRecentPatients";

            // frmDashboard
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmDashboard";
            Text = "Tổng quan phòng khám";
            Load += frmDashboard_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            tlpMiddle.ResumeLayout(false);
            pnlChartCard.ResumeLayout(false);
            pnlScheduleCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            tlpBottom.ResumeLayout(false);
            pnlTreatmentCard.ResumeLayout(false);
            pnlLowStockCard.ResumeLayout(false);
            pnlRecentCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentPatients).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private ComboBox cboPeriod = null!;
        private Button btnRefresh = null!;
        private Panel pnlBody = null!;
        private TableLayoutPanel tlpMain = null!;
        private TableLayoutPanel tlpKpi = null!;
        private Panel pnlKpi1 = null!;
        private Panel pnlKpi2 = null!;
        private Panel pnlKpi3 = null!;
        private Panel pnlKpi4 = null!;
        private TableLayoutPanel tlpMiddle = null!;
        private Panel pnlChartCard = null!;
        private Label lblChartTitle = null!;
        private Panel pnlBarChart = null!;
        private Panel pnlScheduleCard = null!;
        private Label lblScheduleTitle = null!;
        private DataGridView dgvAppointments = null!;
        private TableLayoutPanel tlpBottom = null!;
        private Panel pnlTreatmentCard = null!;
        private Label lblTreatmentTitle = null!;
        private Panel pnlGauge = null!;
        private Panel pnlLowStockCard = null!;
        private Label lblLowStockTitle = null!;
        private Panel pnlLowStockList = null!;
        private Panel pnlRecentCard = null!;
        private Label lblRecentTitle = null!;
        private DataGridView dgvRecentPatients = null!;
    }
}

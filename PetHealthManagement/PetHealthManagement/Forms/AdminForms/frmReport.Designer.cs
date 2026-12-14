namespace PetHealthManagement.Forms.AdminForms
{
    partial class frmReport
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
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnRefresh = new Button();
            btnExportCsv = new Button();
            pnlBody = new Panel();
            pnlTabsCard = new Panel();
            tabReports = new TabControl();
            tabRevenue = new TabPage();
            tlpRevenueCharts = new TableLayoutPanel();
            pnlBarCard = new Panel();
            lblBarTitle = new Label();
            pnlBarChart = new Panel();
            pnlDonutCard = new Panel();
            lblDonutTitle = new Label();
            pnlDonutChart = new Panel();
            dgvRevenue = new DataGridView();
            tabMedical = new TabPage();
            dgvMedicalStats = new DataGridView();
            tabInventory = new TabPage();
            dgvInventoryReport = new DataGridView();
            saveFileDialog = new SaveFileDialog();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlTabsCard.SuspendLayout();
            tabReports.SuspendLayout();
            tabRevenue.SuspendLayout();
            tlpRevenueCharts.SuspendLayout();
            pnlBarCard.SuspendLayout();
            pnlDonutCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).BeginInit();
            tabMedical.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicalStats).BeginInit();
            tabInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventoryReport).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnExportCsv);
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(dtpTo);
            pnlHeader.Controls.Add(dtpFrom);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1030, 68);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(22, 10);
            lblTitle.Text = "Báo cáo và thống kê";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 40);
            lblSubtitle.Text = "Phân tích doanh thu, hiệu suất khám bệnh và giá trị tồn kho";

            dtpFrom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(536, 20);
            dtpFrom.Size = new Size(110, 25);

            dtpTo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(654, 20);
            dtpTo.Size = new Size(110, 25);

            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(774, 18);
            btnRefresh.Size = new Size(104, 29);
            btnRefresh.Text = "Cập nhật";
            btnRefresh.Click += btnRefresh_Click;

            btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportCsv.Location = new Point(888, 18);
            btnExportCsv.Size = new Size(120, 29);
            btnExportCsv.Text = "Xuất CSV";
            btnExportCsv.Click += btnExportCsv_Click;

            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.Controls.Add(pnlTabsCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(18);

            pnlTabsCard.Controls.Add(tabReports);
            pnlTabsCard.Dock = DockStyle.Fill;
            pnlTabsCard.Padding = new Padding(14);

            tabReports.Controls.Add(tabRevenue);
            tabReports.Controls.Add(tabMedical);
            tabReports.Controls.Add(tabInventory);
            tabReports.Dock = DockStyle.Fill;
            tabReports.Font = new Font("Segoe UI", 9.5F);

            // tabRevenue
            tabRevenue.BackColor = Color.White;
            tabRevenue.Controls.Add(dgvRevenue);
            tabRevenue.Controls.Add(tlpRevenueCharts);
            tabRevenue.Padding = new Padding(10);
            tabRevenue.Text = "Doanh thu & Tài chính";

            tlpRevenueCharts.ColumnCount = 2;
            tlpRevenueCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpRevenueCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpRevenueCharts.Controls.Add(pnlBarCard, 0, 0);
            tlpRevenueCharts.Controls.Add(pnlDonutCard, 1, 0);
            tlpRevenueCharts.Dock = DockStyle.Top;
            tlpRevenueCharts.Height = 270;
            tlpRevenueCharts.Padding = new Padding(0, 0, 0, 10);
            tlpRevenueCharts.RowCount = 1;
            tlpRevenueCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlBarCard.Controls.Add(pnlBarChart);
            pnlBarCard.Controls.Add(lblBarTitle);
            pnlBarCard.Dock = DockStyle.Fill;
            pnlBarCard.Margin = new Padding(0, 0, 10, 0);
            pnlBarCard.Padding = new Padding(12);

            lblBarTitle.Dock = DockStyle.Top;
            lblBarTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblBarTitle.Height = 26;
            lblBarTitle.Text = "Doanh thu theo tháng (triệu đồng)";

            pnlBarChart.Dock = DockStyle.Fill;
            pnlBarChart.Paint += pnlBarChart_Paint;
            pnlBarChart.Resize += pnlBarChart_Resize;

            pnlDonutCard.Controls.Add(pnlDonutChart);
            pnlDonutCard.Controls.Add(lblDonutTitle);
            pnlDonutCard.Dock = DockStyle.Fill;
            pnlDonutCard.Padding = new Padding(12);

            lblDonutTitle.Dock = DockStyle.Top;
            lblDonutTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDonutTitle.Height = 26;
            lblDonutTitle.Text = "Cơ cấu doanh thu (Dịch vụ / Thuốc)";

            pnlDonutChart.Dock = DockStyle.Fill;
            pnlDonutChart.Paint += pnlDonutChart_Paint;
            pnlDonutChart.Resize += pnlDonutChart_Resize;

            dgvRevenue.Dock = DockStyle.Fill;

            // tabMedical
            tabMedical.BackColor = Color.White;
            tabMedical.Controls.Add(dgvMedicalStats);
            tabMedical.Padding = new Padding(10);
            tabMedical.Text = "Thống kê khám & Bác sĩ";
            dgvMedicalStats.Dock = DockStyle.Fill;

            // tabInventory
            tabInventory.BackColor = Color.White;
            tabInventory.Controls.Add(dgvInventoryReport);
            tabInventory.Padding = new Padding(10);
            tabInventory.Text = "Báo cáo giá trị tồn kho";
            dgvInventoryReport.Dock = DockStyle.Fill;

            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.DefaultExt = "csv";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1030, 708);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "frmReport";
            Text = "Báo cáo và thống kê";
            Load += frmReport_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlTabsCard.ResumeLayout(false);
            tabReports.ResumeLayout(false);
            tabRevenue.ResumeLayout(false);
            tlpRevenueCharts.ResumeLayout(false);
            pnlBarCard.ResumeLayout(false);
            pnlDonutCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).EndInit();
            tabMedical.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMedicalStats).EndInit();
            tabInventory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventoryReport).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private Button btnRefresh = null!;
        private Button btnExportCsv = null!;
        private Panel pnlBody = null!;
        private Panel pnlTabsCard = null!;
        private TabControl tabReports = null!;
        private TabPage tabRevenue = null!;
        private TableLayoutPanel tlpRevenueCharts = null!;
        private Panel pnlBarCard = null!;
        private Label lblBarTitle = null!;
        private Panel pnlBarChart = null!;
        private Panel pnlDonutCard = null!;
        private Label lblDonutTitle = null!;
        private Panel pnlDonutChart = null!;
        private DataGridView dgvRevenue = null!;
        private TabPage tabMedical = null!;
        private DataGridView dgvMedicalStats = null!;
        private TabPage tabInventory = null!;
        private DataGridView dgvInventoryReport = null!;
        private SaveFileDialog saveFileDialog = null!;
    }
}

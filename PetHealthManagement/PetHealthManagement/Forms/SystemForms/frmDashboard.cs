using System.Drawing.Drawing2D;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.SystemForms
{
    public partial class frmDashboard : Form
    {
        private readonly int[] _monthlyVisits = { 65, 98, 76, 52, 118, 104, 152, 112, 136, 74, 108, 164 };
        private int _completedTreatments = 22;
        private int _totalTreatments = 32;

        public frmDashboard()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.StylePrimaryButton(btnRefresh);

            AppTheme.ApplyCardStyle(pnlKpi1);
            AppTheme.ApplyCardStyle(pnlKpi2);
            AppTheme.ApplyCardStyle(pnlKpi3);
            AppTheme.ApplyCardStyle(pnlKpi4);
            AppTheme.ApplyCardStyle(pnlChartCard);
            AppTheme.ApplyCardStyle(pnlScheduleCard);
            AppTheme.ApplyCardStyle(pnlTreatmentCard);
            AppTheme.ApplyCardStyle(pnlLowStockCard);
            AppTheme.ApplyCardStyle(pnlRecentCard);

            AppTheme.StyleDataGridView(dgvAppointments);
            AppTheme.StyleDataGridView(dgvRecentPatients);
        }

        private void frmDashboard_Load(object? sender, EventArgs e)
        {
            cboPeriod.SelectedIndex = 0;
            LoadDashboardData();
        }

        private void cboPeriod_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void pnlBarChart_Resize(object? sender, EventArgs e) => pnlBarChart.Invalidate();

        private void pnlGauge_Resize(object? sender, EventArgs e) => pnlGauge.Invalidate();

        private void LoadDashboardData()
        {
            string period = cboPeriod.SelectedItem?.ToString() ?? "Hôm nay";

            (string pets, string appts, string vacc, string stock) = period switch
            {
                "Tuần này" => ("1,296", "148", "89%", "5"),
                "Tháng này" => ("1,340", "612", "91%", "7"),
                _ => ("1,284", "32", "87%", "5")
            };

            (_completedTreatments, _totalTreatments) = period switch
            {
                "Tuần này" => (124, 148),
                "Tháng này" => (540, 612),
                _ => (22, 32)
            };

            PopulateKpiCard(pnlKpi1, "Thú cưng theo dõi", pets, "+4.2% so với kỳ trước", AppTheme.Primary);
            PopulateKpiCard(pnlKpi2, $"Lịch hẹn ({period.ToLower()})", appts, "8 ca đang chờ khám", AppTheme.Info);
            PopulateKpiCard(pnlKpi3, "Tỷ lệ tiêm phòng", vacc, "Đúng lịch khuyến nghị", AppTheme.Success);
            PopulateKpiCard(pnlKpi4, "Cảnh báo tồn kho", stock, "Thuốc sắp hết / cận hạn", AppTheme.Danger);

            LoadAppointmentsGrid();
            LoadLowStockItems();
            LoadRecentPatientsGrid();

            pnlBarChart.Invalidate();
            pnlGauge.Invalidate();
        }

        private static void PopulateKpiCard(Panel card, string title, string value, string sub, Color accentColor)
        {
            card.Controls.Clear();

            var accentBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = accentColor
            };

            var lblTitle = new Label
            {
                AutoSize = true,
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(16, 16),
                Text = title
            };

            var lblValue = new Label
            {
                AutoSize = true,
                Font = AppTheme.FontKpiValue,
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(14, 42),
                Text = value
            };

            var lblSub = new Label
            {
                AutoSize = true,
                Font = AppTheme.FontSmall,
                ForeColor = accentColor,
                Location = new Point(16, 86),
                Text = sub
            };

            card.Controls.Add(lblSub);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            card.Controls.Add(accentBar);
        }

        private void LoadAppointmentsGrid()
        {
            dgvAppointments.Columns.Clear();
            dgvAppointments.Columns.Add("Time", "Giờ");
            dgvAppointments.Columns.Add("Pet", "Thú cưng");
            dgvAppointments.Columns.Add("Service", "Dịch vụ");
            dgvAppointments.Columns.Add("Status", "Trạng thái");

            dgvAppointments.Columns["Time"]!.FillWeight = 18;
            dgvAppointments.Columns["Pet"]!.FillWeight = 28;
            dgvAppointments.Columns["Service"]!.FillWeight = 32;
            dgvAppointments.Columns["Status"]!.FillWeight = 22;

            dgvAppointments.Rows.Add("08:30", "Milu (Poodle)", "Khám tổng quát", "Hoàn thành");
            dgvAppointments.Rows.Add("09:15", "Milo (Mèo Ba Tư)", "Khám da liễu", "Đang khám");
            dgvAppointments.Rows.Add("10:00", "Luna (Shih Tzu)", "Tiêm phòng 7 bệnh", "Chờ khám");
            dgvAppointments.Rows.Add("10:45", "Bông (Corgi)", "Tái khám sau phẫu thuật", "Chờ khám");
            dgvAppointments.Rows.Add("14:00", "Coco (Golden)", "Siêu âm tổng quát", "Đã đặt");
        }

        private void LoadLowStockItems()
        {
            pnlLowStockList.Controls.Clear();

            var items = new (string Name, string Detail, int Percent)[]
            {
                ("Vaccine Dại (Rabies)", "Còn 8 liều", 20),
                ("Amoxicillin 250mg", "Còn 12 hộp", 30),
                ("Thuốc mê Isoflurane", "Còn 15% định mức", 15)
            };

            int y = 8;
            foreach (var item in items)
            {
                var lblName = new Label
                {
                    AutoSize = true,
                    Font = AppTheme.FontBodyBold,
                    ForeColor = AppTheme.TextPrimary,
                    Location = new Point(0, y),
                    Text = item.Name
                };

                var lblDetail = new Label
                {
                    AutoSize = true,
                    Font = AppTheme.FontSmall,
                    ForeColor = item.Percent <= 20 ? AppTheme.Danger : AppTheme.Warning,
                    Location = new Point(195, y + 1),
                    Text = item.Detail
                };

                var bar = new ProgressBar
                {
                    Location = new Point(0, y + 22),
                    Size = new Size(Math.Max(220, pnlLowStockList.Width - 8), 14),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Minimum = 0,
                    Maximum = 100,
                    Value = item.Percent
                };

                pnlLowStockList.Controls.Add(lblName);
                pnlLowStockList.Controls.Add(lblDetail);
                pnlLowStockList.Controls.Add(bar);

                y += 52;
            }
        }

        private void LoadRecentPatientsGrid()
        {
            dgvRecentPatients.Columns.Clear();
            dgvRecentPatients.Columns.Add("PetName", "Thú cưng");
            dgvRecentPatients.Columns.Add("Breed", "Giống");
            dgvRecentPatients.Columns.Add("Owner", "Chủ nuôi");

            dgvRecentPatients.Rows.Add("Charlie", "Labrador", "Nguyễn Văn An");
            dgvRecentPatients.Rows.Add("Mimi", "Mèo Anh lông ngắn", "Trần Thị Bình");
            dgvRecentPatients.Rows.Add("Lucky", "Phốc sóc", "Lê Hoàng Minh");
            dgvRecentPatients.Rows.Add("Bơ", "Corgi", "Phạm Ngọc Linh");
        }

        private void pnlBarChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 36;
            int top = 16;
            int right = pnlBarChart.Width - 16;
            int bottom = pnlBarChart.Height - 28;
            int chartWidth = right - left;
            int chartHeight = bottom - top;
            if (chartWidth <= 40 || chartHeight <= 40) return;

            int maxVal = 200;
            using var gridPen = new Pen(Color.FromArgb(235, 240, 245), 1);
            using var axisBrush = new SolidBrush(AppTheme.TextSecondary);

            for (int i = 0; i <= 4; i++)
            {
                int val = i * 50;
                int y = bottom - (int)(chartHeight * (val / (float)maxVal));
                g.DrawLine(gridPen, left, y, right, y);
                g.DrawString(val.ToString(), AppTheme.FontSmall, axisBrush, 2, y - 7);
            }

            int count = _monthlyVisits.Length;
            float slotWidth = chartWidth / (float)count;
            float barWidth = Math.Min(26f, slotWidth * 0.56f);

            using var barBgBrush = new SolidBrush(Color.FromArgb(241, 245, 249));
            using var barBrush = new SolidBrush(AppTheme.Primary);
            using var sf = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < count; i++)
            {
                float x = left + i * slotWidth + (slotWidth - barWidth) / 2f;
                g.FillRectangle(barBgBrush, x, top, barWidth, chartHeight);

                float h = chartHeight * (_monthlyVisits[i] / (float)maxVal);
                g.FillRectangle(barBrush, x, bottom - h, barWidth, h);

                g.DrawString($"T{i + 1}", AppTheme.FontSmall, axisBrush, x + barWidth / 2f, bottom + 6, sf);
            }
        }

        private void pnlGauge_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(pnlGauge.Width, pnlGauge.Height) - 34;
            if (size < 60) return;

            int x = (pnlGauge.Width - size) / 2;
            int y = 8;
            var rect = new Rectangle(x, y, size, size);

            using var trackPen = new Pen(Color.FromArgb(226, 232, 240), 14) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var activePen = new Pen(AppTheme.Primary, 14) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            g.DrawArc(trackPen, rect, 140, 260);

            float ratio = _totalTreatments > 0 ? Math.Clamp(_completedTreatments / (float)_totalTreatments, 0f, 1f) : 0f;
            float sweep = 260f * ratio;
            if (sweep > 0)
            {
                g.DrawArc(activePen, rect, 140, sweep);
            }

            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var mainBrush = new SolidBrush(AppTheme.TextPrimary);
            using var subBrush = new SolidBrush(AppTheme.TextSecondary);

            string pctText = $"{Math.Round(ratio * 100)}%";
            g.DrawString(pctText, AppTheme.FontKpiValue, mainBrush, new RectangleF(x, y + 6, size, size - 24), sf);
            g.DrawString($"{_completedTreatments}/{_totalTreatments} ca hoàn thành", AppTheme.FontSmall, subBrush,
                new RectangleF(x, y + size - 36, size, 24), sf);
        }
    }
}

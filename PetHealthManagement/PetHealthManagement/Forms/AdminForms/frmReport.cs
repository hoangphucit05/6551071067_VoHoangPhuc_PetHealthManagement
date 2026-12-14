using System.Drawing.Drawing2D;
using System.Text;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.AdminForms
{
    public partial class frmReport : Form
    {
        private readonly float[] _monthlyRevenue = { 32f, 44f, 38f, 41f, 52f, 49f, 61f, 55f, 58f, 47f, 64f, 72f };

        public frmReport()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlTabsCard);
            AppTheme.ApplyCardStyle(pnlBarCard);
            AppTheme.ApplyCardStyle(pnlDonutCard);
            AppTheme.StyleDataGridView(dgvRevenue);
            AppTheme.StyleDataGridView(dgvMedicalStats);
            AppTheme.StyleDataGridView(dgvInventoryReport);
            AppTheme.StyleSecondaryButton(btnRefresh);
            AppTheme.StylePrimaryButton(btnExportCsv);
        }

        private void frmReport_Load(object? sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
            LoadReports();
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadReports();

        private void pnlBarChart_Resize(object? sender, EventArgs e) => pnlBarChart.Invalidate();

        private void pnlDonutChart_Resize(object? sender, EventArgs e) => pnlDonutChart.Invalidate();

        private void LoadReports()
        {
            // Tab 1: Doanh thu
            dgvRevenue.Columns.Clear();
            dgvRevenue.Columns.Add("Id", "Mã HĐ");
            dgvRevenue.Columns.Add("Date", "Ngày lập");
            dgvRevenue.Columns.Add("Pet", "Thú cưng");
            dgvRevenue.Columns.Add("Discount", "Giảm giá");
            dgvRevenue.Columns.Add("Amount", "Thành tiền");
            dgvRevenue.Columns.Add("Status", "Trạng thái");

            foreach (var inv in SampleDataStore.Invoices)
            {
                dgvRevenue.Rows.Add(
                    inv.Id,
                    inv.CreatedDate.ToString("dd/MM/yyyy"),
                    SampleDataStore.GetPetName(inv.PetId),
                    $"{inv.DiscountPercent}%",
                    $"{inv.FinalAmount:N0} đ",
                    inv.Status);
            }

            // Tab 2: Bác sĩ & Khám bệnh
            dgvMedicalStats.Columns.Clear();
            dgvMedicalStats.Columns.Add("Id", "Mã BS");
            dgvMedicalStats.Columns.Add("Name", "Bác sĩ");
            dgvMedicalStats.Columns.Add("Specialty", "Chuyên khoa");
            dgvMedicalStats.Columns.Add("Cases", "Số ca khám tháng");
            dgvMedicalStats.Columns.Add("WorkDays", "Lịch trực");

            foreach (var d in SampleDataStore.DoctorProfiles)
            {
                dgvMedicalStats.Rows.Add(d.Id, d.FullName, d.Specialty, d.MonthlyCases, d.WorkDays);
            }

            // Tab 3: Giá trị tồn kho
            dgvInventoryReport.Columns.Clear();
            dgvInventoryReport.Columns.Add("Id", "Mã");
            dgvInventoryReport.Columns.Add("Name", "Tên thuốc");
            dgvInventoryReport.Columns.Add("Stock", "Số lượng tồn");
            dgvInventoryReport.Columns.Add("ImportPrice", "Giá nhập");
            dgvInventoryReport.Columns.Add("TotalValue", "Giá trị tồn");
            dgvInventoryReport.Columns.Add("Expiry", "Hạn dùng");

            foreach (var m in SampleDataStore.Medicines)
            {
                decimal val = m.StockQuantity * m.ImportPrice;
                dgvInventoryReport.Rows.Add(
                    m.Id,
                    m.Name,
                    $"{m.StockQuantity} {m.Unit}",
                    $"{m.ImportPrice:N0} đ",
                    $"{val:N0} đ",
                    m.ExpiryDate.ToString("dd/MM/yyyy"));
            }

            pnlBarChart.Invalidate();
            pnlDonutChart.Invalidate();
        }

        private void pnlBarChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 36;
            int top = 12;
            int right = pnlBarChart.Width - 14;
            int bottom = pnlBarChart.Height - 26;
            int w = right - left;
            int h = bottom - top;
            if (w <= 40 || h <= 40) return;

            float maxVal = 80f;
            using var gridPen = new Pen(Color.FromArgb(235, 240, 245), 1);
            using var labelBrush = new SolidBrush(AppTheme.TextSecondary);

            for (int i = 0; i <= 4; i++)
            {
                float val = i * 20f;
                int y = bottom - (int)(h * (val / maxVal));
                g.DrawLine(gridPen, left, y, right, y);
                g.DrawString($"{val:0}", AppTheme.FontSmall, labelBrush, 4, y - 7);
            }

            float slotW = w / (float)_monthlyRevenue.Length;
            float barW = Math.Min(24f, slotW * 0.56f);
            using var barBrush = new SolidBrush(AppTheme.Info);
            using var sf = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < _monthlyRevenue.Length; i++)
            {
                float x = left + i * slotW + (slotW - barW) / 2f;
                float bh = h * (_monthlyRevenue[i] / maxVal);
                g.FillRectangle(barBrush, x, bottom - bh, barW, bh);
                g.DrawString($"T{i + 1}", AppTheme.FontSmall, labelBrush, x + barW / 2f, bottom + 6, sf);
            }
        }

        private void pnlDonutChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(pnlDonutChart.Width - 140, pnlDonutChart.Height - 24);
            if (size < 60) return;

            var rect = new Rectangle(16, (pnlDonutChart.Height - size) / 2, size, size);
            using var penService = new Pen(AppTheme.Primary, 20);
            using var penMedicine = new Pen(AppTheme.Info, 20);

            g.DrawArc(penService, rect, -90, 230); // ~64% Dịch vụ
            g.DrawArc(penMedicine, rect, 140, 130); // ~36% Thuốc

            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var textBrush = new SolidBrush(AppTheme.TextPrimary);
            g.DrawString("100%", AppTheme.FontSectionTitle, textBrush, rect, sf);

            int lx = rect.Right + 24;
            int ly = rect.Top + 20;
            using var b1 = new SolidBrush(AppTheme.Primary);
            using var b2 = new SolidBrush(AppTheme.Info);
            g.FillRectangle(b1, lx, ly, 12, 12);
            g.DrawString("Dịch vụ (64%)", AppTheme.FontBody, textBrush, lx + 18, ly - 2);
            g.FillRectangle(b2, lx, ly + 28, 12, 12);
            g.DrawString("Thuốc & VT (36%)", AppTheme.FontBody, textBrush, lx + 18, ly + 26);
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            DataGridView activeGrid = tabReports.SelectedIndex switch
            {
                1 => dgvMedicalStats,
                2 => dgvInventoryReport,
                _ => dgvRevenue
            };

            saveFileDialog.FileName = $"BaoCao_{DateTime.Today:yyyyMMdd}.csv";
            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", activeGrid.Columns.Cast<DataGridViewColumn>().Select(c => $"\"{c.HeaderText}\"")));
            foreach (DataGridViewRow row in activeGrid.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value?.ToString()?.Replace("\"", "\"\"")}\"");
                sb.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Đã xuất file báo cáo CSV thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.InventoryForms
{
    public partial class frmInventory : Form
    {
        public event Action? OpenImportRequested;

        public frmInventory()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlKpi1);
            AppTheme.ApplyCardStyle(pnlKpi2);
            AppTheme.ApplyCardStyle(pnlKpi3);
            AppTheme.ApplyCardStyle(pnlKpi4);
            AppTheme.ApplyCardStyle(pnlGridCard);
            AppTheme.StyleDataGridView(dgvInventory);
            AppTheme.StylePrimaryButton(btnOpenImport);
        }

        private void frmInventory_Load(object? sender, EventArgs e)
        {
            cboStockFilter.SelectedIndex = 0;
            BindGrid();
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void btnOpenImport_Click(object? sender, EventArgs e) => OpenImportRequested?.Invoke();

        private static string GetStockStatus(MedicineModel m)
        {
            if (m.StockQuantity <= 0) return "Hết hàng";
            if (m.StockQuantity <= m.MinStock) return "Sắp hết hàng";
            if (m.ExpiryDate <= DateTime.Today.AddDays(30)) return "Cận hạn";
            return "Đủ hàng";
        }

        private void UpdateSummaryCards()
        {
            int total = SampleDataStore.Medicines.Count;
            int low = SampleDataStore.Medicines.Count(m => m.StockQuantity > 0 && m.StockQuantity <= m.MinStock);
            int expiring = SampleDataStore.Medicines.Count(m => m.ExpiryDate <= DateTime.Today.AddDays(30));
            int outOfStock = SampleDataStore.Medicines.Count(m => m.StockQuantity <= 0);

            RenderCard(pnlKpi1, "Tổng mặt hàng", total.ToString(), AppTheme.Primary);
            RenderCard(pnlKpi2, "Sắp hết hàng", low.ToString(), AppTheme.Warning);
            RenderCard(pnlKpi3, "Cận hạn 30 ngày", expiring.ToString(), AppTheme.Info);
            RenderCard(pnlKpi4, "Đã hết hàng", outOfStock.ToString(), AppTheme.Danger);
        }

        private static void RenderCard(Panel card, string title, string value, Color accent)
        {
            card.Controls.Clear();
            card.Controls.Add(new Label
            {
                AutoSize = true,
                Font = AppTheme.FontKpiValue,
                ForeColor = accent,
                Location = new Point(16, 36),
                Text = value
            });
            card.Controls.Add(new Label
            {
                AutoSize = true,
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(16, 12),
                Text = title
            });
        }

        private void BindGrid()
        {
            UpdateSummaryCards();

            string kw = txtSearch.Text.Trim();
            string filter = cboStockFilter.SelectedItem?.ToString() ?? "Tất cả tồn kho";

            var list = SampleDataStore.Medicines.Where(m =>
            {
                bool matchKw = string.IsNullOrEmpty(kw) ||
                               m.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                               m.Shelf.Contains(kw, StringComparison.OrdinalIgnoreCase);
                if (!matchKw) return false;

                return filter switch
                {
                    "Sắp hết hàng" => m.StockQuantity > 0 && m.StockQuantity <= m.MinStock,
                    "Cận hạn 30 ngày" => m.ExpiryDate <= DateTime.Today.AddDays(30),
                    "Hết hàng" => m.StockQuantity <= 0,
                    _ => true
                };
            }).ToList();

            dgvInventory.Columns.Clear();
            dgvInventory.Columns.Add("Id", "Mã");
            dgvInventory.Columns.Add("Name", "Tên thuốc");
            dgvInventory.Columns.Add("Category", "Danh mục");
            dgvInventory.Columns.Add("Stock", "Tồn kho");
            dgvInventory.Columns.Add("MinStock", "Định mức");
            dgvInventory.Columns.Add("Shelf", "Vị trí kệ");
            dgvInventory.Columns.Add("Expiry", "Hạn dùng");
            dgvInventory.Columns.Add("Status", "Trạng thái");

            foreach (var m in list)
            {
                dgvInventory.Rows.Add(
                    m.Id,
                    m.Name,
                    SampleDataStore.GetCategoryName(m.CategoryId),
                    $"{m.StockQuantity} {m.Unit}",
                    m.MinStock,
                    m.Shelf,
                    m.ExpiryDate.ToString("dd/MM/yyyy"),
                    GetStockStatus(m));
            }

            lblListTitle.Text = $"Chi tiết tồn kho thuốc ({list.Count})";
        }

        private void dgvInventory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInventory.Columns[e.ColumnIndex].Name != "Status" || e.Value == null) return;
            string status = e.Value.ToString() ?? "";
            e.CellStyle!.Font = AppTheme.FontBodyBold;
            e.CellStyle.ForeColor = status switch
            {
                "Hết hàng" => AppTheme.Danger,
                "Sắp hết hàng" => AppTheme.Warning,
                "Cận hạn" => AppTheme.Info,
                _ => AppTheme.Success
            };
        }
    }
}

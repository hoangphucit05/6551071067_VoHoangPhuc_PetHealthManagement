using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.InventoryForms
{
    public partial class frmMedicine : Form
    {
        private bool _isLoading;

        public frmMedicine()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvMedicines);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmMedicine_Load(object? sender, EventArgs e)
        {
            var filterItems = new List<MedicineCategoryModel>
            {
                new() { Id = "", Name = "Tất cả danh mục" }
            };
            filterItems.AddRange(SampleDataStore.MedicineCategories);
            cboCategoryFilter.DataSource = filterItems;
            cboCategoryFilter.DisplayMember = nameof(MedicineCategoryModel.Name);
            cboCategoryFilter.ValueMember = nameof(MedicineCategoryModel.Id);

            cboCategory.DataSource = SampleDataStore.MedicineCategories.ToList();
            cboCategory.DisplayMember = nameof(MedicineCategoryModel.Name);
            cboCategory.ValueMember = nameof(MedicineCategoryModel.Id);

            BindGrid();
            PrepareNewEntry();
        }

        private void BindGrid()
        {
            _isLoading = true;
            string kw = txtSearch.Text.Trim();
            string catId = cboCategoryFilter.SelectedValue?.ToString() ?? "";

            var list = SampleDataStore.Medicines.Where(m =>
                (string.IsNullOrEmpty(catId) || m.CategoryId == catId) &&
                (string.IsNullOrEmpty(kw) ||
                 m.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                 m.Name.Contains(kw, StringComparison.OrdinalIgnoreCase))).ToList();

            dgvMedicines.Columns.Clear();
            dgvMedicines.Columns.Add("Id", "Mã");
            dgvMedicines.Columns.Add("Name", "Tên thuốc");
            dgvMedicines.Columns.Add("Category", "Danh mục");
            dgvMedicines.Columns.Add("Unit", "ĐVT");
            dgvMedicines.Columns.Add("SellPrice", "Giá bán");
            dgvMedicines.Columns.Add("Stock", "Tồn");
            dgvMedicines.Columns.Add("Expiry", "Hạn dùng");

            foreach (var m in list)
            {
                dgvMedicines.Rows.Add(
                    m.Id,
                    m.Name,
                    SampleDataStore.GetCategoryName(m.CategoryId),
                    m.Unit,
                    $"{m.SellPrice:N0} đ",
                    m.StockQuantity,
                    m.ExpiryDate.ToString("dd/MM/yyyy"));
            }

            lblListTitle.Text = $"Danh mục thuốc hiện có ({list.Count})";
            _isLoading = false;
        }

        private void dgvMedicines_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvMedicines.CurrentRow == null) return;
            string? id = dgvMedicines.CurrentRow.Cells["Id"].Value?.ToString();
            var m = SampleDataStore.Medicines.FirstOrDefault(x => x.Id == id);
            if (m == null) return;

            errProvider.Clear();
            txtId.Text = m.Id;
            txtName.Text = m.Name;
            cboCategory.SelectedValue = m.CategoryId;
            cboUnit.SelectedItem = m.Unit;
            nudImportPrice.Value = m.ImportPrice;
            nudSellPrice.Value = m.SellPrice;
            nudStock.Value = m.StockQuantity;
            nudMinStock.Value = m.MinStock;
            txtShelf.Text = m.Shelf;
            dtpExpiry.Value = m.ExpiryDate;
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvMedicines.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextMedicineId();
            txtName.Clear();
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            cboUnit.SelectedIndex = 0;
            nudImportPrice.Value = 10000m;
            nudSellPrice.Value = 15000m;
            nudStock.Value = 0;
            nudMinStock.Value = 10;
            txtShelf.Text = "Kệ A1";
            dtpExpiry.Value = DateTime.Today.AddYears(1);
            txtName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errProvider.SetError(txtName, "Vui lòng nhập tên thuốc.");
                return;
            }

            string catId = cboCategory.SelectedValue?.ToString() ?? "DM01";
            var existing = SampleDataStore.Medicines.FirstOrDefault(m => m.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.Medicines.Add(new MedicineModel
                {
                    Id = txtId.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    CategoryId = catId,
                    Unit = cboUnit.SelectedItem?.ToString() ?? "Viên",
                    ImportPrice = nudImportPrice.Value,
                    SellPrice = nudSellPrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    MinStock = (int)nudMinStock.Value,
                    Shelf = txtShelf.Text.Trim(),
                    ExpiryDate = dtpExpiry.Value.Date
                });
            }
            else
            {
                existing.Name = txtName.Text.Trim();
                existing.CategoryId = catId;
                existing.Unit = cboUnit.SelectedItem?.ToString() ?? "Viên";
                existing.ImportPrice = nudImportPrice.Value;
                existing.SellPrice = nudSellPrice.Value;
                existing.StockQuantity = (int)nudStock.Value;
                existing.MinStock = (int)nudMinStock.Value;
                existing.Shelf = txtShelf.Text.Trim();
                existing.ExpiryDate = dtpExpiry.Value.Date;
            }

            BindGrid();
            MessageBox.Show("Đã lưu thông tin thuốc thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var existing = SampleDataStore.Medicines.FirstOrDefault(m => m.Id == txtId.Text.Trim());
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa thuốc \"{existing.Name}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Medicines.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

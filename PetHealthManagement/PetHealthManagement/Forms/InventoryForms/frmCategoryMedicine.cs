using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.InventoryForms
{
    public partial class frmCategoryMedicine : Form
    {
        private bool _isLoading;

        public frmCategoryMedicine()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvCategories);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmCategoryMedicine_Load(object? sender, EventArgs e)
        {
            BindGrid();
            PrepareNewEntry();
        }

        private void BindGrid()
        {
            _isLoading = true;
            string kw = txtSearch.Text.Trim();
            var list = SampleDataStore.MedicineCategories.Where(c =>
                string.IsNullOrEmpty(kw) ||
                c.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.Name.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvCategories.Columns.Clear();
            dgvCategories.Columns.Add("Id", "Mã DM");
            dgvCategories.Columns.Add("Name", "Tên danh mục");
            dgvCategories.Columns.Add("Description", "Mô tả");
            dgvCategories.Columns["Id"]!.FillWeight = 16;
            dgvCategories.Columns["Name"]!.FillWeight = 32;
            dgvCategories.Columns["Description"]!.FillWeight = 52;

            foreach (var c in list)
            {
                dgvCategories.Rows.Add(c.Id, c.Name, c.Description);
            }

            lblListTitle.Text = $"Danh sách nhóm thuốc ({list.Count})";
            _isLoading = false;
        }

        private void dgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvCategories.CurrentRow == null) return;
            string? id = dgvCategories.CurrentRow.Cells["Id"].Value?.ToString();
            var cat = SampleDataStore.MedicineCategories.FirstOrDefault(c => c.Id == id);
            if (cat == null) return;

            errProvider.Clear();
            txtId.Text = cat.Id;
            txtName.Text = cat.Name;
            rtbDescription.Text = cat.Description;
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvCategories.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextCategoryId();
            txtName.Clear();
            rtbDescription.Clear();
            txtName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errProvider.SetError(txtName, "Vui lòng nhập tên danh mục.");
                return;
            }

            var existing = SampleDataStore.MedicineCategories.FirstOrDefault(c => c.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.MedicineCategories.Add(new MedicineCategoryModel
                {
                    Id = txtId.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    Description = rtbDescription.Text.Trim()
                });
            }
            else
            {
                existing.Name = txtName.Text.Trim();
                existing.Description = rtbDescription.Text.Trim();
            }

            BindGrid();
            MessageBox.Show("Đã lưu danh mục thuốc thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            var existing = SampleDataStore.MedicineCategories.FirstOrDefault(c => c.Id == id);
            if (existing == null) return;

            if (SampleDataStore.Medicines.Any(m => m.CategoryId == id))
            {
                MessageBox.Show("Không thể xóa danh mục đang có thuốc sử dụng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận xóa danh mục \"{existing.Name}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.MedicineCategories.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

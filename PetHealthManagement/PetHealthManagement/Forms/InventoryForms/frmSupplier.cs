using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.InventoryForms
{
    public partial class frmSupplier : Form
    {
        private bool _isLoading;

        public frmSupplier()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvSuppliers);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmSupplier_Load(object? sender, EventArgs e)
        {
            BindGrid();
            PrepareNewEntry();
        }

        private void BindGrid()
        {
            _isLoading = true;
            string kw = txtSearch.Text.Trim();
            var list = SampleDataStore.Suppliers.Where(s =>
                string.IsNullOrEmpty(kw) ||
                s.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                s.ContactPerson.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                s.Phone.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvSuppliers.Columns.Clear();
            dgvSuppliers.Columns.Add("Id", "Mã NCC");
            dgvSuppliers.Columns.Add("Name", "Tên nhà cung cấp");
            dgvSuppliers.Columns.Add("Contact", "Liên hệ");
            dgvSuppliers.Columns.Add("Phone", "SĐT");
            dgvSuppliers.Columns.Add("Status", "Trạng thái");

            foreach (var s in list)
            {
                dgvSuppliers.Rows.Add(s.Id, s.Name, s.ContactPerson, s.Phone, s.IsActive ? "Đang hợp tác" : "Ngừng hợp tác");
            }

            lblListTitle.Text = $"Danh sách nhà cung cấp ({list.Count})";
            _isLoading = false;
        }

        private void dgvSuppliers_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvSuppliers.CurrentRow == null) return;
            string? id = dgvSuppliers.CurrentRow.Cells["Id"].Value?.ToString();
            var s = SampleDataStore.Suppliers.FirstOrDefault(x => x.Id == id);
            if (s == null) return;

            errProvider.Clear();
            txtId.Text = s.Id;
            txtName.Text = s.Name;
            txtContact.Text = s.ContactPerson;
            txtPhone.Text = s.Phone;
            txtEmail.Text = s.Email;
            txtAddress.Text = s.Address;
            chkIsActive.Checked = s.IsActive;
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvSuppliers.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextSupplierId();
            txtName.Clear();
            txtContact.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            chkIsActive.Checked = true;
            txtName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errProvider.SetError(txtName, "Vui lòng nhập tên nhà cung cấp.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errProvider.SetError(txtPhone, "Vui lòng nhập số điện thoại.");
                valid = false;
            }
            if (!valid) return;

            var existing = SampleDataStore.Suppliers.FirstOrDefault(s => s.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.Suppliers.Add(new SupplierModel
                {
                    Id = txtId.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    ContactPerson = txtContact.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    IsActive = chkIsActive.Checked
                });
            }
            else
            {
                existing.Name = txtName.Text.Trim();
                existing.ContactPerson = txtContact.Text.Trim();
                existing.Phone = txtPhone.Text.Trim();
                existing.Email = txtEmail.Text.Trim();
                existing.Address = txtAddress.Text.Trim();
                existing.IsActive = chkIsActive.Checked;
            }

            BindGrid();
            MessageBox.Show("Đã lưu nhà cung cấp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var existing = SampleDataStore.Suppliers.FirstOrDefault(s => s.Id == txtId.Text.Trim());
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa nhà cung cấp \"{existing.Name}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Suppliers.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

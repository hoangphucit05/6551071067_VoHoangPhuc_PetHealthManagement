using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.CustomerForms
{
    public partial class frmOwner : Form
    {
        private bool _isLoadingGrid;

        public frmOwner()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvOwners);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
            AppTheme.StyleSecondaryButton(btnClear);
        }

        private void frmOwner_Load(object? sender, EventArgs e)
        {
            cboGroupFilter.SelectedIndex = 0;
            cboCustomerGroup.SelectedIndex = 0;
            BindGrid();
            PrepareNewEntry();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            BindGrid();
        }

        private void BindGrid()
        {
            _isLoadingGrid = true;
            string keyword = txtSearch.Text.Trim();
            string group = cboGroupFilter.SelectedItem?.ToString() ?? "Tất cả nhóm";

            var filtered = SampleDataStore.Owners.Where(o =>
                (group == "Tất cả nhóm" || o.CustomerGroup == group) &&
                (string.IsNullOrEmpty(keyword) ||
                 o.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 o.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 o.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            dgvOwners.Columns.Clear();
            dgvOwners.Columns.Add("Id", "Mã KH");
            dgvOwners.Columns.Add("FullName", "Họ và tên");
            dgvOwners.Columns.Add("Phone", "Số điện thoại");
            dgvOwners.Columns.Add("Group", "Nhóm");
            dgvOwners.Columns.Add("PetCount", "Thú cưng");

            dgvOwners.Columns["Id"]!.FillWeight = 15;
            dgvOwners.Columns["FullName"]!.FillWeight = 32;
            dgvOwners.Columns["Phone"]!.FillWeight = 23;
            dgvOwners.Columns["Group"]!.FillWeight = 15;
            dgvOwners.Columns["PetCount"]!.FillWeight = 15;

            foreach (var o in filtered)
            {
                dgvOwners.Rows.Add(o.Id, o.FullName, o.Phone, o.CustomerGroup, SampleDataStore.GetPetCountByOwner(o.Id));
            }

            lblListTitle.Text = $"Danh sách chủ nuôi ({filtered.Count})";
            _isLoadingGrid = false;
        }

        private void dgvOwners_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingGrid || dgvOwners.CurrentRow == null) return;
            string? id = dgvOwners.CurrentRow.Cells["Id"].Value?.ToString();
            var owner = SampleDataStore.Owners.FirstOrDefault(o => o.Id == id);
            if (owner == null) return;

            errProvider.Clear();
            txtId.Text = owner.Id;
            txtFullName.Text = owner.FullName;
            mtxtPhone.Text = owner.Phone;
            txtEmail.Text = owner.Email;
            cboCustomerGroup.SelectedItem = owner.CustomerGroup;
            txtAddress.Text = owner.Address;
            txtNote.Text = owner.Note;
        }

        private void btnAddNew_Click(object? sender, EventArgs e)
        {
            PrepareNewEntry();
        }

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvOwners.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextOwnerId();
            txtFullName.Clear();
            mtxtPhone.Clear();
            txtEmail.Clear();
            cboCustomerGroup.SelectedIndex = 0;
            txtAddress.Clear();
            txtNote.Clear();
            txtFullName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errProvider.SetError(txtFullName, "Vui lòng nhập họ và tên.");
                valid = false;
            }
            string phone = mtxtPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 9)
            {
                errProvider.SetError(mtxtPhone, "Vui lòng nhập số điện thoại hợp lệ.");
                valid = false;
            }
            if (!valid) return;

            var existing = SampleDataStore.Owners.FirstOrDefault(o => o.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.Owners.Add(new OwnerModel
                {
                    Id = txtId.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Phone = phone,
                    Email = txtEmail.Text.Trim(),
                    CustomerGroup = cboCustomerGroup.SelectedItem?.ToString() ?? "Thường",
                    Address = txtAddress.Text.Trim(),
                    Note = txtNote.Text.Trim()
                });
            }
            else
            {
                existing.FullName = txtFullName.Text.Trim();
                existing.Phone = phone;
                existing.Email = txtEmail.Text.Trim();
                existing.CustomerGroup = cboCustomerGroup.SelectedItem?.ToString() ?? "Thường";
                existing.Address = txtAddress.Text.Trim();
                existing.Note = txtNote.Text.Trim();
            }

            BindGrid();
            MessageBox.Show("Đã lưu thông tin chủ nuôi thành công.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            var existing = SampleDataStore.Owners.FirstOrDefault(o => o.Id == id);
            if (existing == null) return;

            if (SampleDataStore.GetPetCountByOwner(id) > 0)
            {
                MessageBox.Show("Không thể xóa chủ nuôi đang có thú cưng trong hệ thống.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận xóa chủ nuôi \"{existing.FullName}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Owners.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

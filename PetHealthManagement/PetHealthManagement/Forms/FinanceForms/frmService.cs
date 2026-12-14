using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.FinanceForms
{
    public partial class frmService : Form
    {
        private bool _isLoading;

        public frmService()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvServices);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmService_Load(object? sender, EventArgs e)
        {
            cboGroupFilter.SelectedIndex = 0;
            BindGrid();
            PrepareNewEntry();
        }

        private void BindGrid()
        {
            _isLoading = true;
            string kw = txtSearch.Text.Trim();
            string grp = cboGroupFilter.SelectedItem?.ToString() ?? "Tất cả nhóm";

            var list = SampleDataStore.Services.Where(s =>
                (grp == "Tất cả nhóm" || s.Group == grp) &&
                (string.IsNullOrEmpty(kw) ||
                 s.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                 s.Name.Contains(kw, StringComparison.OrdinalIgnoreCase))).ToList();

            dgvServices.Columns.Clear();
            dgvServices.Columns.Add("Id", "Mã DV");
            dgvServices.Columns.Add("Name", "Tên dịch vụ");
            dgvServices.Columns.Add("Group", "Nhóm");
            dgvServices.Columns.Add("Duration", "Thời lượng");
            dgvServices.Columns.Add("Price", "Đơn giá");
            dgvServices.Columns.Add("Status", "Trạng thái");

            foreach (var s in list)
            {
                dgvServices.Rows.Add(
                    s.Id,
                    s.Name,
                    s.Group,
                    $"{s.DurationMinutes} phút",
                    $"{s.Price:N0} đ",
                    s.IsActive ? "Đang áp dụng" : "Tạm ngưng");
            }

            lblListTitle.Text = $"Bảng giá dịch vụ thú y ({list.Count})";
            _isLoading = false;
        }

        private void dgvServices_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvServices.CurrentRow == null) return;
            string? id = dgvServices.CurrentRow.Cells["Id"].Value?.ToString();
            var s = SampleDataStore.Services.FirstOrDefault(x => x.Id == id);
            if (s == null) return;

            errProvider.Clear();
            txtId.Text = s.Id;
            txtName.Text = s.Name;
            cboGroup.SelectedItem = s.Group;
            nudDuration.Value = Math.Clamp(s.DurationMinutes, nudDuration.Minimum, nudDuration.Maximum);
            nudPrice.Value = s.Price;
            chkIsActive.Checked = s.IsActive;
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvServices.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextServiceId();
            txtName.Clear();
            cboGroup.SelectedIndex = 0;
            nudDuration.Value = 30;
            nudPrice.Value = 150000m;
            chkIsActive.Checked = true;
            txtName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errProvider.SetError(txtName, "Vui lòng nhập tên dịch vụ.");
                return;
            }

            var existing = SampleDataStore.Services.FirstOrDefault(s => s.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.Services.Add(new ServiceModel
                {
                    Id = txtId.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    Group = cboGroup.SelectedItem?.ToString() ?? "Khám bệnh",
                    DurationMinutes = (int)nudDuration.Value,
                    Price = nudPrice.Value,
                    IsActive = chkIsActive.Checked
                });
            }
            else
            {
                existing.Name = txtName.Text.Trim();
                existing.Group = cboGroup.SelectedItem?.ToString() ?? "Khám bệnh";
                existing.DurationMinutes = (int)nudDuration.Value;
                existing.Price = nudPrice.Value;
                existing.IsActive = chkIsActive.Checked;
            }

            BindGrid();
            MessageBox.Show("Đã lưu dịch vụ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var existing = SampleDataStore.Services.FirstOrDefault(s => s.Id == txtId.Text.Trim());
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa dịch vụ \"{existing.Name}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Services.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

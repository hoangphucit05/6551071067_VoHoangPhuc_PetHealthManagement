using PetHealthManagement.Data;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.CustomerForms
{
    public partial class frmOwner : Form
    {
        private readonly OwnerRepository _repository = new();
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

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void BindGrid()
        {
            _isLoadingGrid = true;
            string keyword = txtSearch.Text.Trim();
            string group = cboGroupFilter.SelectedItem?.ToString() ?? "Tất cả nhóm";
            var filtered = _repository.Search(keyword, group);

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

            foreach (var row in filtered)
            {
                var owner = row.Owner;
                dgvOwners.Rows.Add(owner.Id, owner.FullName, owner.Phone, owner.CustomerGroup, row.PetCount);
            }

            lblListTitle.Text = $"Danh sách chủ nuôi ({filtered.Count})";
            _isLoadingGrid = false;
        }

        private void dgvOwners_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingGrid || dgvOwners.CurrentRow == null) return;
            string? id = dgvOwners.CurrentRow.Cells["Id"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(id)) return;

            var owner = _repository.GetById(id);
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

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvOwners.ClearSelection();
            txtId.Text = _repository.GenerateNextId();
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

            string phone = new string(mtxtPhone.Text.Where(char.IsDigit).ToArray());
            if (phone.Length < 9 || phone.Length > 15)
            {
                errProvider.SetError(mtxtPhone, "Số điện thoại phải có từ 9 đến 15 chữ số.");
                valid = false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !txtEmail.Text.Contains('@'))
            {
                errProvider.SetError(txtEmail, "Email không hợp lệ.");
                valid = false;
            }

            if (!valid) return;

            try
            {
                _repository.Upsert(new OwnerModel
                {
                    Id = txtId.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Phone = phone,
                    Email = txtEmail.Text.Trim(),
                    CustomerGroup = cboCustomerGroup.SelectedItem?.ToString() ?? "Thường",
                    Address = txtAddress.Text.Trim(),
                    Note = txtNote.Text.Trim()
                });
                SqliteDb.LoadAll();
                BindGrid();
                MessageBox.Show("Đã lưu thông tin chủ nuôi thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            var existing = _repository.GetById(id);
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa chủ nuôi \"{existing.FullName}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _repository.Delete(id);
                SqliteDb.LoadAll();
                BindGrid();
                PrepareNewEntry();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

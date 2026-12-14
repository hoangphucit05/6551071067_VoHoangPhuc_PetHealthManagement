using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.AdminForms
{
    public partial class frmAccount : Form
    {
        private bool _isLoading;
        private static readonly string[] PermissionModules =
        {
            "Hệ thống",
            "Khách hàng & Thú cưng",
            "Khám chữa bệnh",
            "Thuốc & Kho",
            "Tài chính",
            "Quản trị & Báo cáo"
        };

        public frmAccount()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvAccounts);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmAccount_Load(object? sender, EventArgs e)
        {
            cboEmployee.DataSource = SampleDataStore.Employees.ToList();
            cboEmployee.DisplayMember = nameof(EmployeeModel.FullName);
            cboEmployee.ValueMember = nameof(EmployeeModel.Id);

            tvPermissions.Nodes.Clear();
            foreach (string mod in PermissionModules)
            {
                tvPermissions.Nodes.Add(new TreeNode(mod));
            }

            BindGrid();
            PrepareNewEntry();
        }

        private void BindGrid()
        {
            _isLoading = true;
            dgvAccounts.Columns.Clear();
            dgvAccounts.Columns.Add("Username", "Tài khoản");
            dgvAccounts.Columns.Add("Employee", "Nhân viên");
            dgvAccounts.Columns.Add("Role", "Vai trò");
            dgvAccounts.Columns.Add("Perms", "Số quyền");
            dgvAccounts.Columns.Add("Status", "Trạng thái");

            foreach (var acc in SampleDataStore.Accounts)
            {
                dgvAccounts.Rows.Add(
                    acc.Username,
                    SampleDataStore.GetEmployeeName(acc.EmployeeId),
                    acc.Role,
                    $"{acc.Permissions.Count}/6 phân hệ",
                    acc.IsActive ? "Hoạt động" : "Đã khóa");
            }

            lblListTitle.Text = $"Danh sách tài khoản hệ thống ({SampleDataStore.Accounts.Count})";
            _isLoading = false;
        }

        private void dgvAccounts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvAccounts.CurrentRow == null) return;
            string? username = dgvAccounts.CurrentRow.Cells["Username"].Value?.ToString();
            var acc = SampleDataStore.Accounts.FirstOrDefault(a => a.Username == username);
            if (acc == null) return;

            errProvider.Clear();
            txtUsername.Text = acc.Username;
            txtUsername.ReadOnly = true;
            txtPassword.Text = acc.Password;
            cboEmployee.SelectedValue = acc.EmployeeId;
            cboRole.SelectedItem = acc.Role;
            chkIsActive.Checked = acc.IsActive;

            foreach (TreeNode node in tvPermissions.Nodes)
            {
                node.Checked = acc.Permissions.Contains(node.Text);
            }
        }

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvAccounts.ClearSelection();
            txtUsername.ReadOnly = false;
            txtUsername.Clear();
            txtPassword.Text = "123456";
            if (cboEmployee.Items.Count > 0) cboEmployee.SelectedIndex = 0;
            cboRole.SelectedIndex = 2;
            chkIsActive.Checked = true;
            foreach (TreeNode node in tvPermissions.Nodes) node.Checked = false;
            txtUsername.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errProvider.SetError(txtUsername, "Vui lòng nhập tên đăng nhập.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errProvider.SetError(txtPassword, "Vui lòng nhập mật khẩu.");
                valid = false;
            }
            if (!valid) return;

            var perms = tvPermissions.Nodes.Cast<TreeNode>()
                .Where(n => n.Checked)
                .Select(n => n.Text)
                .ToList();
            string empId = cboEmployee.SelectedValue?.ToString() ?? "";

            var existing = SampleDataStore.Accounts.FirstOrDefault(a =>
                a.Username.Equals(txtUsername.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                SampleDataStore.Accounts.Add(new AccountModel
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text,
                    EmployeeId = empId,
                    Role = cboRole.SelectedItem?.ToString() ?? "Lễ tân",
                    IsActive = chkIsActive.Checked,
                    Permissions = perms
                });
            }
            else
            {
                existing.Password = txtPassword.Text;
                existing.EmployeeId = empId;
                existing.Role = cboRole.SelectedItem?.ToString() ?? "Lễ tân";
                existing.IsActive = chkIsActive.Checked;
                existing.Permissions = perms;
            }

            BindGrid();
            MessageBox.Show("Đã lưu tài khoản và phân quyền thành công.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            string uname = txtUsername.Text.Trim();
            if (uname.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa tài khoản quản trị mặc định.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = SampleDataStore.Accounts.FirstOrDefault(a => a.Username == uname);
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa tài khoản \"{existing.Username}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Accounts.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

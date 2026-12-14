using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.AdminForms
{
    public partial class frmEmployee : Form
    {
        private bool _isLoading;

        public frmEmployee()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlTreeCard);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvEmployees);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmEmployee_Load(object? sender, EventArgs e)
        {
            BuildDepartmentTree();
            BindGrid();
            PrepareNewEntry();
        }

        private void BuildDepartmentTree()
        {
            tvDepartments.Nodes.Clear();
            var root = new TreeNode("Tất cả phòng ban") { Tag = "" };
            foreach (string dept in new[] { "Ban Giám đốc", "Bác sĩ thú y", "Lễ tân & CSKH", "Dược & Kho", "Kế toán" })
            {
                root.Nodes.Add(new TreeNode(dept) { Tag = dept });
            }
            tvDepartments.Nodes.Add(root);
            root.Expand();
            tvDepartments.SelectedNode = root;
        }

        private void BindGrid()
        {
            _isLoading = true;
            string dept = tvDepartments.SelectedNode?.Tag?.ToString() ?? "";
            string kw = txtSearch.Text.Trim();

            var list = SampleDataStore.Employees.Where(emp =>
                (string.IsNullOrEmpty(dept) || emp.Department == dept) &&
                (string.IsNullOrEmpty(kw) ||
                 emp.Id.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                 emp.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                 emp.Phone.Contains(kw, StringComparison.OrdinalIgnoreCase))).ToList();

            dgvEmployees.Columns.Clear();
            dgvEmployees.Columns.Add("Id", "Mã NV");
            dgvEmployees.Columns.Add("Name", "Họ tên");
            dgvEmployees.Columns.Add("Dept", "Phòng ban");
            dgvEmployees.Columns.Add("Position", "Chức vụ");
            dgvEmployees.Columns.Add("Status", "Trạng thái");

            foreach (var emp in list)
            {
                dgvEmployees.Rows.Add(emp.Id, emp.FullName, emp.Department, emp.Position, emp.Status);
            }

            lblListTitle.Text = $"Danh sách nhân viên ({list.Count})";
            _isLoading = false;
        }

        private void dgvEmployees_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvEmployees.CurrentRow == null) return;
            string? id = dgvEmployees.CurrentRow.Cells["Id"].Value?.ToString();
            var emp = SampleDataStore.Employees.FirstOrDefault(x => x.Id == id);
            if (emp == null) return;

            errProvider.Clear();
            txtId.Text = emp.Id;
            txtFullName.Text = emp.FullName;
            cboDepartment.SelectedItem = emp.Department;
            txtPosition.Text = emp.Position;
            txtPhone.Text = emp.Phone;
            dtpHireDate.Value = emp.HireDate;
            cboStatus.SelectedItem = emp.Status;
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void tvDepartments_AfterSelect(object? sender, TreeViewEventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvEmployees.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextEmployeeId();
            txtFullName.Clear();
            cboDepartment.SelectedIndex = 2;
            txtPosition.Clear();
            txtPhone.Clear();
            dtpHireDate.Value = DateTime.Today;
            cboStatus.SelectedIndex = 0;
            txtFullName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errProvider.SetError(txtFullName, "Vui lòng nhập họ tên nhân viên.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errProvider.SetError(txtPhone, "Vui lòng nhập số điện thoại.");
                valid = false;
            }
            if (!valid) return;

            var existing = SampleDataStore.Employees.FirstOrDefault(x => x.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.Employees.Add(new EmployeeModel
                {
                    Id = txtId.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Department = cboDepartment.SelectedItem?.ToString() ?? "Lễ tân & CSKH",
                    Position = txtPosition.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    HireDate = dtpHireDate.Value.Date,
                    Status = cboStatus.SelectedItem?.ToString() ?? "Đang làm việc"
                });
            }
            else
            {
                existing.FullName = txtFullName.Text.Trim();
                existing.Department = cboDepartment.SelectedItem?.ToString() ?? "Lễ tân & CSKH";
                existing.Position = txtPosition.Text.Trim();
                existing.Phone = txtPhone.Text.Trim();
                existing.HireDate = dtpHireDate.Value.Date;
                existing.Status = cboStatus.SelectedItem?.ToString() ?? "Đang làm việc";
            }

            BindGrid();
            MessageBox.Show("Đã lưu thông tin nhân viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var existing = SampleDataStore.Employees.FirstOrDefault(x => x.Id == txtId.Text.Trim());
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa nhân viên \"{existing.FullName}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Employees.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.AdminForms
{
    public partial class frmDoctor : Form
    {
        private bool _isLoading;

        public frmDoctor()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvDoctors);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmDoctor_Load(object? sender, EventArgs e)
        {
            BindGrid();
            PrepareNewEntry();
        }

        private void BindGrid()
        {
            _isLoading = true;
            string kw = txtSearch.Text.Trim();
            var list = SampleDataStore.DoctorProfiles.Where(d =>
                string.IsNullOrEmpty(kw) ||
                d.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                d.Specialty.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvDoctors.Columns.Clear();
            dgvDoctors.Columns.Add("Id", "Mã BS");
            dgvDoctors.Columns.Add("Name", "Họ tên");
            dgvDoctors.Columns.Add("Specialty", "Chuyên khoa");
            dgvDoctors.Columns.Add("WorkDays", "Lịch trực");
            dgvDoctors.Columns.Add("Cases", "Số ca/tháng");

            foreach (var d in list)
            {
                dgvDoctors.Rows.Add(d.Id, d.FullName, d.Specialty, d.WorkDays, d.MonthlyCases);
            }

            lblListTitle.Text = $"Danh sách bác sĩ thú y ({list.Count})";
            _isLoading = false;
        }

        private void dgvDoctors_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvDoctors.CurrentRow == null) return;
            string? id = dgvDoctors.CurrentRow.Cells["Id"].Value?.ToString();
            var d = SampleDataStore.DoctorProfiles.FirstOrDefault(x => x.Id == id);
            if (d == null) return;

            errProvider.Clear();
            txtId.Text = d.Id;
            txtFullName.Text = d.FullName;
            cboSpecialty.Text = d.Specialty;
            txtLicense.Text = d.LicenseNumber;
            txtPhone.Text = d.Phone;
            nudCases.Value = d.MonthlyCases;
            chkIsActive.Checked = d.IsActive;

            var days = d.WorkDays.Split(',', StringSplitOptions.TrimEntries);
            for (int i = 0; i < clbWorkDays.Items.Count; i++)
            {
                clbWorkDays.SetItemChecked(i, days.Contains(clbWorkDays.Items[i].ToString()));
            }
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvDoctors.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextDoctorId();
            txtFullName.Clear();
            cboSpecialty.SelectedIndex = 0;
            txtLicense.Clear();
            txtPhone.Clear();
            nudCases.Value = 0;
            chkIsActive.Checked = true;
            for (int i = 0; i < clbWorkDays.Items.Count; i++)
            {
                clbWorkDays.SetItemChecked(i, i < 5);
            }
            txtFullName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errProvider.SetError(txtFullName, "Vui lòng nhập họ tên bác sĩ.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errProvider.SetError(txtPhone, "Vui lòng nhập số điện thoại.");
                valid = false;
            }
            if (!valid) return;

            string workDays = string.Join(", ", clbWorkDays.CheckedItems.Cast<string>());
            var existing = SampleDataStore.DoctorProfiles.FirstOrDefault(d => d.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.DoctorProfiles.Add(new DoctorModel
                {
                    Id = txtId.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Specialty = cboSpecialty.Text.Trim(),
                    LicenseNumber = txtLicense.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    WorkDays = workDays,
                    MonthlyCases = (int)nudCases.Value,
                    IsActive = chkIsActive.Checked
                });
                if (!SampleDataStore.Doctors.Contains(txtFullName.Text.Trim()))
                {
                    SampleDataStore.Doctors.Add(txtFullName.Text.Trim());
                }
            }
            else
            {
                existing.FullName = txtFullName.Text.Trim();
                existing.Specialty = cboSpecialty.Text.Trim();
                existing.LicenseNumber = txtLicense.Text.Trim();
                existing.Phone = txtPhone.Text.Trim();
                existing.WorkDays = workDays;
                existing.MonthlyCases = (int)nudCases.Value;
                existing.IsActive = chkIsActive.Checked;
            }

            BindGrid();
            MessageBox.Show("Đã lưu hồ sơ bác sĩ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var existing = SampleDataStore.DoctorProfiles.FirstOrDefault(d => d.Id == txtId.Text.Trim());
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa bác sĩ \"{existing.FullName}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.DoctorProfiles.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.MedicalForms
{
    public partial class frmVaccination : Form
    {
        private bool _isLoading;

        public frmVaccination()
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
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvVaccinations);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
        }

        private void frmVaccination_Load(object? sender, EventArgs e)
        {
            cboPet.DataSource = SampleDataStore.Pets
                .Select(p => new { p.Id, Display = $"{p.Name} ({p.Id})" })
                .ToList();
            cboPet.DisplayMember = "Display";
            cboPet.ValueMember = "Id";
            cboDoctor.DataSource = SampleDataStore.Doctors.ToList();

            BindGrid();
            PrepareNewEntry();
        }

        private void UpdateSummaryCards()
        {
            int total = SampleDataStore.Vaccinations.Count;
            int thisMonth = SampleDataStore.Vaccinations.Count(v =>
                v.AdministeredDate.Month == DateTime.Today.Month && v.AdministeredDate.Year == DateTime.Today.Year);
            int upcoming = SampleDataStore.Vaccinations.Count(v => v.Status == "Sắp đến hạn");
            int overdue = SampleDataStore.Vaccinations.Count(v => v.Status == "Quá hạn");

            RenderCard(pnlKpi1, "Tổng mũi tiêm", total.ToString(), AppTheme.Primary);
            RenderCard(pnlKpi2, "Tiêm trong tháng", thisMonth.ToString(), AppTheme.Success);
            RenderCard(pnlKpi3, "Sắp đến hạn nhắc", upcoming.ToString(), AppTheme.Warning);
            RenderCard(pnlKpi4, "Quá hạn nhắc lại", overdue.ToString(), AppTheme.Danger);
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
            _isLoading = true;
            UpdateSummaryCards();

            string keyword = txtSearch.Text.Trim();
            var list = SampleDataStore.Vaccinations.Where(v =>
                string.IsNullOrEmpty(keyword) ||
                v.VaccineName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                SampleDataStore.GetPetName(v.PetId).Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            dgvVaccinations.Columns.Clear();
            dgvVaccinations.Columns.Add("Id", "Mã");
            dgvVaccinations.Columns.Add("Pet", "Thú cưng");
            dgvVaccinations.Columns.Add("Vaccine", "Vaccine");
            dgvVaccinations.Columns.Add("Dose", "Mũi");
            dgvVaccinations.Columns.Add("AdminDate", "Ngày tiêm");
            dgvVaccinations.Columns.Add("NextDate", "Nhắc lại");
            dgvVaccinations.Columns.Add("Status", "Trạng thái");

            foreach (var v in list)
            {
                dgvVaccinations.Rows.Add(
                    v.Id,
                    SampleDataStore.GetPetName(v.PetId),
                    v.VaccineName,
                    v.DoseNumber,
                    v.AdministeredDate.ToString("dd/MM/yyyy"),
                    v.NextReminderDate.ToString("dd/MM/yyyy"),
                    v.Status);
            }

            lblListTitle.Text = $"Danh sách mũi tiêm phòng ({list.Count})";
            _isLoading = false;
        }

        private void dgvVaccinations_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvVaccinations.CurrentRow == null) return;
            string? id = dgvVaccinations.CurrentRow.Cells["Id"].Value?.ToString();
            var item = SampleDataStore.Vaccinations.FirstOrDefault(v => v.Id == id);
            if (item == null) return;

            errProvider.Clear();
            txtId.Text = item.Id;
            cboPet.SelectedValue = item.PetId;
            cboVaccine.Text = item.VaccineName;
            cboDose.SelectedItem = item.DoseNumber;
            dtpAdminDate.Value = item.AdministeredDate;
            dtpNextDate.Value = item.NextReminderDate;
            cboDoctor.SelectedItem = item.DoctorName;
            cboStatus.SelectedItem = item.Status;
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvVaccinations.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextVaccinationId();
            if (cboPet.Items.Count > 0) cboPet.SelectedIndex = 0;
            cboVaccine.SelectedIndex = 0;
            cboDose.SelectedIndex = 0;
            dtpAdminDate.Value = DateTime.Today;
            dtpNextDate.Value = DateTime.Today.AddYears(1);
            if (cboDoctor.Items.Count > 0) cboDoctor.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            if (cboPet.SelectedValue is not string petId)
            {
                errProvider.SetError(cboPet, "Vui lòng chọn thú cưng.");
                return;
            }
            if (string.IsNullOrWhiteSpace(cboVaccine.Text))
            {
                errProvider.SetError(cboVaccine, "Vui lòng chọn hoặc nhập tên vaccine.");
                return;
            }

            var existing = SampleDataStore.Vaccinations.FirstOrDefault(v => v.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.Vaccinations.Add(new VaccinationModel
                {
                    Id = txtId.Text.Trim(),
                    PetId = petId,
                    VaccineName = cboVaccine.Text.Trim(),
                    DoseNumber = cboDose.SelectedItem?.ToString() ?? "Mũi 1",
                    AdministeredDate = dtpAdminDate.Value.Date,
                    NextReminderDate = dtpNextDate.Value.Date,
                    DoctorName = cboDoctor.SelectedItem?.ToString() ?? string.Empty,
                    Status = cboStatus.SelectedItem?.ToString() ?? "Đã tiêm"
                });
            }
            else
            {
                existing.PetId = petId;
                existing.VaccineName = cboVaccine.Text.Trim();
                existing.DoseNumber = cboDose.SelectedItem?.ToString() ?? "Mũi 1";
                existing.AdministeredDate = dtpAdminDate.Value.Date;
                existing.NextReminderDate = dtpNextDate.Value.Date;
                existing.DoctorName = cboDoctor.SelectedItem?.ToString() ?? string.Empty;
                existing.Status = cboStatus.SelectedItem?.ToString() ?? "Đã tiêm";
            }

            BindGrid();
            MessageBox.Show("Đã lưu phiếu tiêm phòng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var existing = SampleDataStore.Vaccinations.FirstOrDefault(v => v.Id == txtId.Text.Trim());
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa phiếu tiêm {existing.Id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Vaccinations.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }
    }
}

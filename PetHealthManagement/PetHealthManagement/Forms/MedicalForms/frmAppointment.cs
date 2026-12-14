using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.MedicalForms
{
    public partial class frmAppointment : Form
    {
        private bool _isLoading;
        public event Action<string>? StartExaminationRequested;

        public frmAppointment()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvAppointments);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnDelete);
            AppTheme.StyleSecondaryButton(btnStartExam);
        }

        private void frmAppointment_Load(object? sender, EventArgs e)
        {
            cboStatusFilter.SelectedIndex = 0;
            cboPet.DataSource = SampleDataStore.Pets
                .Select(p => new { p.Id, Display = $"{p.Name} ({p.Id}) - {SampleDataStore.GetOwnerName(p.OwnerId)}" })
                .ToList();
            cboPet.DisplayMember = "Display";
            cboPet.ValueMember = "Id";

            cboDoctor.DataSource = SampleDataStore.Doctors.ToList();
            BindGrid();
            PrepareNewEntry();
        }

        private void BindGrid()
        {
            _isLoading = true;
            string statusFilter = cboStatusFilter.SelectedItem?.ToString() ?? "Tất cả trạng thái";
            DateTime selectedDate = calAppointments.SelectionStart.Date;

            var list = SampleDataStore.Appointments.Where(a =>
                (statusFilter == "Tất cả trạng thái" || a.Status == statusFilter) &&
                (!chkFilterByDate.Checked || a.AppointmentTime.Date == selectedDate))
                .OrderBy(a => a.AppointmentTime)
                .ToList();

            dgvAppointments.Columns.Clear();
            dgvAppointments.Columns.Add("Id", "Mã");
            dgvAppointments.Columns.Add("Time", "Thời gian");
            dgvAppointments.Columns.Add("Pet", "Thú cưng");
            dgvAppointments.Columns.Add("Doctor", "Bác sĩ");
            dgvAppointments.Columns.Add("Service", "Dịch vụ");
            dgvAppointments.Columns.Add("Status", "Trạng thái");

            foreach (var a in list)
            {
                dgvAppointments.Rows.Add(
                    a.Id,
                    a.AppointmentTime.ToString("dd/MM HH:mm"),
                    SampleDataStore.GetPetName(a.PetId),
                    a.DoctorName,
                    a.ServiceName,
                    a.Status);
            }

            lblListTitle.Text = $"Danh sách lịch hẹn ({list.Count})";
            _isLoading = false;
        }

        private void dgvAppointments_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvAppointments.CurrentRow == null) return;
            string? id = dgvAppointments.CurrentRow.Cells["Id"].Value?.ToString();
            var appt = SampleDataStore.Appointments.FirstOrDefault(a => a.Id == id);
            if (appt == null) return;

            errProvider.Clear();
            txtId.Text = appt.Id;
            cboPet.SelectedValue = appt.PetId;
            cboDoctor.SelectedItem = appt.DoctorName;
            dtpDate.Value = appt.AppointmentTime.Date;
            dtpTime.Value = appt.AppointmentTime;
            cboService.SelectedItem = appt.ServiceName;
            cboStatus.SelectedItem = appt.Status;
            txtNote.Text = appt.Note;
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void calAppointments_DateChanged(object? sender, DateRangeEventArgs e) => BindGrid();

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvAppointments.ClearSelection();
            txtId.Text = SampleDataStore.GenerateNextAppointmentId();
            if (cboPet.Items.Count > 0) cboPet.SelectedIndex = 0;
            if (cboDoctor.Items.Count > 0) cboDoctor.SelectedIndex = 0;
            dtpDate.Value = calAppointments.SelectionStart.Date;
            dtpTime.Value = DateTime.Today.AddHours(9);
            cboService.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            txtNote.Clear();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            if (cboPet.SelectedValue is not string petId)
            {
                errProvider.SetError(cboPet, "Vui lòng chọn thú cưng.");
                return;
            }

            DateTime apptTime = dtpDate.Value.Date + dtpTime.Value.TimeOfDay;
            var existing = SampleDataStore.Appointments.FirstOrDefault(a => a.Id == txtId.Text.Trim());
            if (existing == null)
            {
                SampleDataStore.Appointments.Add(new AppointmentModel
                {
                    Id = txtId.Text.Trim(),
                    PetId = petId,
                    DoctorName = cboDoctor.SelectedItem?.ToString() ?? string.Empty,
                    AppointmentTime = apptTime,
                    ServiceName = cboService.SelectedItem?.ToString() ?? "Khám tổng quát",
                    Status = cboStatus.SelectedItem?.ToString() ?? "Chờ khám",
                    Note = txtNote.Text.Trim()
                });
            }
            else
            {
                existing.PetId = petId;
                existing.DoctorName = cboDoctor.SelectedItem?.ToString() ?? string.Empty;
                existing.AppointmentTime = apptTime;
                existing.ServiceName = cboService.SelectedItem?.ToString() ?? "Khám tổng quát";
                existing.Status = cboStatus.SelectedItem?.ToString() ?? "Chờ khám";
                existing.Note = txtNote.Text.Trim();
            }

            BindGrid();
            MessageBox.Show("Đã lưu lịch hẹn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var existing = SampleDataStore.Appointments.FirstOrDefault(a => a.Id == txtId.Text.Trim());
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa lịch hẹn {existing.Id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SampleDataStore.Appointments.Remove(existing);
                BindGrid();
                PrepareNewEntry();
            }
        }

        private void btnStartExam_Click(object? sender, EventArgs e)
        {
            if (cboPet.SelectedValue is string petId)
            {
                StartExaminationRequested?.Invoke(petId);
            }
        }
    }
}

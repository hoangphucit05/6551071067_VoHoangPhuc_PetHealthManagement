using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.MedicalForms
{
    public partial class frmMedicalRecord : Form
    {
        private bool _isLoading;

        public frmMedicalRecord()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlDetailCard);
            AppTheme.StyleDataGridView(dgvRecords);
            AppTheme.StylePrimaryButton(btnFilter);
        }

        private void frmMedicalRecord_Load(object? sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddMonths(-3);
            dtpTo.Value = DateTime.Today.AddDays(1);
            BindGrid();
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void BindGrid()
        {
            _isLoading = true;
            string keyword = txtSearch.Text.Trim();
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1);

            var list = SampleDataStore.MedicalRecords.Where(r =>
                r.ExamDate >= from && r.ExamDate < to &&
                (string.IsNullOrEmpty(keyword) ||
                 r.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 r.Diagnosis.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 SampleDataStore.GetPetName(r.PetId).Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(r => r.ExamDate)
                .ToList();

            dgvRecords.Columns.Clear();
            dgvRecords.Columns.Add("Id", "Mã BA");
            dgvRecords.Columns.Add("Date", "Ngày khám");
            dgvRecords.Columns.Add("Pet", "Thú cưng");
            dgvRecords.Columns.Add("Doctor", "Bác sĩ");
            dgvRecords.Columns.Add("Diagnosis", "Chẩn đoán");
            dgvRecords.Columns.Add("Services", "Dịch vụ chỉ định");

            foreach (var r in list)
            {
                dgvRecords.Rows.Add(
                    r.Id,
                    r.ExamDate.ToString("dd/MM/yyyy HH:mm"),
                    SampleDataStore.GetPetName(r.PetId),
                    r.DoctorName,
                    r.Diagnosis,
                    r.Services);
            }

            lblListTitle.Text = $"Danh sách hồ sơ bệnh án ({list.Count})";
            _isLoading = false;

            if (dgvRecords.Rows.Count > 0)
            {
                dgvRecords.Rows[0].Selected = true;
                ShowSelectedDetail();
            }
            else
            {
                rtbDetail.Text = "Chưa có dữ liệu bệnh án phù hợp.";
            }
        }

        private void dgvRecords_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_isLoading) ShowSelectedDetail();
        }

        private void ShowSelectedDetail()
        {
            if (dgvRecords.CurrentRow == null) return;
            string? id = dgvRecords.CurrentRow.Cells["Id"].Value?.ToString();
            var r = SampleDataStore.MedicalRecords.FirstOrDefault(x => x.Id == id);
            if (r == null) return;

            rtbDetail.Text =
                $"MÃ BỆNH ÁN: {r.Id}    |    NGÀY KHÁM: {r.ExamDate:dd/MM/yyyy HH:mm}    |    BÁC SĨ: {r.DoctorName}\r\n" +
                $"THÚ CƯNG: {SampleDataStore.GetPetName(r.PetId)} ({r.PetId})    |    " +
                $"SINH HIỆU: Cân nặng {r.WeightKg:0.0} kg • Nhiệt độ {r.TemperatureC:0.0}°C • Nhịp tim {r.HeartRate} bpm\r\n" +
                $"--------------------------------------------------------------------------------\r\n" +
                $"• Triệu chứng: {r.Symptoms}\r\n" +
                $"• Chẩn đoán: {r.Diagnosis}\r\n" +
                $"• Dịch vụ chỉ định: {r.Services}\r\n" +
                $"• Hướng điều trị & Dặn dò: {r.TreatmentPlan}";
        }
    }
}

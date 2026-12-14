using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.MedicalForms
{
    public partial class frmExamination : Form
    {
        private readonly string? _initialPetId;
        public event Action<string>? OpenPrescriptionRequested;

        public frmExamination(string? petId = null)
        {
            _initialPetId = petId;
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlIntakeCard);
            AppTheme.ApplyCardStyle(pnlDiagnosisCard);
            AppTheme.StylePrimaryButton(btnSaveRecord);
            AppTheme.StylePrimaryButton(btnGoPrescription);
            AppTheme.StyleSecondaryButton(btnReset);
        }

        private void frmExamination_Load(object? sender, EventArgs e)
        {
            cboPet.DataSource = SampleDataStore.Pets
                .Select(p => new { p.Id, Display = $"{p.Name} ({p.Id}) - {p.Breed}" })
                .ToList();
            cboPet.DisplayMember = "Display";
            cboPet.ValueMember = "Id";

            cboDoctor.DataSource = SampleDataStore.Doctors.ToList();

            if (!string.IsNullOrEmpty(_initialPetId))
            {
                cboPet.SelectedValue = _initialPetId;
            }

            PrepareNewExam();
        }

        private void cboPet_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboPet.SelectedValue is not string petId) return;
            var pet = SampleDataStore.Pets.FirstOrDefault(p => p.Id == petId);
            if (pet == null) return;

            nudWeight.Value = Math.Clamp(pet.WeightKg, nudWeight.Minimum, nudWeight.Maximum);
            lblPetSummary.Text =
                $"Chủ nuôi: {SampleDataStore.GetOwnerName(pet.OwnerId)} • Loài: {pet.Species} ({pet.Breed})\r\n" +
                $"Dị ứng / Lưu ý: {(string.IsNullOrWhiteSpace(pet.Allergies) ? "Không" : pet.Allergies)}";
        }

        private void btnReset_Click(object? sender, EventArgs e) => PrepareNewExam();

        private void PrepareNewExam()
        {
            errProvider.Clear();
            txtRecordId.Text = SampleDataStore.GenerateNextRecordId();
            dtpExamDate.Value = DateTime.Now;
            rtbSymptoms.Clear();
            txtDiagnosis.Clear();
            rtbTreatment.Clear();
            for (int i = 0; i < clbServices.Items.Count; i++)
            {
                clbServices.SetItemChecked(i, i == 0);
            }
        }

        private bool SaveCurrentRecord()
        {
            errProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(rtbSymptoms.Text))
            {
                errProvider.SetError(rtbSymptoms, "Vui lòng nhập triệu chứng lâm sàng.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                errProvider.SetError(txtDiagnosis, "Vui lòng nhập chẩn đoán.");
                valid = false;
            }
            if (cboPet.SelectedValue is not string petId) valid = false;
            if (!valid) return false;

            string selectedServices = string.Join(", ", clbServices.CheckedItems.Cast<string>());
            string recordId = txtRecordId.Text.Trim();
            var existing = SampleDataStore.MedicalRecords.FirstOrDefault(r => r.Id == recordId);

            if (existing == null)
            {
                SampleDataStore.MedicalRecords.Add(new MedicalRecordModel
                {
                    Id = recordId,
                    PetId = cboPet.SelectedValue!.ToString()!,
                    DoctorName = cboDoctor.SelectedItem?.ToString() ?? string.Empty,
                    ExamDate = dtpExamDate.Value,
                    WeightKg = nudWeight.Value,
                    TemperatureC = nudTemp.Value,
                    HeartRate = (int)nudHeartRate.Value,
                    Symptoms = rtbSymptoms.Text.Trim(),
                    Diagnosis = txtDiagnosis.Text.Trim(),
                    TreatmentPlan = rtbTreatment.Text.Trim(),
                    Services = selectedServices
                });
            }
            else
            {
                existing.WeightKg = nudWeight.Value;
                existing.TemperatureC = nudTemp.Value;
                existing.HeartRate = (int)nudHeartRate.Value;
                existing.Symptoms = rtbSymptoms.Text.Trim();
                existing.Diagnosis = txtDiagnosis.Text.Trim();
                existing.TreatmentPlan = rtbTreatment.Text.Trim();
                existing.Services = selectedServices;
            }

            return true;
        }

        private void btnSaveRecord_Click(object? sender, EventArgs e)
        {
            if (!SaveCurrentRecord()) return;
            MessageBox.Show("Đã lưu hồ sơ khám bệnh thành công.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGoPrescription_Click(object? sender, EventArgs e)
        {
            if (cboPet.SelectedValue is string petId)
            {
                if (!string.IsNullOrWhiteSpace(rtbSymptoms.Text) && !string.IsNullOrWhiteSpace(txtDiagnosis.Text))
                {
                    SaveCurrentRecord();
                }
                OpenPrescriptionRequested?.Invoke(petId);
            }
        }
    }
}

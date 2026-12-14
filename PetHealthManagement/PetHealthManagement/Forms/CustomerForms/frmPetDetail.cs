using System.Drawing.Drawing2D;
using PetHealthManagement.Data;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.CustomerForms
{
    public partial class frmPetDetail : Form
    {
        private string _selectedPetId;
        private PetModel? _currentPet;
        private readonly PetRepository _petRepository = new();
        private readonly OwnerRepository _ownerRepository = new();

        public event Action? BackToPetListRequested;

        public frmPetDetail(string? petId = null)
        {
            _selectedPetId = petId ?? string.Empty;
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlPetCard);
            AppTheme.ApplyCardStyle(pnlOwnerCard);
            AppTheme.ApplyCardStyle(pnlTabsCard);
            AppTheme.StyleSecondaryButton(btnBackToPets);

            AppTheme.StyleDataGridView(dgvMedicalHistory);
            AppTheme.StyleDataGridView(dgvVaccinationHistory);
            AppTheme.StyleDataGridView(dgvPrescriptions);
        }

        private void frmPetDetail_Load(object? sender, EventArgs e)
        {
            var pets = _petRepository.GetAll();
            cboSelectPet.DataSource = pets
                .Select(p => new { p.Id, Display = $"{p.Name} ({p.Id}) - {p.Breed}" })
                .ToList();
            cboSelectPet.DisplayMember = "Display";
            cboSelectPet.ValueMember = "Id";

            if (string.IsNullOrEmpty(_selectedPetId) && pets.Count > 0)
            {
                _selectedPetId = pets[0].Id;
            }

            if (!string.IsNullOrEmpty(_selectedPetId))
            {
                cboSelectPet.SelectedValue = _selectedPetId;
            }

            LoadPetProfile();
        }

        private void btnBackToPets_Click(object? sender, EventArgs e) => BackToPetListRequested?.Invoke();

        private void pnlWeightChart_Resize(object? sender, EventArgs e) => pnlWeightChart.Invalidate();

        private void cboSelectPet_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboSelectPet.SelectedValue is string id)
            {
                _selectedPetId = id;
                LoadPetProfile();
            }
        }

        private void LoadPetProfile()
        {
            _currentPet = _petRepository.GetById(_selectedPetId);
            if (_currentPet == null) return;

            int ageYears = Math.Max(0, DateTime.Today.Year - _currentPet.BirthDate.Year);
            lblPetName.Text = $"{_currentPet.Name} ({_currentPet.Id})";
            lblPetMeta.Text = $"{_currentPet.Species} • {_currentPet.Breed} • {_currentPet.Gender} • {ageYears} tuổi • {_currentPet.WeightKg:0.0} kg";
            lblPetMicrochip.Text = $"Microchip: {(string.IsNullOrWhiteSpace(_currentPet.Microchip) ? "Chưa gắn" : _currentPet.Microchip)} • Trạng thái: {_currentPet.Status}";

            bool hasAllergy = !string.IsNullOrWhiteSpace(_currentPet.Allergies) &&
                              !_currentPet.Allergies.Equals("Không", StringComparison.OrdinalIgnoreCase);
            lblPetAllergy.ForeColor = hasAllergy ? AppTheme.Danger : AppTheme.Success;
            lblPetAllergy.Text = hasAllergy
                ? $"Cảnh báo dị ứng: {_currentPet.Allergies}"
                : "Tiền sử dị ứng: Không có ghi nhận";

            var owner = _ownerRepository.GetById(_currentPet.OwnerId);
            if (owner != null)
            {
                lblOwnerName.Text = owner.FullName;
                lblOwnerContact.Text = $"SĐT: {owner.Phone} • Email: {owner.Email}";
                lblOwnerAddress.Text = $"Địa chỉ: {owner.Address}";
                lblOwnerGroup.Text = $"Nhóm khách hàng: {owner.CustomerGroup}";
            }

            picPetAvatar.Invalidate();
            LoadSampleHistoryTabs();
            pnlWeightChart.Invalidate();
        }

        private void LoadSampleHistoryTabs()
        {
            dgvMedicalHistory.Columns.Clear();
            dgvMedicalHistory.Columns.Add("Date", "Ngày khám");
            dgvMedicalHistory.Columns.Add("Doctor", "Bác sĩ");
            dgvMedicalHistory.Columns.Add("Symptom", "Triệu chứng");
            dgvMedicalHistory.Columns.Add("Diagnosis", "Chẩn đoán");
            dgvMedicalHistory.Columns.Add("Result", "Kết quả");
            dgvMedicalHistory.Rows.Add("15/11/2026", "BS. Trần Hoàng Nam", "Biếng ăn nhẹ, mệt mỏi", "Rối loạn tiêu hóa nhẹ", "Đã ổn định");
            dgvMedicalHistory.Rows.Add("02/09/2026", "BS. Trần Hoàng Nam", "Khám sức khỏe định kỳ", "Sức khỏe bình thường", "Tốt");

            dgvVaccinationHistory.Columns.Clear();
            dgvVaccinationHistory.Columns.Add("Date", "Ngày tiêm");
            dgvVaccinationHistory.Columns.Add("Vaccine", "Loại Vaccine");
            dgvVaccinationHistory.Columns.Add("Dose", "Mũi số");
            dgvVaccinationHistory.Columns.Add("NextDate", "Ngày nhắc lại");
            dgvVaccinationHistory.Columns.Add("Status", "Trạng thái");
            dgvVaccinationHistory.Rows.Add("10/10/2026", "Rabies (Phòng dại)", "Mũi nhắc năm", "10/10/2027", "Đã tiêm");
            dgvVaccinationHistory.Rows.Add("05/04/2026", "Vaccine 7 bệnh", "Mũi 3", "05/04/2027", "Đã tiêm");

            dgvPrescriptions.Columns.Clear();
            dgvPrescriptions.Columns.Add("Date", "Ngày kê");
            dgvPrescriptions.Columns.Add("Code", "Mã đơn");
            dgvPrescriptions.Columns.Add("Medicine", "Thuốc chính");
            dgvPrescriptions.Columns.Add("Dosage", "Liều dùng");
            dgvPrescriptions.Columns.Add("Doctor", "Bác sĩ kê");
            dgvPrescriptions.Rows.Add("15/11/2026", "DT-2026-089", "Men tiêu hóa Bio-Pet", "1 gói x 2 lần/ngày (5 ngày)", "BS. Trần Hoàng Nam");
        }

        private void picPetAvatar_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var bgBrush = new SolidBrush(AppTheme.PrimaryLight);
            e.Graphics.FillEllipse(bgBrush, 2, 2, 74, 74);

            string name = _currentPet?.Name ?? "TC";
            string initials = name[..Math.Min(2, name.Length)].ToUpperInvariant();
            using var textBrush = new SolidBrush(AppTheme.PrimaryDark);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(initials, AppTheme.FontKpiValue, textBrush, new RectangleF(0, 0, 78, 78), sf);
        }

        private void pnlWeightChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float baseWeight = (float)(_currentPet?.WeightKg ?? 5.0m);
            float[] weights =
            {
                Math.Max(1f, baseWeight - 0.8f),
                Math.Max(1f, baseWeight - 0.5f),
                Math.Max(1f, baseWeight - 0.3f),
                Math.Max(1f, baseWeight - 0.1f),
                baseWeight,
                baseWeight + 0.1f
            };
            string[] months = { "T7", "T8", "T9", "T10", "T11", "T12" };

            int left = 48;
            int top = 24;
            int right = pnlWeightChart.Width - 28;
            int bottom = pnlWeightChart.Height - 36;
            int w = right - left;
            int h = bottom - top;
            if (w <= 60 || h <= 60) return;

            float maxW = weights.Max() + 1.5f;
            float minW = Math.Max(0f, weights.Min() - 1.5f);

            using var gridPen = new Pen(Color.FromArgb(235, 240, 245), 1);
            using var labelBrush = new SolidBrush(AppTheme.TextSecondary);
            for (int i = 0; i <= 4; i++)
            {
                int y = bottom - (int)(h * (i / 4f));
                float val = minW + (maxW - minW) * (i / 4f);
                g.DrawLine(gridPen, left, y, right, y);
                g.DrawString($"{val:0.0} kg", AppTheme.FontSmall, labelBrush, 2, y - 7);
            }

            var points = new PointF[weights.Length];
            for (int i = 0; i < weights.Length; i++)
            {
                float x = left + w * (i / (float)(weights.Length - 1));
                float y = bottom - h * ((weights[i] - minW) / (maxW - minW));
                points[i] = new PointF(x, y);
            }

            using var linePen = new Pen(AppTheme.Primary, 3);
            g.DrawLines(linePen, points);

            using var pointBrush = new SolidBrush(AppTheme.PrimaryDark);
            using var sf = new StringFormat { Alignment = StringAlignment.Center };
            for (int i = 0; i < points.Length; i++)
            {
                g.FillEllipse(pointBrush, points[i].X - 4, points[i].Y - 4, 8, 8);
                g.DrawString(months[i], AppTheme.FontSmall, labelBrush, points[i].X, bottom + 8, sf);
                g.DrawString($"{weights[i]:0.0}", AppTheme.FontSmall, pointBrush, points[i].X, points[i].Y - 20, sf);
            }
        }
    }
}

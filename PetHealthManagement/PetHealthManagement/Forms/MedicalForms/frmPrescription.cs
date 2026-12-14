using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.MedicalForms
{
    public partial class frmPrescription : Form
    {
        private readonly string? _initialPetId;
        private readonly List<PrescriptionItemModel> _currentItems = new();

        public frmPrescription(string? petId = null)
        {
            _initialPetId = petId;
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlEntryCard);
            AppTheme.ApplyCardStyle(pnlGridCard);
            AppTheme.StyleDataGridView(dgvItems);
            AppTheme.StylePrimaryButton(btnAddItem);
            AppTheme.StylePrimaryButton(btnSavePrescription);
            AppTheme.StyleSecondaryButton(btnNew);
            AppTheme.StyleSecondaryButton(btnRemoveItem);
        }

        private void frmPrescription_Load(object? sender, EventArgs e)
        {
            cboPet.DataSource = SampleDataStore.Pets
                .Select(p => new { p.Id, Display = $"{p.Name} ({p.Id})" })
                .ToList();
            cboPet.DisplayMember = "Display";
            cboPet.ValueMember = "Id";

            cboDoctor.DataSource = SampleDataStore.Doctors.ToList();
            cboMedicine.DataSource = SampleDataStore.QuickMedicines
                .Select(m => m.Name)
                .ToList();

            if (!string.IsNullOrEmpty(_initialPetId))
            {
                cboPet.SelectedValue = _initialPetId;
            }

            PrepareNewPrescription();
        }

        private void cboMedicine_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string? name = cboMedicine.SelectedItem?.ToString();
            var med = SampleDataStore.QuickMedicines.FirstOrDefault(m => m.Name == name);
            if (!string.IsNullOrEmpty(med.Name))
            {
                lblStockInfo.Text = $"Tồn kho: {med.Stock} {med.Unit} • Đơn giá: {med.Price:N0} đ";
            }
        }

        private void btnNew_Click(object? sender, EventArgs e) => PrepareNewPrescription();

        private void PrepareNewPrescription()
        {
            errProvider.Clear();
            txtPrescriptionId.Text = SampleDataStore.GenerateNextPrescriptionId();
            _currentItems.Clear();
            txtDosage.Text = "1 viên x 2 lần/ngày sau ăn";
            BindItemsGrid();
        }

        private void btnAddItem_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            if (string.IsNullOrWhiteSpace(txtDosage.Text))
            {
                errProvider.SetError(txtDosage, "Vui lòng nhập liều dùng.");
                return;
            }

            string? medName = cboMedicine.SelectedItem?.ToString();
            var med = SampleDataStore.QuickMedicines.FirstOrDefault(m => m.Name == medName);
            if (string.IsNullOrEmpty(med.Name)) return;

            _currentItems.Add(new PrescriptionItemModel
            {
                MedicineName = med.Name,
                Unit = med.Unit,
                Quantity = (int)nudQuantity.Value,
                Days = (int)nudDays.Value,
                Dosage = txtDosage.Text.Trim(),
                UnitPrice = med.Price
            });

            BindItemsGrid();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;
            int idx = dgvItems.CurrentRow.Index;
            if (idx >= 0 && idx < _currentItems.Count)
            {
                _currentItems.RemoveAt(idx);
                BindItemsGrid();
            }
        }

        private void BindItemsGrid()
        {
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add("Medicine", "Tên thuốc");
            dgvItems.Columns.Add("Unit", "ĐVT");
            dgvItems.Columns.Add("Qty", "SL");
            dgvItems.Columns.Add("Days", "Số ngày");
            dgvItems.Columns.Add("Dosage", "Liều dùng");
            dgvItems.Columns.Add("Price", "Đơn giá");
            dgvItems.Columns.Add("Total", "Thành tiền");

            foreach (var item in _currentItems)
            {
                dgvItems.Rows.Add(
                    item.MedicineName,
                    item.Unit,
                    item.Quantity,
                    item.Days,
                    item.Dosage,
                    $"{item.UnitPrice:N0} đ",
                    $"{item.LineTotal:N0} đ");
            }

            decimal total = _currentItems.Sum(i => i.LineTotal);
            lblTotalAmount.Text = $"Tổng tiền thuốc: {total:N0} đ";
        }

        private void btnSavePrescription_Click(object? sender, EventArgs e)
        {
            if (_currentItems.Count == 0)
            {
                MessageBox.Show("Đơn thuốc chưa có thuốc nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboPet.SelectedValue is not string petId) return;

            SampleDataStore.Prescriptions.Add(new PrescriptionModel
            {
                Id = txtPrescriptionId.Text.Trim(),
                PetId = petId,
                DoctorName = cboDoctor.SelectedItem?.ToString() ?? string.Empty,
                CreatedDate = DateTime.Now,
                Items = _currentItems.ToList()
            });

            MessageBox.Show($"Đã lưu đơn thuốc {txtPrescriptionId.Text} thành công.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            PrepareNewPrescription();
        }
    }
}

using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.InventoryForms
{
    public partial class frmImportMedicine : Form
    {
        private readonly List<ImportItemModel> _items = new();

        public frmImportMedicine()
        {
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
            AppTheme.StylePrimaryButton(btnConfirmImport);
            AppTheme.StyleSecondaryButton(btnNewReceipt);
            AppTheme.StyleSecondaryButton(btnRemoveItem);
        }

        private void frmImportMedicine_Load(object? sender, EventArgs e)
        {
            cboSupplier.DataSource = SampleDataStore.Suppliers.Where(s => s.IsActive).ToList();
            cboSupplier.DisplayMember = nameof(SupplierModel.Name);
            cboSupplier.ValueMember = nameof(SupplierModel.Id);

            cboMedicine.DataSource = SampleDataStore.Medicines.ToList();
            cboMedicine.DisplayMember = nameof(MedicineModel.Name);
            cboMedicine.ValueMember = nameof(MedicineModel.Id);

            PrepareNewReceipt();
        }

        private void cboMedicine_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboMedicine.SelectedItem is MedicineModel med)
            {
                nudImportPrice.Value = med.ImportPrice;
                dtpExpiry.Value = DateTime.Today.AddMonths(12);
            }
        }

        private void btnNewReceipt_Click(object? sender, EventArgs e) => PrepareNewReceipt();

        private void PrepareNewReceipt()
        {
            errProvider.Clear();
            txtReceiptId.Text = SampleDataStore.GenerateNextImportId();
            dtpImportDate.Value = DateTime.Today;
            txtBatch.Text = $"LOT-{DateTime.Today:yyMM}";
            _items.Clear();
            BindItemsGrid();
        }

        private void btnAddItem_Click(object? sender, EventArgs e)
        {
            if (cboMedicine.SelectedItem is not MedicineModel med) return;

            _items.Add(new ImportItemModel
            {
                MedicineId = med.Id,
                MedicineName = med.Name,
                BatchNumber = string.IsNullOrWhiteSpace(txtBatch.Text) ? "LOT-01" : txtBatch.Text.Trim(),
                ExpiryDate = dtpExpiry.Value.Date,
                Quantity = (int)nudQty.Value,
                ImportPrice = nudImportPrice.Value
            });

            BindItemsGrid();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;
            int idx = dgvItems.CurrentRow.Index;
            if (idx >= 0 && idx < _items.Count)
            {
                _items.RemoveAt(idx);
                BindItemsGrid();
            }
        }

        private void BindItemsGrid()
        {
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add("Medicine", "Tên thuốc");
            dgvItems.Columns.Add("Batch", "Số lô");
            dgvItems.Columns.Add("Expiry", "Hạn dùng");
            dgvItems.Columns.Add("Qty", "Số lượng");
            dgvItems.Columns.Add("Price", "Đơn giá nhập");
            dgvItems.Columns.Add("Total", "Thành tiền");

            foreach (var item in _items)
            {
                dgvItems.Rows.Add(
                    item.MedicineName,
                    item.BatchNumber,
                    item.ExpiryDate.ToString("dd/MM/yyyy"),
                    item.Quantity,
                    $"{item.ImportPrice:N0} đ",
                    $"{item.LineTotal:N0} đ");
            }

            lblTotalAmount.Text = $"Tổng tiền nhập: {_items.Sum(i => i.LineTotal):N0} đ";
        }

        private void btnConfirmImport_Click(object? sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có mặt hàng nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboSupplier.SelectedValue is not string supplierId) return;

            SampleDataStore.ImportReceipts.Add(new ImportReceiptModel
            {
                Id = txtReceiptId.Text.Trim(),
                SupplierId = supplierId,
                ImportDate = dtpImportDate.Value,
                Items = _items.ToList()
            });

            foreach (var item in _items)
            {
                var med = SampleDataStore.Medicines.FirstOrDefault(m => m.Id == item.MedicineId);
                if (med != null)
                {
                    med.StockQuantity += item.Quantity;
                    med.ImportPrice = item.ImportPrice;
                    med.ExpiryDate = item.ExpiryDate;
                }
            }

            MessageBox.Show($"Đã xác nhận nhập kho phiếu {txtReceiptId.Text} và cập nhật tồn kho.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            PrepareNewReceipt();
        }
    }
}

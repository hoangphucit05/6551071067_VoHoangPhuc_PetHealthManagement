using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.FinanceForms
{
    public partial class frmInvoice : Form
    {
        private bool _isLoading;
        private List<InvoiceItemModel> _currentItems = new();
        public event Action<string>? OpenPaymentRequested;

        public frmInvoice()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlDetailCard);
            AppTheme.StyleDataGridView(dgvInvoices);
            AppTheme.StyleDataGridView(dgvInvoiceItems);
            AppTheme.StylePrimaryButton(btnNewInvoice);
            AppTheme.StylePrimaryButton(btnSaveInvoice);
            AppTheme.StylePrimaryButton(btnPayNow);
            AppTheme.StyleSecondaryButton(btnAddLine);
        }

        private void frmInvoice_Load(object? sender, EventArgs e)
        {
            cboPet.DataSource = SampleDataStore.Pets
                .Select(p => new { p.Id, Display = $"{p.Name} ({p.Id}) - {SampleDataStore.GetOwnerName(p.OwnerId)}" })
                .ToList();
            cboPet.DisplayMember = "Display";
            cboPet.ValueMember = "Id";

            cboItemType.SelectedIndex = 0;
            BindInvoicesGrid();
            if (SampleDataStore.Invoices.Count > 0)
            {
                LoadInvoiceToEditor(SampleDataStore.Invoices[0]);
            }
            else
            {
                PrepareNewInvoice();
            }
        }

        private void cboItemType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            cboItem.DataSource = null;
            if (cboItemType.SelectedItem?.ToString() == "Thuốc")
            {
                cboItem.DataSource = SampleDataStore.Medicines
                    .Select(m => new { m.Name, Price = m.SellPrice, Display = $"{m.Name} ({m.SellPrice:N0} đ)" })
                    .ToList();
            }
            else
            {
                cboItem.DataSource = SampleDataStore.Services
                    .Where(s => s.IsActive)
                    .Select(s => new { s.Name, s.Price, Display = $"{s.Name} ({s.Price:N0} đ)" })
                    .ToList();
            }
            cboItem.DisplayMember = "Display";
        }

        private void BindInvoicesGrid()
        {
            _isLoading = true;
            dgvInvoices.Columns.Clear();
            dgvInvoices.Columns.Add("Id", "Mã HĐ");
            dgvInvoices.Columns.Add("Pet", "Thú cưng");
            dgvInvoices.Columns.Add("Total", "Thành tiền");
            dgvInvoices.Columns.Add("Status", "Trạng thái");

            foreach (var inv in SampleDataStore.Invoices)
            {
                dgvInvoices.Rows.Add(
                    inv.Id,
                    SampleDataStore.GetPetName(inv.PetId),
                    $"{inv.FinalAmount:N0} đ",
                    inv.Status);
            }

            lblListTitle.Text = $"Danh sách hóa đơn ({SampleDataStore.Invoices.Count})";
            _isLoading = false;
        }

        private void dgvInvoices_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvInvoices.CurrentRow == null) return;
            string? id = dgvInvoices.CurrentRow.Cells["Id"].Value?.ToString();
            var inv = SampleDataStore.Invoices.FirstOrDefault(x => x.Id == id);
            if (inv != null) LoadInvoiceToEditor(inv);
        }

        private void LoadInvoiceToEditor(InvoiceModel inv)
        {
            txtInvoiceId.Text = inv.Id;
            cboPet.SelectedValue = inv.PetId;
            nudDiscount.Value = inv.DiscountPercent;
            _currentItems = inv.Items.Select(i => new InvoiceItemModel
            {
                ItemName = i.ItemName,
                ItemType = i.ItemType,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList();
            BindItemsGrid();
        }

        private void btnNewInvoice_Click(object? sender, EventArgs e) => PrepareNewInvoice();

        private void nudDiscount_ValueChanged(object? sender, EventArgs e) => UpdateTotals();

        private void PrepareNewInvoice()
        {
            dgvInvoices.ClearSelection();
            txtInvoiceId.Text = SampleDataStore.GenerateNextInvoiceId();
            if (cboPet.Items.Count > 0) cboPet.SelectedIndex = 0;
            nudDiscount.Value = 0;
            _currentItems.Clear();
            BindItemsGrid();
        }

        private void btnAddLine_Click(object? sender, EventArgs e)
        {
            if (cboItem.SelectedItem == null) return;
            string type = cboItemType.SelectedItem?.ToString() ?? "Dịch vụ";
            string name = cboItem.SelectedItem.GetType().GetProperty("Name")?.GetValue(cboItem)?.ToString() ?? "";
            decimal price = (decimal)(cboItem.SelectedItem.GetType().GetProperty("Price")?.GetValue(cboItem) ?? 0m);

            _currentItems.Add(new InvoiceItemModel
            {
                ItemName = name,
                ItemType = type,
                Quantity = (int)nudQty.Value,
                UnitPrice = price
            });
            BindItemsGrid();
        }

        private void BindItemsGrid()
        {
            dgvInvoiceItems.Columns.Clear();
            dgvInvoiceItems.Columns.Add("Name", "Tên dịch vụ / Thuốc");
            dgvInvoiceItems.Columns.Add("Type", "Loại");
            dgvInvoiceItems.Columns.Add("Qty", "SL");
            dgvInvoiceItems.Columns.Add("Price", "Đơn giá");
            dgvInvoiceItems.Columns.Add("Total", "Thành tiền");

            foreach (var item in _currentItems)
            {
                dgvInvoiceItems.Rows.Add(
                    item.ItemName,
                    item.ItemType,
                    item.Quantity,
                    $"{item.UnitPrice:N0} đ",
                    $"{item.LineTotal:N0} đ");
            }
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal subTotal = _currentItems.Sum(i => i.LineTotal);
            decimal final = Math.Round(subTotal * (1 - nudDiscount.Value / 100m), 0);
            lblFinalAmount.Text = $"Thành tiền: {final:N0} đ";
        }

        private bool SaveCurrentInvoice()
        {
            if (_currentItems.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có mục nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cboPet.SelectedValue is not string petId) return false;

            string id = txtInvoiceId.Text.Trim();
            var existing = SampleDataStore.Invoices.FirstOrDefault(x => x.Id == id);
            if (existing == null)
            {
                SampleDataStore.Invoices.Add(new InvoiceModel
                {
                    Id = id,
                    PetId = petId,
                    CreatedDate = DateTime.Now,
                    DiscountPercent = nudDiscount.Value,
                    Status = "Chưa thanh toán",
                    Items = _currentItems.ToList()
                });
            }
            else
            {
                existing.PetId = petId;
                existing.DiscountPercent = nudDiscount.Value;
                existing.Items = _currentItems.ToList();
            }

            BindInvoicesGrid();
            return true;
        }

        private void btnSaveInvoice_Click(object? sender, EventArgs e)
        {
            if (!SaveCurrentInvoice()) return;
            MessageBox.Show($"Đã lưu hóa đơn {txtInvoiceId.Text} thành công.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPayNow_Click(object? sender, EventArgs e)
        {
            if (SaveCurrentInvoice())
            {
                OpenPaymentRequested?.Invoke(txtInvoiceId.Text.Trim());
            }
        }
    }
}

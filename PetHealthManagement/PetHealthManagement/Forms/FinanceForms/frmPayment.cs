using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.FinanceForms
{
    public partial class frmPayment : Form
    {
        private readonly string? _initialInvoiceId;
        private bool _isLoading;
        private InvoiceModel? _selectedInvoice;

        public frmPayment(string? invoiceId = null)
        {
            _initialInvoiceId = invoiceId;
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlPayCard);
            AppTheme.StyleDataGridView(dgvInvoices);
            AppTheme.StyleDataGridView(dgvPayments);
            AppTheme.StylePrimaryButton(btnConfirmPay);
        }

        private void frmPayment_Load(object? sender, EventArgs e)
        {
            cboMethod.SelectedIndex = 0;
            BindGrids();

            if (!string.IsNullOrEmpty(_initialInvoiceId))
            {
                foreach (DataGridViewRow row in dgvInvoices.Rows)
                {
                    if (row.Cells["Id"].Value?.ToString() == _initialInvoiceId)
                    {
                        row.Selected = true;
                        dgvInvoices.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                BindGrids();
            }
        }

        private void BindGrids()
        {
            _isLoading = true;

            var filtered = SampleDataStore.Invoices.Where(i =>
                rdoAll.Checked ||
                (rdoUnpaid.Checked && i.Status == "Chưa thanh toán") ||
                (rdoPaid.Checked && i.Status == "Đã thanh toán")).ToList();

            dgvInvoices.Columns.Clear();
            dgvInvoices.Columns.Add("Id", "Mã HĐ");
            dgvInvoices.Columns.Add("Date", "Ngày lập");
            dgvInvoices.Columns.Add("Pet", "Thú cưng");
            dgvInvoices.Columns.Add("Total", "Tổng tiền");
            dgvInvoices.Columns.Add("Status", "Trạng thái");

            foreach (var inv in filtered)
            {
                dgvInvoices.Rows.Add(
                    inv.Id,
                    inv.CreatedDate.ToString("dd/MM/yyyy"),
                    SampleDataStore.GetPetName(inv.PetId),
                    $"{inv.FinalAmount:N0} đ",
                    inv.Status);
            }

            dgvPayments.Columns.Clear();
            dgvPayments.Columns.Add("Id", "Mã biên lai");
            dgvPayments.Columns.Add("InvoiceId", "Mã HĐ");
            dgvPayments.Columns.Add("PaidDate", "Ngày thu");
            dgvPayments.Columns.Add("Method", "Phương thức");
            dgvPayments.Columns.Add("Amount", "Số tiền thu");

            foreach (var p in SampleDataStore.Payments.OrderByDescending(x => x.PaidDate))
            {
                dgvPayments.Rows.Add(p.Id, p.InvoiceId, p.PaidDate.ToString("dd/MM/yyyy HH:mm"), p.Method, $"{p.AmountPaid:N0} đ");
            }

            _isLoading = false;
            LoadSelectedInvoice();
        }

        private void dgvInvoices_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_isLoading) LoadSelectedInvoice();
        }

        private void LoadSelectedInvoice()
        {
            if (dgvInvoices.CurrentRow == null)
            {
                _selectedInvoice = null;
                btnConfirmPay.Enabled = false;
                return;
            }

            string? id = dgvInvoices.CurrentRow.Cells["Id"].Value?.ToString();
            _selectedInvoice = SampleDataStore.Invoices.FirstOrDefault(i => i.Id == id);
            if (_selectedInvoice == null) return;

            var pet = SampleDataStore.Pets.FirstOrDefault(p => p.Id == _selectedInvoice.PetId);
            string ownerName = pet != null ? SampleDataStore.GetOwnerName(pet.OwnerId) : "";

            lblInvoiceInfo.Text =
                $"Hóa đơn: {_selectedInvoice.Id} • Trạng thái: {_selectedInvoice.Status}\r\n" +
                $"Thú cưng: {SampleDataStore.GetPetName(_selectedInvoice.PetId)} • Chủ nuôi: {ownerName}";

            txtAmountDue.Text = $"{_selectedInvoice.FinalAmount:N0}";
            nudTendered.Value = _selectedInvoice.FinalAmount;
            btnConfirmPay.Enabled = _selectedInvoice.Status != "Đã thanh toán";
            UpdateChange();
        }

        private void nudTendered_ValueChanged(object? sender, EventArgs e) => UpdateChange();

        private void UpdateChange()
        {
            if (_selectedInvoice == null) return;
            decimal change = Math.Max(0, nudTendered.Value - _selectedInvoice.FinalAmount);
            lblChange.Text = $"Tiền thối lại: {change:N0} đ";
        }

        private void btnConfirmPay_Click(object? sender, EventArgs e)
        {
            if (_selectedInvoice == null) return;
            if (nudTendered.Value < _selectedInvoice.FinalAmount)
            {
                MessageBox.Show("Số tiền khách đưa chưa đủ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedInvoice.Status = "Đã thanh toán";
            SampleDataStore.Payments.Add(new PaymentModel
            {
                Id = SampleDataStore.GenerateNextPaymentId(),
                InvoiceId = _selectedInvoice.Id,
                PaidDate = DateTime.Now,
                Method = cboMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                AmountPaid = _selectedInvoice.FinalAmount,
                ReferenceCode = txtReference.Text.Trim(),
                Note = txtNote.Text.Trim()
            });

            MessageBox.Show($"Đã thanh toán thành công hóa đơn {_selectedInvoice.Id}.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            BindGrids();
        }
    }
}

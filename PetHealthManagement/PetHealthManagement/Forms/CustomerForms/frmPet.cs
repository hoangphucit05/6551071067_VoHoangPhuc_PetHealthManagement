using System.Drawing.Drawing2D;
using PetHealthManagement.Data;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.CustomerForms
{
    public partial class frmPet : Form
    {
        private readonly PetRepository _repository = new();
        private readonly OwnerRepository _ownerRepository = new();
        private bool _isLoadingGrid;

        public event Action<string>? OpenPetDetailRequested;

        public frmPet()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            AppTheme.ApplyHeaderBorder(pnlHeader);
            AppTheme.ApplyCardStyle(pnlListCard);
            AppTheme.ApplyCardStyle(pnlFormCard);
            AppTheme.StyleDataGridView(dgvPets);
            AppTheme.StylePrimaryButton(btnAddNew);
            AppTheme.StylePrimaryButton(btnSave);
            AppTheme.StyleSecondaryButton(btnViewDetail);
            AppTheme.StyleSecondaryButton(btnDelete);
            AppTheme.StyleSecondaryButton(btnClear);
        }

        private void frmPet_Load(object? sender, EventArgs e)
        {
            cboSpeciesFilter.SelectedIndex = 0;
            LoadOwnersCombo();
            BindGrid();
            PrepareNewEntry();
        }

        private void LoadOwnersCombo()
        {
            cboOwner.DataSource = null;
            cboOwner.DataSource = _ownerRepository.GetAll().ToList();
            cboOwner.DisplayMember = nameof(OwnerModel.FullName);
            cboOwner.ValueMember = nameof(OwnerModel.Id);
        }

        private void FilterChanged(object? sender, EventArgs e) => BindGrid();

        private void BindGrid()
        {
            _isLoadingGrid = true;
            string keyword = txtSearch.Text.Trim();
            string species = cboSpeciesFilter.SelectedItem?.ToString() ?? "Tất cả loài";
            var filtered = _repository.Search(keyword, species);

            dgvPets.Columns.Clear();
            dgvPets.Columns.Add("Id", "Mã");
            dgvPets.Columns.Add("Name", "Tên thú cưng");
            dgvPets.Columns.Add("Species", "Loài");
            dgvPets.Columns.Add("Breed", "Giống");
            dgvPets.Columns.Add("Weight", "Cân nặng");
            dgvPets.Columns.Add("Owner", "Chủ nuôi");
            dgvPets.Columns.Add("Status", "Trạng thái");

            dgvPets.Columns["Id"]!.FillWeight = 11;
            dgvPets.Columns["Name"]!.FillWeight = 17;
            dgvPets.Columns["Species"]!.FillWeight = 10;
            dgvPets.Columns["Breed"]!.FillWeight = 17;
            dgvPets.Columns["Weight"]!.FillWeight = 12;
            dgvPets.Columns["Owner"]!.FillWeight = 19;
            dgvPets.Columns["Status"]!.FillWeight = 14;

            foreach (var row in filtered)
            {
                var pet = row.Pet;
                dgvPets.Rows.Add(pet.Id, pet.Name, pet.Species, pet.Breed,
                    $"{pet.WeightKg:0.0} kg", row.OwnerName, pet.Status);
            }

            lblListTitle.Text = $"Danh sách thú cưng ({filtered.Count}) — Nhấp đúp để mở hồ sơ";
            _isLoadingGrid = false;
        }

        private void dgvPets_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingGrid || dgvPets.CurrentRow == null) return;
            string? id = dgvPets.CurrentRow.Cells["Id"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(id)) return;

            var pet = _repository.GetById(id);
            if (pet == null) return;

            errProvider.Clear();
            txtId.Text = pet.Id;
            txtName.Text = pet.Name;
            cboSpecies.SelectedItem = pet.Species;
            txtBreed.Text = pet.Breed;
            cboGender.SelectedItem = pet.Gender;
            dtpBirthDate.Value = pet.BirthDate;
            nudWeight.Value = Math.Clamp(pet.WeightKg, nudWeight.Minimum, nudWeight.Maximum);
            cboStatus.SelectedItem = pet.Status;
            cboOwner.SelectedValue = pet.OwnerId;
            txtMicrochip.Text = pet.Microchip;
            txtAllergies.Text = pet.Allergies;
            picPetAvatar.Invalidate();
        }

        private void btnAddNew_Click(object? sender, EventArgs e) => PrepareNewEntry();

        private void PrepareNewEntry()
        {
            errProvider.Clear();
            dgvPets.ClearSelection();
            txtId.Text = _repository.GenerateNextId();
            txtName.Clear();
            cboSpecies.SelectedIndex = 0;
            txtBreed.Clear();
            cboGender.SelectedIndex = 0;
            dtpBirthDate.Value = DateTime.Today.AddYears(-1);
            nudWeight.Value = 4.0m;
            cboStatus.SelectedIndex = 0;
            if (cboOwner.Items.Count > 0) cboOwner.SelectedIndex = 0;
            txtMicrochip.Clear();
            txtAllergies.Text = "Không";
            picPetAvatar.Invalidate();
            txtName.Focus();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errProvider.SetError(txtName, "Vui lòng nhập tên thú cưng.");
                valid = false;
            }
            if (cboOwner.SelectedValue == null)
            {
                errProvider.SetError(cboOwner, "Vui lòng chọn chủ nuôi.");
                valid = false;
            }
            if (dtpBirthDate.Value.Date > DateTime.Today)
            {
                errProvider.SetError(dtpBirthDate, "Ngày sinh không được ở tương lai.");
                valid = false;
            }
            if (!valid) return;

            try
            {
                _repository.Upsert(new PetModel
                {
                    Id = txtId.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    Species = cboSpecies.SelectedItem?.ToString() ?? "Chó",
                    Breed = txtBreed.Text.Trim(),
                    Gender = cboGender.SelectedItem?.ToString() ?? "Đực",
                    BirthDate = dtpBirthDate.Value.Date,
                    WeightKg = nudWeight.Value,
                    Status = cboStatus.SelectedItem?.ToString() ?? "Đang theo dõi",
                    OwnerId = cboOwner.SelectedValue!.ToString()!,
                    Microchip = txtMicrochip.Text.Trim(),
                    Allergies = txtAllergies.Text.Trim()
                });
                SqliteDb.LoadAll();
                LoadOwnersCombo();
                BindGrid();
                MessageBox.Show("Đã lưu thông tin thú cưng thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            var existing = _repository.GetById(id);
            if (existing == null) return;

            if (MessageBox.Show($"Xác nhận xóa hồ sơ thú cưng \"{existing.Name}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _repository.Delete(id);
                SqliteDb.LoadAll();
                BindGrid();
                PrepareNewEntry();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewDetail_Click(object? sender, EventArgs e) => OpenSelectedPetDetail();

        private void dgvPets_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => OpenSelectedPetDetail();

        private void OpenSelectedPetDetail()
        {
            string? petId = dgvPets.CurrentRow?.Cells["Id"].Value?.ToString();
            if (string.IsNullOrEmpty(petId)) petId = _repository.GetFirstId();
            if (string.IsNullOrEmpty(petId)) return;
            OpenPetDetailRequested?.Invoke(petId);
        }

        private void picPetAvatar_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var bgBrush = new SolidBrush(AppTheme.PrimaryLight);
            e.Graphics.FillEllipse(bgBrush, 1, 1, 51, 51);

            string text = string.IsNullOrWhiteSpace(txtName.Text)
                ? "TC"
                : txtName.Text.Trim()[..Math.Min(2, txtName.Text.Trim().Length)].ToUpperInvariant();

            using var textBrush = new SolidBrush(AppTheme.PrimaryDark);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(text, AppTheme.FontSectionTitle, textBrush, new RectangleF(0, 0, 53, 53), sf);
        }
    }
}

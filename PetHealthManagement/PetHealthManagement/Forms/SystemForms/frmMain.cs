using System.Drawing.Drawing2D;
using PetHealthManagement.Forms.CustomerForms;
using PetHealthManagement.Forms.MedicalForms;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.SystemForms
{
    public partial class frmMain : Form
    {
        private readonly List<Button> _menuButtons = new();
        private Button? _activeButton;
        private Form? _currentChildForm;

        private sealed record NavItem(string Key, string Label, string Group, string PhaseHint);

        private static readonly NavItem[] NavigationItems =
        {
            new("frmDashboard", "Tổng quan", "HỆ THỐNG", "Phiên 1"),

            new("frmOwner", "Chủ nuôi", "KHÁCH HÀNG & THÚ CƯNG", "Phiên 2"),
            new("frmPet", "Thú cưng", "KHÁCH HÀNG & THÚ CƯNG", "Phiên 2"),
            new("frmPetDetail", "Hồ sơ thú cưng", "KHÁCH HÀNG & THÚ CƯNG", "Phiên 2"),

            new("frmAppointment", "Lịch hẹn", "KHÁM CHỮA BỆNH", "Phiên 3"),
            new("frmExamination", "Tiếp nhận & Khám", "KHÁM CHỮA BỆNH", "Phiên 3"),
            new("frmMedicalRecord", "Hồ sơ bệnh án", "KHÁM CHỮA BỆNH", "Phiên 3"),
            new("frmVaccination", "Tiêm phòng", "KHÁM CHỮA BỆNH", "Phiên 3"),
            new("frmPrescription", "Kê đơn thuốc", "KHÁM CHỮA BỆNH", "Phiên 3"),

            new("frmCategoryMedicine", "Danh mục thuốc", "THUỐC & KHO", "Phiên 4"),
            new("frmSupplier", "Nhà cung cấp", "THUỐC & KHO", "Phiên 4"),
            new("frmMedicine", "Quản lý thuốc", "THUỐC & KHO", "Phiên 4"),
            new("frmImportMedicine", "Nhập kho thuốc", "THUỐC & KHO", "Phiên 4"),
            new("frmInventory", "Tồn kho & Cảnh báo", "THUỐC & KHO", "Phiên 4"),

            new("frmService", "Dịch vụ thú y", "TÀI CHÍNH", "Phiên 5"),
            new("frmInvoice", "Hóa đơn", "TÀI CHÍNH", "Phiên 5"),
            new("frmPayment", "Thanh toán", "TÀI CHÍNH", "Phiên 5"),

            new("frmEmployee", "Nhân viên", "QUẢN TRỊ & BÁO CÁO", "Phiên 6"),
            new("frmDoctor", "Bác sĩ thú y", "QUẢN TRỊ & BÁO CÁO", "Phiên 6"),
            new("frmAccount", "Tài khoản & Phân quyền", "QUẢN TRỊ & BÁO CÁO", "Phiên 6"),
            new("frmReport", "Báo cáo thống kê", "QUẢN TRỊ & BÁO CÁO", "Phiên 6"),
        };

        public bool IsLoggedOut { get; private set; }

        public frmMain()
        {
            InitializeComponent();
            AppTheme.ApplyHeaderBorder(pnlTopBar);
            BuildSidebarMenu();
        }

        private void frmMain_Load(object? sender, EventArgs e)
        {
            if (UserSession.IsAuthenticated)
            {
                lblUserName.Text = UserSession.FullName;
                lblUserRole.Text = UserSession.Role;
                tsslStatus.Text = $"Đang đăng nhập: {UserSession.FullName} ({UserSession.Role})";
            }

            UpdateClock();
            NavigateTo("frmDashboard");
        }

        private void BuildSidebarMenu()
        {
            pnlMenu.SuspendLayout();
            pnlMenu.Controls.Clear();
            _menuButtons.Clear();

            // Thêm theo thứ tự ngược để Dock = Top xếp từ trên xuống dưới
            var grouped = NavigationItems.GroupBy(x => x.Group).Reverse();
            foreach (var group in grouped)
            {
                foreach (var item in group.Reverse())
                {
                    var btn = new Button
                    {
                        Dock = DockStyle.Top,
                        Height = 38,
                        Text = $"  {item.Label}",
                        Tag = item,
                        Name = $"nav_{item.Key}"
                    };
                    AppTheme.StyleSidebarButton(btn, false);
                    btn.Click += MenuButton_Click;
                    pnlMenu.Controls.Add(btn);
                    _menuButtons.Add(btn);
                }

                var lblGroup = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 28,
                    Text = group.Key,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = AppTheme.SidebarGroupText,
                    Padding = new Padding(14, 10, 0, 2),
                    BackColor = AppTheme.SidebarBg
                };
                pnlMenu.Controls.Add(lblGroup);
            }

            pnlMenu.ResumeLayout();
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is NavItem item)
            {
                NavigateTo(item.Key);
            }
        }

        public void NavigateTo(string formKey, string? contextId = null)
        {
            var targetBtn = _menuButtons.FirstOrDefault(b => b.Tag is NavItem item && item.Key == formKey);
            if (targetBtn?.Tag is not NavItem navItem) return;

            if (_activeButton != null)
            {
                AppTheme.StyleSidebarButton(_activeButton, false);
            }
            _activeButton = targetBtn;
            AppTheme.StyleSidebarButton(_activeButton, true);

            lblCurrentModule.Text = navItem.Label;

            Form nextForm = formKey switch
            {
                "frmDashboard" => new frmDashboard(),
                "frmOwner" => new frmOwner(),
                "frmPet" => CreatePetForm(),
                "frmPetDetail" => CreatePetDetailForm(contextId),
                "frmAppointment" => CreateAppointmentForm(),
                "frmExamination" => CreateExaminationForm(contextId),
                "frmMedicalRecord" => new frmMedicalRecord(),
                "frmVaccination" => new frmVaccination(),
                "frmPrescription" => new frmPrescription(contextId),
                _ => CreateModulePlaceholder(navItem)
            };

            OpenChildForm(nextForm);
        }

        private Form CreateAppointmentForm()
        {
            var form = new frmAppointment();
            form.StartExaminationRequested += petId => NavigateTo("frmExamination", petId);
            return form;
        }

        private Form CreateExaminationForm(string? petId)
        {
            var form = new frmExamination(petId);
            form.OpenPrescriptionRequested += pId => NavigateTo("frmPrescription", pId);
            return form;
        }

        private Form CreatePetForm()
        {
            var form = new frmPet();
            form.OpenPetDetailRequested += petId => NavigateTo("frmPetDetail", petId);
            return form;
        }

        private Form CreatePetDetailForm(string? petId)
        {
            var form = new frmPetDetail(petId);
            form.BackToPetListRequested += () => NavigateTo("frmPet");
            return form;
        }

        private void OpenChildForm(Form childForm)
        {
            if (_currentChildForm != null)
            {
                _currentChildForm.Close();
                _currentChildForm.Dispose();
            }

            _currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private static Form CreateModulePlaceholder(NavItem item)
        {
            var form = new Form
            {
                BackColor = AppTheme.ContentBg
            };

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                Padding = new Padding(24, 12, 24, 12)
            };
            AppTheme.ApplyHeaderBorder(header);

            var lblTitle = new Label
            {
                AutoSize = true,
                Font = AppTheme.FontPageTitle,
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(24, 10),
                Text = $"{item.Label} ({item.Key})"
            };
            var lblSub = new Label
            {
                AutoSize = true,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(26, 40),
                Text = $"Thuộc nhóm {item.Group} • Lộ trình triển khai: {item.PhaseHint}"
            };
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24)
            };

            var card = new Panel
            {
                Dock = DockStyle.Top,
                Height = 160,
                Padding = new Padding(24)
            };
            AppTheme.ApplyCardStyle(card);

            var lblCardTitle = new Label
            {
                AutoSize = true,
                Font = AppTheme.FontSectionTitle,
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(24, 24),
                Text = $"Chức năng {item.Label} đang chờ triển khai ở {item.PhaseHint}"
            };
            var lblCardDesc = new Label
            {
                AutoSize = false,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(24, 56),
                Size = new Size(680, 60),
                Text = "Khung điều hướng và bố cục chuẩn (Header + Content Card + Bảng màu) đã sẵn sàng.\r\nKhi thực hiện tới phiên tương ứng, Form thực tế sẽ được gắn trực tiếp vào mục menu này."
            };
            card.Controls.Add(lblCardTitle);
            card.Controls.Add(lblCardDesc);

            body.Controls.Add(card);
            form.Controls.Add(body);
            form.Controls.Add(header);
            return form;
        }

        private void txtQuickSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string query = txtQuickSearch.Text.Trim();
            if (string.IsNullOrEmpty(query)) return;

            var match = NavigationItems.FirstOrDefault(x =>
                x.Label.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Key.Contains(query, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                NavigateTo(match.Key);
            }
            else
            {
                MessageBox.Show($"Không tìm thấy chức năng phù hợp với \"{query}\".", "Tìm kiếm nhanh",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            UserSession.SignOut();
            IsLoggedOut = true;
            Close();
        }

        private void clockTimer_Tick(object? sender, EventArgs e) => UpdateClock();

        private void UpdateClock()
        {
            tsslDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void picClinicLogo_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(AppTheme.Primary);
            e.Graphics.FillEllipse(brush, 1, 1, 35, 35);
            using var whiteBrush = new SolidBrush(Color.White);
            e.Graphics.FillRectangle(whiteBrush, 15, 9, 7, 19);
            e.Graphics.FillRectangle(whiteBrush, 9, 15, 19, 7);
        }

        private void picAvatar_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(AppTheme.PrimaryLight);
            e.Graphics.FillEllipse(brush, 1, 1, 33, 33);

            string initials = "AD";
            if (!string.IsNullOrWhiteSpace(UserSession.FullName))
            {
                var parts = UserSession.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                initials = parts.Length >= 2
                    ? $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant()
                    : parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant();
            }

            using var textBrush = new SolidBrush(AppTheme.PrimaryDark);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(initials, AppTheme.FontBodyBold, textBrush, new RectangleF(0, 0, 35, 35), sf);
        }
    }
}

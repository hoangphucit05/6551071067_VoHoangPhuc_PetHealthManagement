using System.Drawing.Drawing2D;
using PetHealthManagement.Data;
using PetHealthManagement.Forms.AdminForms;
using PetHealthManagement.Forms.CustomerForms;
using PetHealthManagement.Forms.FinanceForms;
using PetHealthManagement.Forms.InventoryForms;
using PetHealthManagement.Forms.MedicalForms;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.SystemForms
{
    public partial class frmMain : Form
    {
        private readonly List<Button> _menuButtons = new();
        private readonly Dictionary<string, List<Button>> _groupButtons = new();
        private readonly Dictionary<string, Label> _groupHeaders = new();
        private readonly HashSet<string> _collapsedGroups = new();
        private Panel _pnlMenuHost = null!;
        private Panel _pnlScrollTrack = null!;
        private int _menuScrollOffset;
        private bool _isDraggingThumb;
        private int _dragStartY;
        private int _dragStartOffset;
        private bool _isHoveringTrack;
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
            FormClosing += (_, _) => SqliteDb.SaveAll();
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
            pnlMenu.AutoScroll = false;
            pnlMenu.Controls.Clear();
            _menuButtons.Clear();
            _groupButtons.Clear();
            _groupHeaders.Clear();

            _pnlMenuHost = new Panel
            {
                Location = new Point(0, 0),
                Width = pnlMenu.ClientSize.Width - 8,
                BackColor = AppTheme.SidebarBg
            };

            _pnlScrollTrack = new Panel
            {
                Dock = DockStyle.Right,
                Width = 8,
                BackColor = AppTheme.SidebarBg,
                Cursor = Cursors.Hand
            };
            _pnlScrollTrack.Paint += PnlScrollTrack_Paint;
            _pnlScrollTrack.MouseEnter += (_, _) => { _isHoveringTrack = true; _pnlScrollTrack.Invalidate(); };
            _pnlScrollTrack.MouseLeave += (_, _) => { _isHoveringTrack = false; _pnlScrollTrack.Invalidate(); };
            _pnlScrollTrack.MouseDown += PnlScrollTrack_MouseDown;
            _pnlScrollTrack.MouseMove += PnlScrollTrack_MouseMove;
            _pnlScrollTrack.MouseUp += (_, _) => _isDraggingThumb = false;

            pnlMenu.Controls.Add(_pnlMenuHost);
            pnlMenu.Controls.Add(_pnlScrollTrack);
            pnlMenu.Resize += (_, _) => LayoutSidebarMenu();
            pnlMenu.MouseWheel += Sidebar_MouseWheel;
            _pnlMenuHost.MouseWheel += Sidebar_MouseWheel;

            foreach (var group in NavigationItems.GroupBy(x => x.Group))
            {
                string groupName = group.Key;
                var lblGroup = new Label
                {
                    Height = 30,
                    Text = $"▾  {groupName}",
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = AppTheme.SidebarGroupText,
                    Padding = new Padding(14, 10, 0, 2),
                    BackColor = AppTheme.SidebarBg,
                    UseMnemonic = false,
                    Cursor = Cursors.Hand,
                    Tag = groupName
                };
                lblGroup.Click += (_, _) => ToggleGroup(groupName);
                lblGroup.MouseWheel += Sidebar_MouseWheel;
                _pnlMenuHost.Controls.Add(lblGroup);
                _groupHeaders[groupName] = lblGroup;

                var list = new List<Button>();
                foreach (var item in group)
                {
                    var btn = new Button
                    {
                        Height = 36,
                        Text = $"  {item.Label}",
                        Tag = item,
                        Name = $"nav_{item.Key}",
                        UseMnemonic = false
                    };
                    AppTheme.StyleSidebarButton(btn, false);
                    btn.Click += MenuButton_Click;
                    btn.MouseWheel += Sidebar_MouseWheel;
                    _pnlMenuHost.Controls.Add(btn);
                    _menuButtons.Add(btn);
                    list.Add(btn);
                }
                _groupButtons[groupName] = list;
            }

            LayoutSidebarMenu();
            pnlMenu.ResumeLayout();
        }

        private void ToggleGroup(string groupName)
        {
            if (!_collapsedGroups.Add(groupName))
            {
                _collapsedGroups.Remove(groupName);
            }
            LayoutSidebarMenu();
        }

        private void LayoutSidebarMenu()
        {
            if (_pnlMenuHost == null) return;

            int width = Math.Max(100, pnlMenu.ClientSize.Width - _pnlScrollTrack.Width);
            _pnlMenuHost.Width = width;

            int y = 6;
            foreach (var kv in _groupHeaders)
            {
                string groupName = kv.Key;
                Label header = kv.Value;
                bool collapsed = _collapsedGroups.Contains(groupName);
                header.Text = $"{(collapsed ? "▸" : "▾")}  {groupName}";
                header.SetBounds(0, y, width, 30);
                y += 30;

                foreach (var btn in _groupButtons[groupName])
                {
                    btn.Visible = !collapsed;
                    if (!collapsed)
                    {
                        btn.SetBounds(0, y, width, 36);
                        y += 36;
                    }
                }
            }

            _pnlMenuHost.Height = y + 10;
            ClampMenuScroll();
        }

        private void Sidebar_MouseWheel(object? sender, MouseEventArgs e)
        {
            int step = e.Delta > 0 ? -42 : 42;
            _menuScrollOffset += step;
            ClampMenuScroll();
        }

        private void ClampMenuScroll()
        {
            int maxOffset = Math.Max(0, _pnlMenuHost.Height - pnlMenu.ClientSize.Height);
            _menuScrollOffset = Math.Clamp(_menuScrollOffset, 0, maxOffset);
            _pnlMenuHost.Top = -_menuScrollOffset;
            _pnlScrollTrack.Visible = maxOffset > 0;
            _pnlScrollTrack.Invalidate();
        }

        private (int ThumbTop, int ThumbHeight, int MaxOffset) GetThumbMetrics()
        {
            int trackH = Math.Max(1, _pnlScrollTrack.Height);
            int contentH = Math.Max(1, _pnlMenuHost.Height);
            int viewH = Math.Max(1, pnlMenu.ClientSize.Height);
            int maxOffset = Math.Max(1, contentH - viewH);

            int thumbH = Math.Max(32, (int)(trackH * (viewH / (float)contentH)));
            int travel = Math.Max(1, trackH - thumbH);
            int thumbTop = (int)(travel * (_menuScrollOffset / (float)maxOffset));
            return (thumbTop, thumbH, maxOffset);
        }

        private void PnlScrollTrack_Paint(object? sender, PaintEventArgs e)
        {
            if (_pnlMenuHost.Height <= pnlMenu.ClientSize.Height) return;
            var (thumbTop, thumbH, _) = GetThumbMetrics();

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color thumbColor = (_isHoveringTrack || _isDraggingThumb)
                ? AppTheme.Primary
                : Color.FromArgb(65, 90, 119);
            using var brush = new SolidBrush(thumbColor);
            using var path = new GraphicsPath();
            var rect = new Rectangle(2, thumbTop + 2, 4, Math.Max(16, thumbH - 4));
            int r = 2;
            path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90);
            path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90);
            path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            e.Graphics.FillPath(brush, path);
        }

        private void PnlScrollTrack_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            var (thumbTop, thumbH, maxOffset) = GetThumbMetrics();
            if (e.Y >= thumbTop && e.Y <= thumbTop + thumbH)
            {
                _isDraggingThumb = true;
                _dragStartY = e.Y;
                _dragStartOffset = _menuScrollOffset;
            }
            else
            {
                int travel = Math.Max(1, _pnlScrollTrack.Height - thumbH);
                float ratio = Math.Clamp((e.Y - thumbH / 2f) / travel, 0f, 1f);
                _menuScrollOffset = (int)(ratio * maxOffset);
                ClampMenuScroll();
            }
        }

        private void PnlScrollTrack_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_isDraggingThumb) return;
            var (_, thumbH, maxOffset) = GetThumbMetrics();
            int travel = Math.Max(1, _pnlScrollTrack.Height - thumbH);
            int deltaY = e.Y - _dragStartY;
            _menuScrollOffset = _dragStartOffset + (int)(deltaY * (maxOffset / (float)travel));
            ClampMenuScroll();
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

            if (_collapsedGroups.Remove(navItem.Group))
            {
                LayoutSidebarMenu();
            }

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
                "frmCategoryMedicine" => new frmCategoryMedicine(),
                "frmSupplier" => new frmSupplier(),
                "frmMedicine" => new frmMedicine(),
                "frmImportMedicine" => new frmImportMedicine(),
                "frmInventory" => CreateInventoryForm(),
                "frmService" => new frmService(),
                "frmInvoice" => CreateInvoiceForm(),
                "frmPayment" => new frmPayment(contextId),
                "frmEmployee" => new frmEmployee(),
                "frmDoctor" => new frmDoctor(),
                "frmAccount" => new frmAccount(),
                "frmReport" => new frmReport(),
                _ => CreateModulePlaceholder(navItem)
            };

            OpenChildForm(nextForm);
        }

        private Form CreateInvoiceForm()
        {
            var form = new frmInvoice();
            form.OpenPaymentRequested += invoiceId => NavigateTo("frmPayment", invoiceId);
            return form;
        }

        private Form CreateInventoryForm()
        {
            var form = new frmInventory();
            form.OpenImportRequested += () => NavigateTo("frmImportMedicine");
            return form;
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
                SqliteDb.SaveAll();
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

using System.Drawing.Drawing2D;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.SystemForms
{
    public partial class frmLogin : Form
    {
        private static readonly Dictionary<string, (string Password, string FullName, string Role)> DemoAccounts =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["admin"] = ("123456", "Nguyễn Minh Anh", "Quản trị viên"),
                ["bacsi"] = ("123456", "BS. Trần Hoàng Nam", "Bác sĩ thú y"),
                ["letan"] = ("123456", "Lê Thu Hà", "Lễ tân")
            };

        public frmLogin()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            pnlBrand.BackColor = AppTheme.SidebarBg;
            AppTheme.StylePrimaryButton(btnLogin);
            AppTheme.StyleSecondaryButton(btnExit);
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            bool isValid = true;
            if (string.IsNullOrEmpty(username))
            {
                errProvider.SetError(txtUsername, "Vui lòng nhập tên đăng nhập.");
                isValid = false;
            }
            if (string.IsNullOrEmpty(password))
            {
                errProvider.SetError(txtPassword, "Vui lòng nhập mật khẩu.");
                isValid = false;
            }
            if (!isValid) return;

            if (!DemoAccounts.TryGetValue(username, out var account) || account.Password != password)
            {
                MessageBox.Show(
                    "Tên đăng nhập hoặc mật khẩu không đúng.\nVui lòng thử lại (ví dụ: admin / 123456).",
                    "Đăng nhập thất bại",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                txtPassword.SelectAll();
                return;
            }

            UserSession.SignIn(username, account.FullName, account.Role);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void picLogo_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var bgBrush = new SolidBrush(AppTheme.Primary);
            e.Graphics.FillEllipse(bgBrush, 2, 2, 66, 66);

            // Vẽ biểu tượng chữ thập thú y
            using var whiteBrush = new SolidBrush(Color.White);
            e.Graphics.FillRectangle(whiteBrush, 29, 17, 12, 36);
            e.Graphics.FillRectangle(whiteBrush, 17, 29, 36, 12);
        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }
    }
}

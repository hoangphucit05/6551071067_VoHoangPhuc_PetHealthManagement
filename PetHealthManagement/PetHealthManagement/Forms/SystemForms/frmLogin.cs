using System.Drawing.Drawing2D;
using PetHealthManagement.Models;
using PetHealthManagement.Theme;

namespace PetHealthManagement.Forms.SystemForms
{
    public partial class frmLogin : Form
    {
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

            var account = SampleDataStore.Accounts.FirstOrDefault(a =>
                a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (account == null || account.Password != password)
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

            if (!account.IsActive)
            {
                MessageBox.Show(
                    "Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.",
                    "Tài khoản bị khóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string fullName = SampleDataStore.GetEmployeeName(account.EmployeeId);
            UserSession.SignIn(account.Username, fullName, account.Role);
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

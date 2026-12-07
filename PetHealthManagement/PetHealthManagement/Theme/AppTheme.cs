using System.Drawing.Drawing2D;

namespace PetHealthManagement.Theme
{
    /// <summary>
    /// Hệ thống màu sắc, phông chữ và helper tạo giao diện đồng nhất cho toàn bộ phần mềm.
    /// Chỉ sử dụng các control chuẩn của Visual Studio WinForms Toolbox.
    /// </summary>
    public static class AppTheme
    {
        // Bảng màu chủ đạo
        public static readonly Color Primary = Color.FromArgb(13, 148, 136);       // Teal 600
        public static readonly Color PrimaryDark = Color.FromArgb(15, 118, 110);   // Teal 700
        public static readonly Color PrimaryLight = Color.FromArgb(204, 251, 241); // Teal 100

        public static readonly Color SidebarBg = Color.FromArgb(15, 41, 66);       // Navy Dark
        public static readonly Color SidebarHover = Color.FromArgb(26, 58, 92);
        public static readonly Color SidebarActive = Color.FromArgb(13, 148, 136);
        public static readonly Color SidebarGroupText = Color.FromArgb(148, 163, 184);

        public static readonly Color ContentBg = Color.FromArgb(245, 247, 250);    // Slate 50
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);  // Slate 200

        public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);     // Slate 800
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);// Slate 500

        // Màu trạng thái
        public static readonly Color Info = Color.FromArgb(37, 99, 235);           // Blue 600
        public static readonly Color Success = Color.FromArgb(16, 185, 129);       // Emerald 500
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);       // Amber 500
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);         // Red 500

        // Phông chữ chuẩn
        public static readonly Font FontPageTitle = new("Segoe UI", 15F, FontStyle.Bold);
        public static readonly Font FontSectionTitle = new("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontBody = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontBodyBold = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontSmall = new("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font FontKpiValue = new("Segoe UI", 20F, FontStyle.Bold);

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.BackColor = Color.White;
            btn.ForeColor = TextPrimary;
            btn.Font = FontBody;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleSidebarButton(Button btn, bool isActive)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = isActive ? SidebarActive : SidebarHover;
            btn.BackColor = isActive ? SidebarActive : SidebarBg;
            btn.ForeColor = isActive ? Color.White : Color.FromArgb(226, 232, 240);
            btn.Font = isActive ? FontBodyBold : FontBody;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(14, 0, 10, 0);
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Tạo viền mảnh đồng nhất cho các Panel dạng Card.
        /// </summary>
        public static void ApplyCardStyle(Panel panel)
        {
            panel.BackColor = CardBg;
            panel.Paint -= CardPanel_Paint;
            panel.Paint += CardPanel_Paint;
        }

        /// <summary>
        /// Tạo đường kẻ ngăn cách phía dưới thanh Header của mỗi Form con.
        /// </summary>
        public static void ApplyHeaderBorder(Panel headerPanel)
        {
            headerPanel.BackColor = CardBg;
            headerPanel.Paint -= HeaderPanel_Paint;
            headerPanel.Paint += HeaderPanel_Paint;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderColor;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 36;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = TextSecondary,
                Font = FontBodyBold,
                Padding = new Padding(8, 0, 8, 0),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = TextPrimary,
                Font = FontBody,
                SelectionBackColor = PrimaryLight,
                SelectionForeColor = TextPrimary,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 252, 255),
                ForeColor = TextPrimary,
                SelectionBackColor = PrimaryLight,
                SelectionForeColor = TextPrimary
            };
        }

        private static void CardPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
        }

        private static void HeaderPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
        }
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1_3tier
{
    internal static class UiTheme
    {
        internal static readonly Color Background = Color.FromArgb(245, 247, 251);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color SurfaceMuted = Color.FromArgb(248, 250, 252);
        internal static readonly Color Primary = Color.FromArgb(30, 64, 175);
        internal static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);
        internal static readonly Color Success = Color.FromArgb(22, 163, 74);
        internal static readonly Color SuccessHover = Color.FromArgb(21, 128, 61);
        internal static readonly Color Danger = Color.FromArgb(220, 38, 38);
        internal static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        internal static readonly Color Border = Color.FromArgb(226, 232, 240);

        internal static void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            button.FlatAppearance.MouseOverBackColor = PrimaryHover;
        }

        internal static void StyleSuccessButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Success;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            button.FlatAppearance.MouseOverBackColor = SuccessHover;
        }

        internal static void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = Surface;
            button.ForeColor = TextPrimary;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            button.FlatAppearance.MouseOverBackColor = SurfaceMuted;
        }

        internal static void StyleDangerMenuItem(ToolStripMenuItem item)
        {
            item.ForeColor = Danger;
        }
    }
}

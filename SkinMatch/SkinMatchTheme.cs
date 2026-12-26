using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SkinMatch
{
    public static class SkinMatchTheme
    {
        public static readonly Color SageSidebar = Color.FromArgb(146, 162, 148);
        public static readonly Color SageDark = Color.FromArgb(108, 126, 112);
        public static readonly Color BgSoft = Color.FromArgb(250, 243, 244);
        public static readonly Color CardRose = Color.FromArgb(251, 229, 236);
        public static readonly Color CardSage = Color.FromArgb(234, 241, 230);
        public static readonly Color CardLavender = Color.FromArgb(236, 229, 245);
        public static readonly Color CardPeach = Color.FromArgb(251, 242, 232);
        public static readonly Color RoseAccent = Color.FromArgb(228, 152, 170);
        public static readonly Color InkDark = Color.FromArgb(56, 44, 48);
        public static readonly Color InkMuted = Color.FromArgb(116, 102, 107);
        public static readonly Color BorderSoft = Color.FromArgb(232, 222, 226);

        public static void StyleForm(Form form, string title)
        {
            form.Text = title;
            form.BackColor = BgSoft;
            form.MinimumSize = new Size(1180, 720);
            form.StartPosition = FormStartPosition.CenterScreen;
            
        }

        public static Button CreatePillButton(string text, Color bg, Color fg, float fontSize = 9.2f)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = fg,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static void DrawRoundedCard(Graphics g, Rectangle rect, int radius, Color fill, Color border)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int r = Math.Max(4, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
            int d = r * 2;

            using var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            using var fillBrush = new SolidBrush(fill);
            g.FillPath(fillBrush, path);

            if (border != Color.Transparent && rect.Width > 2 && rect.Height > 2)
            {
                using var pen = new Pen(border, 1f);
                var inner = new Rectangle(rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                g.DrawPath(pen, path);
                _ = inner;
            }
        }
    }
}
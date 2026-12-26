using System.Drawing;
using System.Windows.Forms;

namespace DevreUstasi.WinForms.Controls
{
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(13, 17, 23);
        public static readonly Color Surface = Color.FromArgb(22, 27, 34);
        public static readonly Color Border = Color.FromArgb(48, 54, 61);
        public static readonly Color TextColor = Color.FromArgb(230, 237, 243);
        public static readonly Color TextDim = Color.FromArgb(139, 148, 158);
        public static readonly Color Accent = Color.FromArgb(0, 229, 255);
        public static readonly Color Success = Color.FromArgb(57, 255, 20);
        public static readonly Color Warning = Color.FromArgb(255, 214, 10);
        public static readonly Color Danger = Color.FromArgb(255, 59, 59);

        public static Font MakeFont(float size, FontStyle style = FontStyle.Regular) =>
            new Font("Segoe UI", size, style);

        public static Color Blend(Color a, Color b, float t) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));

        public static Label MakeLabel(string text, Color color, ContentAlignment align,
                                      float size = 12f, bool bold = true) =>
            new Label
            {
                Text = text,
                ForeColor = color,
                TextAlign = align,
                Dock = DockStyle.Fill,
                Font = MakeFont(size, bold ? FontStyle.Bold : FontStyle.Regular),
                BackColor = Color.Transparent,
                AutoSize = false
            };

        public static Button MakeButton(string text, Color color)
        {
            var b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                ForeColor = color,
                BackColor = Surface,
                Font = MakeFont(11f, FontStyle.Bold),
                Height = 44,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = color;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.MouseOverBackColor = Blend(Surface, color, 0.2f);
            b.FlatAppearance.MouseDownBackColor = Blend(Surface, color, 0.4f);
            return b;
        }

        public static TextBox MakeTextBox(int width) => new TextBox
        {
            Width = width,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Surface,
            ForeColor = TextColor,
            Font = MakeFont(12f),
            Margin = new Padding(0, 0, 0, 6)
        };

        public static Label MakeCaption(string text, int width) => new Label
        {
            Text = text,
            Width = width,
            Height = 26,
            ForeColor = TextDim,
            Font = MakeFont(10f),
            TextAlign = ContentAlignment.BottomLeft,
            Margin = new Padding(0, 8, 0, 2)
        };

        // Menüyü koyu temaya boyar
        public static void ApplyMenu(MenuStrip menu)
        {
            menu.Renderer = new ToolStripProfessionalRenderer(new DarkColors());
            menu.BackColor = Surface;
            menu.ForeColor = TextColor;
            menu.Font = MakeFont(10f);
            foreach (ToolStripItem item in menu.Items) ColorItem(item);
        }

        private static void ColorItem(ToolStripItem item)
        {
            item.ForeColor = TextColor;
            if (item is ToolStripMenuItem mi)
                foreach (ToolStripItem child in mi.DropDownItems) ColorItem(child);
        }

        private class DarkColors : ProfessionalColorTable
        {
            private static readonly Color Selected = Blend(Surface, Accent, 0.25f);
            public override Color MenuItemSelected => Selected;
            public override Color MenuItemBorder => Accent;
            public override Color MenuBorder => Border;
            public override Color MenuItemSelectedGradientBegin => Selected;
            public override Color MenuItemSelectedGradientEnd => Selected;
            public override Color MenuItemPressedGradientBegin => Background;
            public override Color MenuItemPressedGradientEnd => Background;
            public override Color MenuStripGradientBegin => Surface;
            public override Color MenuStripGradientEnd => Surface;
            public override Color ToolStripDropDownBackground => Surface;
            public override Color ImageMarginGradientBegin => Surface;
            public override Color ImageMarginGradientMiddle => Surface;
            public override Color ImageMarginGradientEnd => Surface;
            public override Color SeparatorDark => Border;
            public override Color SeparatorLight => Border;
        }
    }
}
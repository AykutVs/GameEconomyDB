using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace GameEconomyApp
{
    /// <summary>
    /// İtemsatış tarzı karanlık oyun pazarı renk paleti ve stil yardımcıları.
    /// </summary>
    internal static class Theme
    {
        public static readonly Color AppBg = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarBg = Color.FromArgb(11, 17, 32);
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
        public static readonly Color CardBg = Color.FromArgb(30, 41, 59);
        public static readonly Color CardAltBg = Color.FromArgb(36, 50, 71);
        public static readonly Color CardBorder = Color.FromArgb(51, 65, 85);
        public static readonly Color InputBg = Color.FromArgb(15, 23, 42);

        public static readonly Color Primary = Color.FromArgb(59, 130, 246);
        public static readonly Color Accent = Color.FromArgb(56, 189, 248);
        public static readonly Color Success = Color.FromArgb(16, 185, 129);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color Secondary = Color.FromArgb(71, 85, 105);

        public static readonly Color TextPrimary = Color.FromArgb(248, 250, 252);
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);
        public static readonly Color TextDim = Color.FromArgb(100, 116, 139);

        private static readonly Font NavFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        private static readonly Font NavFontActive = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static readonly Font FieldFont = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        private static readonly Font SectionFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        private static readonly Font HintFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        private static readonly Font InputFont = new Font("Segoe UI", 9.75F, FontStyle.Regular);
        private static readonly Font GridFont = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        private static readonly Font GridHeaderFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        private static readonly Font GridBoldFont = new Font("Segoe UI", 9.25F, FontStyle.Bold);

        public static Color Lighten(Color color, double amount)
        {
            int r = color.R + (int)((255 - color.R) * amount);
            int g = color.G + (int)((255 - color.G) * amount);
            int b = color.B + (int)((255 - color.B) * amount);
            return Color.FromArgb(color.A, Math.Min(255, r), Math.Min(255, g), Math.Min(255, b));
        }

        public static Color Darken(Color color, double amount)
        {
            double f = 1.0 - amount;
            return Color.FromArgb(color.A, (int)(color.R * f), (int)(color.G * f), (int)(color.B * f));
        }

        public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int r = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
            int d = r * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void StyleNavButton(Button button)
        {
            button.UseMnemonic = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = SidebarHover;
            button.FlatAppearance.MouseDownBackColor = CardBg;
            button.UseVisualStyleBackColor = false;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(22, 0, 0, 0);
            button.Cursor = Cursors.Hand;
            SetNavActive(button, false);
        }

        public static void SetNavActive(Button button, bool active)
        {
            button.BackColor = active ? SidebarHover : SidebarBg;
            button.ForeColor = active ? TextPrimary : TextMuted;
            button.Font = active ? NavFontActive : NavFont;
        }

        public static void Apply(Control root)
        {
            foreach (Control c in root.Controls)
            {
                string tag = c.Tag as string;

                if (c is RoundedButton && tag != null)
                {
                    RoundedButton rb = (RoundedButton)c;
                    switch (tag)
                    {
                        case "primary": rb.SetPalette(Primary); break;
                        case "success": rb.SetPalette(Success); break;
                        case "danger": rb.SetPalette(Danger); break;
                        case "warning": rb.SetPalette(Warning); break;
                        case "secondary": rb.SetPalette(Secondary); break;
                    }
                }
                else if (c is Label)
                {
                    ((Label)c).UseMnemonic = false;
                    if (tag != null)
                    {
                        switch (tag)
                        {
                            case "field":
                                c.Font = FieldFont;
                                c.ForeColor = TextMuted;
                                break;
                            case "section":
                                c.Font = SectionFont;
                                c.ForeColor = TextPrimary;
                                break;
                            case "hint":
                                c.Font = HintFont;
                                c.ForeColor = Color.FromArgb(251, 191, 36);
                                break;
                            case "muted":
                                c.Font = HintFont;
                                c.ForeColor = TextMuted;
                                break;
                        }
                    }
                }
                else if (c is TextBox)
                {
                    TextBox tb = (TextBox)c;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = InputBg;
                    tb.ForeColor = TextPrimary;
                    tb.Font = InputFont;
                }
                else if (c is ComboBox)
                {
                    StyleDarkCombo((ComboBox)c);
                }
                else if (c is CheckBox)
                {
                    c.Font = InputFont;
                    c.ForeColor = TextPrimary;
                    c.Cursor = Cursors.Hand;
                }
                else if (c is DataGridView)
                {
                    StyleGrid((DataGridView)c);
                }

                if (c.HasChildren)
                {
                    Apply(c);
                }
            }
        }

        public static void StyleDarkCombo(ComboBox cb)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = InputBg;
            cb.ForeColor = TextPrimary;
            cb.Font = InputFont;
            cb.DrawMode = DrawMode.OwnerDrawFixed;
            cb.ItemHeight = 20;
            cb.DrawItem -= Combo_DrawItem;
            cb.DrawItem += Combo_DrawItem;
        }

        private static void Combo_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (e.Index < 0)
            {
                using (SolidBrush bg = new SolidBrush(InputBg))
                {
                    e.Graphics.FillRectangle(bg, e.Bounds);
                }
                return;
            }

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color back = selected ? Primary : InputBg;
            Color fore = TextPrimary;

            using (SolidBrush bg = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(bg, e.Bounds);
            }

            string text = cb.GetItemText(cb.Items[e.Index]);
            TextRenderer.DrawText(
                e.Graphics,
                text,
                cb.Font,
                new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height),
                fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = CardBg;
            grid.GridColor = CardBorder;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle.BackColor = SidebarBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = SidebarBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);

            grid.DefaultCellStyle.Font = GridFont;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.BackColor = CardBg;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 78, 216);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = CardAltBg;
            grid.RowTemplate.Height = 36;

            SetDoubleBuffered(grid);

            grid.CellFormatting -= Grid_CellFormatting;
            grid.CellFormatting += Grid_CellFormatting;
            grid.DataBindingComplete -= Grid_DataBindingComplete;
            grid.DataBindingComplete += Grid_DataBindingComplete;
        }

        private static void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.ValueType == typeof(decimal))
                {
                    column.DefaultCellStyle.Format = "N2";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (column.ValueType == typeof(DateTime))
                {
                    column.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            }
        }

        private static void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string value = e.Value as string;
            if (value == null)
            {
                return;
            }

            Color color;
            switch (value.Trim())
            {
                case "ACTIVE":
                case "COMPLETED":
                case "UNCOMMON":
                    color = Color.FromArgb(52, 211, 153);
                    break;
                case "FAILED":
                case "CANCELLED":
                case "HIGH":
                    color = Color.FromArgb(248, 113, 113);
                    break;
                case "PENDING":
                case "SUSPICIOUS":
                case "LEGENDARY":
                    color = Color.FromArgb(251, 191, 36);
                    break;
                case "EPIC":
                    color = Color.FromArgb(192, 132, 252);
                    break;
                case "RARE":
                    color = Accent;
                    break;
                case "SOLD":
                case "LOW":
                case "COMMON":
                    color = TextMuted;
                    break;
                default:
                    return;
            }

            e.CellStyle.ForeColor = color;
            e.CellStyle.SelectionForeColor = Color.White;
            e.CellStyle.Font = GridBoldFont;
        }

        public static void SetDoubleBuffered(Control control)
        {
            PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (property != null)
            {
                property.SetValue(control, true, null);
            }
        }
    }

    internal class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; }
        public Color FillColor { get; set; }
        public Color BorderColor { get; set; }
        public Color AccentTopColor { get; set; }

        public RoundedPanel()
        {
            CornerRadius = 12;
            FillColor = Theme.CardBg;
            BorderColor = Theme.CardBorder;
            AccentTopColor = Color.Empty;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            if (bounds.Width <= 2 || bounds.Height <= 2)
            {
                return;
            }

            using (GraphicsPath path = Theme.CreateRoundedPath(bounds, CornerRadius))
            {
                using (SolidBrush fill = new SolidBrush(FillColor))
                {
                    e.Graphics.FillPath(fill, path);
                }

                if (AccentTopColor != Color.Empty)
                {
                    Region oldClip = e.Graphics.Clip;
                    e.Graphics.SetClip(path);
                    using (SolidBrush accent = new SolidBrush(AccentTopColor))
                    {
                        e.Graphics.FillRectangle(accent, 0, 0, Width, 4);
                    }
                    e.Graphics.Clip = oldClip;
                }

                using (Pen border = new Pen(BorderColor, 1F))
                {
                    e.Graphics.DrawPath(border, path);
                }
            }
        }
    }

    internal class RoundedButton : Button
    {
        private bool _hover;
        private bool _down;

        public int CornerRadius { get; set; }
        public Color BaseColor { get; set; }
        public Color HoverColor { get; set; }
        public Color PressColor { get; set; }

        public RoundedButton()
        {
            CornerRadius = 8;
            UseMnemonic = false;
            BaseColor = Theme.Primary;
            HoverColor = Theme.Lighten(Theme.Primary, 0.12);
            PressColor = Theme.Darken(Theme.Primary, 0.15);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void SetPalette(Color baseColor)
        {
            BaseColor = baseColor;
            HoverColor = Theme.Lighten(baseColor, 0.12);
            PressColor = Theme.Darken(baseColor, 0.15);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _down = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _down = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _down = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color parentBg = Parent != null ? Parent.BackColor : Theme.AppBg;
            if (Parent is RoundedPanel)
            {
                parentBg = ((RoundedPanel)Parent).FillColor;
            }
            pevent.Graphics.Clear(parentBg);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fillColor = _down ? PressColor : (_hover ? HoverColor : BaseColor);

            using (GraphicsPath path = Theme.CreateRoundedPath(rect, CornerRadius))
            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                pevent.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

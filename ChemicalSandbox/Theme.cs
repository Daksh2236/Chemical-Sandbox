using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ChemicalSandbox
{
    // Modern black & white, Apple-style light theme with rounded corners and Georgia.
    static class Theme
    {
        // ---------- Palette (your "CSS variables") ----------
        public static readonly Color Background = Color.FromArgb(245, 245, 247); // window
        public static readonly Color Card = Color.White;                   // group boxes
        public static readonly Color Surface = Color.FromArgb(242, 242, 247); // inputs, lists
        public static readonly Color Border = Color.FromArgb(229, 229, 234);
        public static readonly Color Text = Color.FromArgb(29, 29, 31);
        public static readonly Color Muted = Color.FromArgb(134, 134, 139);
        public static readonly Color Primary = Color.FromArgb(29, 29, 31);    // black button
        public static readonly Color PrimaryHover = Color.FromArgb(72, 72, 76);
        public static readonly Color Secondary = Color.FromArgb(229, 229, 234); // grey button
        public static readonly Color SecondaryHover = Color.FromArgb(209, 209, 214);

        // ---------- Shape ----------
        public const int CardRadius = 14;
        public const int ButtonRadius = 10;
        public const int InputRadius = 8;

        // ---------- Fonts ----------
        public static readonly Font BaseFont = new Font("Georgia", 10f);
        public static readonly Font TitleFont = new Font("Georgia", 10f, FontStyle.Bold);

        // Set a button's Tag to "primary" for the black main-action style.
        public static void Apply(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = Text;
            form.Font = BaseFont;
            ApplyTo(form);
        }

        private static void ApplyTo(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                switch (c)
                {
                    case Button b:
                        StyleButton(b);
                        break;
                    case TextBox t:
                        t.BorderStyle = BorderStyle.None;
                        t.BackColor = Surface;
                        t.ForeColor = Text;
                        Round(t, InputRadius);
                        break;
                    case ComboBox cb:
                        cb.FlatStyle = FlatStyle.Flat;
                        cb.BackColor = Surface;
                        cb.ForeColor = Text;
                        Round(cb, InputRadius);
                        break;
                    case ListBox lb:
                        lb.BorderStyle = BorderStyle.None;
                        lb.BackColor = Surface;
                        lb.ForeColor = Text;
                        Round(lb, InputRadius);
                        break;
                    case CheckBox ck:
                        ck.ForeColor = Text;
                        break;
                    case GroupBox g:
                        StyleGroup(g);
                        break;
                    case Label l:
                        l.ForeColor = Text;
                        break;
                }
                ApplyTo(c); // go into group boxes and panels
            }
        }

        // ---------- Buttons (smooth, anti-aliased rounded corners) ----------

        private static void StyleButton(Button b)
        {
            bool primary = (b.Tag as string) == "primary";

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            SetDoubleBuffered(b);

            b.MouseEnter += (s, e) => b.Invalidate();
            b.MouseLeave += (s, e) => b.Invalidate();
            b.MouseDown += (s, e) => b.Invalidate();
            b.MouseUp += (s, e) => b.Invalidate();

            b.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                bool hover = b.Enabled && b.ClientRectangle.Contains(b.PointToClient(Cursor.Position));

                Color fill;
                Color fore;
                if (!b.Enabled)
                {
                    fill = Secondary;
                    fore = Muted;
                }
                else if (primary)
                {
                    fill = hover ? PrimaryHover : Primary;
                    fore = Color.White;
                }
                else
                {
                    fill = hover ? SecondaryHover : Secondary;
                    fore = Text;
                }

                // Paint over the default look: parent colour in the corners, then the rounded shape.
                Color corner = b.Parent != null ? b.Parent.BackColor : Background;
                using (SolidBrush cornerBrush = new SolidBrush(corner))
                    g.FillRectangle(cornerBrush, b.ClientRectangle);

                using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, b.Width - 1, b.Height - 1), ButtonRadius))
                using (SolidBrush brush = new SolidBrush(fill))
                    g.FillPath(brush, path);

                TextRenderer.DrawText(g, b.Text, b.Font, b.ClientRectangle, fore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            };
        }

        // ---------- Group boxes become white rounded cards ----------

        private static void StyleGroup(GroupBox gb)
        {
            gb.BackColor = Card;      // children inherit the white card colour
            gb.ForeColor = Text;
            SetDoubleBuffered(gb);

            gb.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color outside = gb.Parent != null ? gb.Parent.BackColor : Background;
                using (SolidBrush outsideBrush = new SolidBrush(outside))
                    g.FillRectangle(outsideBrush, gb.ClientRectangle);

                using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, gb.Width - 1, gb.Height - 1), CardRadius))
                {
                    using (SolidBrush cardBrush = new SolidBrush(Card))
                        g.FillPath(cardBrush, path);
                    using (Pen pen = new Pen(Border))
                        g.DrawPath(pen, path);
                }

                TextRenderer.DrawText(g, gb.Text, TitleFont, new Point(12, 3), Text, TextFormatFlags.NoPadding);
            };
        }

        // ---------- Helpers ----------

        // Clips a control to a rounded shape and keeps it rounded when resized.
        private static void Round(Control c, int radius)
        {
            Action update = () =>
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, c.Width, c.Height), radius))
                    c.Region = new Region(path);
            };
            update();
            c.SizeChanged += (s, e) => update();
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Reduces flicker when we draw the control ourselves.
        private static void SetDoubleBuffered(Control c)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(c, true, null);
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hansaka_017_GUI_CW_2026
{
    public static class Theme
    {
        public static readonly Color Primary = Color.MediumPurple;
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Gray = Color.FromArgb(107, 114, 128);
        public static readonly Color Background = Color.FromArgb(243, 244, 246);
        public static readonly Color TextColor = Color.FromArgb(31, 41, 55);

        public static readonly Color AddColor = SystemColors.HotTrack;
        public static readonly Color UpdateColor = Color.RoyalBlue;
        public static readonly Color ClearColor = Color.LightSkyBlue;
        public static readonly Color PurchaseColor = Color.MediumSeaGreen;
        public static readonly Color DeleteColor = Color.Firebrick;

        public static void Apply(Control root)
        {
            Form form = root as Form;
            if (form != null)
            {
                form.BackColor = Background;
                form.Font = new Font("Segoe UI", 10F);
            }

            foreach (Control c in root.Controls)
            {
                StyleControl(c);
                if (c.HasChildren) Apply(c);
            }
        }

        private static void StyleControl(Control c)
        {
            if (c is MenuStrip)
            {
                MenuStrip ms = (MenuStrip)c;
                ms.Renderer = new ToolStripProfessionalRenderer(new MenuColors());
                ms.BackColor = Primary;
                ms.ForeColor = Color.White;
                ms.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                ms.Padding = new Padding(8, 6, 8, 6);

                foreach (ToolStripItem item in ms.Items)
                    item.Padding = new Padding(14, 6, 14, 6);
            }
            else if (c is MdiClient)
            {
                c.BackColor = Color.FromArgb(229, 231, 235);
            }
            else if (c is Button)
            {
                Button b = (Button)c;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.ForeColor = Color.White;
                b.Cursor = Cursors.Hand;
                b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

                string t = b.Text.ToLower();

                if (t.Contains("add"))
                    b.BackColor = AddColor;
                else if (t.Contains("update"))
                    b.BackColor = UpdateColor;
                else if (t.Contains("clear"))
                {
                    b.BackColor = ClearColor;
                    b.ForeColor = Color.White;
                }
                else if (t.Contains("purchase"))
                    b.BackColor = PurchaseColor;
                else if (t.Contains("delete") || t.Contains("close") || t.Contains("exit"))
                    b.BackColor = DeleteColor;
                else
                    b.BackColor = Primary;
            }
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersHeight = 36;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 30;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 214, 254);
            g.DefaultCellStyle.SelectionForeColor = TextColor;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
    //---------------------------------------------------------------------------------------------
    public class MenuColors : ProfessionalColorTable
    {
        private static readonly Color Hover = Color.FromArgb(123, 92, 200);

        public override Color MenuItemSelected { get { return Hover; } }
        public override Color MenuItemSelectedGradientBegin { get { return Hover; } }
        public override Color MenuItemSelectedGradientEnd { get { return Hover; } }
        public override Color MenuItemPressedGradientBegin { get { return Hover; } }
        public override Color MenuItemPressedGradientEnd { get { return Hover; } }
        public override Color MenuItemBorder { get { return Hover; } }
        public override Color MenuBorder { get { return Color.MediumPurple; } }
        public override Color MenuStripGradientBegin { get { return Color.MediumPurple; } }
        public override Color MenuStripGradientEnd { get { return Color.MediumPurple; } }
    }
}
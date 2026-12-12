using LibraryManagement.DAO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCStatistical : UserControl
    {
        public UCStatistical()
        {
            InitializeComponent();
        }
        private void pnlMonthlyChart_Paint(object? sender, PaintEventArgs e)
        {
            int[] values = {18, 25, 20, 32, 27, 36};
            int bottom = pnlMonthlyChart.Height - 32;
            float step = (pnlMonthlyChart.Width - 65f) / values.Length;
            float scale = (bottom - 58f) / 40f;
            if (step <= 0 || scale <= 0) return;
            using Pen grid = new Pen(Color.FromArgb(234, 217, 204));
            using SolidBrush coral = new SolidBrush(Color.FromArgb(235, 96, 80));
            using SolidBrush ink = new SolidBrush(Color.FromArgb(73, 52, 45));
            for (int i = 0; i <= 40; i += 10)
            {
                float y = bottom - i * scale;
                e.Graphics.DrawLine(grid, 40, y, pnlMonthlyChart.Width - 15, y);
                e.Graphics.DrawString(i.ToString(), Font, ink, 5, y - 8);
            }
            for (int i = 0; i < values.Length; i++)
            {
                float x = 45 + i * step;
                float h = values[i] * scale;
                e.Graphics.FillRectangle(coral, x, bottom - h, step * .55f, h);
                e.Graphics.DrawString(values[i].ToString(), Font, ink, x, bottom - h - 20);
                e.Graphics.DrawString("T" + (i + 1), Font, ink, x, bottom + 4);
            }
        }
        private void pnlCategoryChart_Paint(object? sender, PaintEventArgs e)
        {
            int[] values = {35,25,20,12,8};
            string[] names = {"Văn học", "Công nghệ", "Giáo trình", "Thiếu nhi", "Khác"};
            Color[] colors = {Color.FromArgb(235,96,80),Color.FromArgb(228,173,72),Color.FromArgb(104,168,120),Color.SteelBlue,Color.RosyBrown};
            Rectangle r = new Rectangle(18, 70, 158, 158);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float angle = -90;
            for (int i = 0; i < values.Length; i++)
            {
                using SolidBrush brush = new SolidBrush(colors[i]);
                float sweep = values[i] * 3.6f;
                e.Graphics.FillPie(brush, r, angle, sweep);
                angle += sweep;
                e.Graphics.FillRectangle(brush, 195, 72 + i * 32, 14, 14);
                e.Graphics.DrawString($"{names[i]} {values[i]}%", Font, Brushes.SaddleBrown, 218, 70 + i * 32);
            }
            using SolidBrush bg = new SolidBrush(pnlCategoryChart.BackColor);
            e.Graphics.FillEllipse(bg, 57, 109, 80, 80);
            e.Graphics.DrawString("100%", Font, Brushes.SaddleBrown, 72, 140);
        }
    }
}

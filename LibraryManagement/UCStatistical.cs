using LibraryManagement.DAO;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCStatistical : UserControl
    {
        public UCStatistical()
        {
            InitializeComponent();
            this.Load += UCStatistical_Load;
            hienthiSachduocmuonnhieu();
        }
        //du lieu dong cho luot muon theo thang
        private int[] _monthlyValues = Array.Empty<int>();
        private string[] _monthlyLables = Array.Empty<string>();

        //du lieu dong cho the loai
        private int[] _categoryPercents = Array.Empty<int>();
        private string[] _categoryName = Array.Empty<string>();

        private void UCStatistical_Load(object? sender, EventArgs e)
        {
            xulythongke(DateTime.Now.Year);
        }

        public void xulythongke(int nam)
        {
            try
            {
                LoadThongketheothang(nam);
                LoadThongKeTheLoai(nam);
                LoadSachduocmuonnhieu(nam);

                pnlMonthlyChart.Invalidate();
                pnlCategoryChart.Invalidate();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Đã xảy ra lỗi khi tải dữ liệu thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadThongketheothang(int nam)
        {

            int soThang = 12;
            int[] counts = new int[soThang];
            string[] labels = new string[soThang];

            for (int i = 0; i < soThang; i++)
            {
                labels[i] = "T " + (i + 1);
                counts[i] = 0;
            }
            string query = "EXEC USP_ThongKeLuotMuonTheoThang @Nam , @SoThang";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { nam, soThang });

            foreach (DataRow row in data.Rows)
            {
                int thang = Convert.ToInt32(row["thang"]);
                if (thang >= 1 && thang <= soThang)
                {
                    counts[thang - 1] = Convert.ToInt32(row["soLuotMuon"]);
                }
            }

            _monthlyLables = labels;
            _monthlyValues = counts;
        }
        private void LoadThongKeTheLoai(int nam)
        {
            string query = "EXEC USP_ThongKeTheLoaiSach @Nam";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { nam });

            var rawList = new List<(string CategoryName, int Count)>();
            foreach (DataRow row in data.Rows)
            {
                rawList.Add((row["CategoryName"].ToString() ?? "khac", Convert.ToInt32(row["SoLuong"])));
            }
            int total = rawList.Sum(x => x.Count);
            if (total == 0)
            {
                _categoryName = Array.Empty<string>();
                _categoryPercents = Array.Empty<int>();
                return;
            }
            var finalItems = new List<(string Name, int Count)>();
            if (rawList.Count > 5)
            {
                finalItems.AddRange(rawList.Take(4));
                int otherCount = rawList.Skip(4).Sum(x => x.Count);
                finalItems.Add(("Khác", otherCount));
            }
            else
            {
                finalItems.AddRange(rawList);
            }

            int[] percents = finalItems.Select(x => (int)Math.Round((double)x.Count * 100.0 / total)).ToArray();
            int difference = 100 - percents.Sum();
            if (percents.Length > 0)
            {
                percents[0] += difference;
            }

            _categoryName = finalItems.Select(x => x.Name).ToArray();
            _categoryPercents = percents;
        }
        private void hienthiSachduocmuonnhieu()
        {
            dgvTopBooks.DataSource = null;
            dgvTopBooks.DataSource = BorrowRecordDAO.Instance.GetTopBorrowedBooks(DateTime.Now.Year);
        }
        private void LoadSachduocmuonnhieu(int nam)
        {
            string query = "EXEC USP_ThongKeSachMuonNhieu @Nam";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { nam });
            var topBooks = new List<(string BookName, int Count)>();
            foreach (DataRow row in data.Rows)
            {
                topBooks.Add((row["Title"].ToString() ?? "khac", Convert.ToInt32(row["BorrowCount"])));
            }
        }
        private void pnlMonthlyChart_Paint(object? sender, PaintEventArgs e)
        {
            if (_monthlyValues.Length == 0) return;

            int bottom = pnlMonthlyChart.Height - 32;
            float step = (pnlMonthlyChart.Width - 65f) / _monthlyValues.Length;

            int maxVal = Math.Max(40, (int)Math.Ceiling(_monthlyValues.Max() / 10.0) * 10);
            int gridStep = maxVal / 4;
            float scale = (bottom - 58f) / maxVal;

            if (step <= 0 || scale <= 0) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen grid = new Pen(Color.FromArgb(234, 217, 204));
            using SolidBrush coral = new SolidBrush(Color.FromArgb(235, 96, 80));
            using SolidBrush ink = new SolidBrush(Color.FromArgb(73, 52, 45));

            for (int i = 0; i <= maxVal; i += gridStep)
            {
                float y = bottom - i * scale;
                e.Graphics.DrawLine(grid, 40, y, pnlMonthlyChart.Width - 15, y);
                e.Graphics.DrawString(i.ToString(), Font, ink, 5, y - 8);
            }

            for (int i = 0; i < _monthlyValues.Length; i++)
            {
                float x = 45 + i * step;
                float h = _monthlyValues[i] * scale;
                e.Graphics.FillRectangle(coral, x, bottom - h, step * .55f, h);
                e.Graphics.DrawString(_monthlyValues[i].ToString(), Font, ink, x, bottom - h - 20);
                e.Graphics.DrawString(_monthlyLables[i], Font, ink, x, bottom + 4);
            }
        }
        private void pnlCategoryChart_Paint(object? sender, PaintEventArgs e)
        {
            Color[] colors =
          {
            Color.FromArgb(235, 96, 80),
            Color.FromArgb(228, 173, 72),
            Color.FromArgb(104, 168, 120),
            Color.SteelBlue,
            Color.RosyBrown
        };

            Rectangle r = new Rectangle(18, 70, 158, 158);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (_categoryPercents.Length == 0)
            {
                using SolidBrush emptyBrush = new SolidBrush(Color.FromArgb(234, 217, 204));
                e.Graphics.FillEllipse(emptyBrush, r);
                using SolidBrush bgEmpty = new SolidBrush(pnlCategoryChart.BackColor);
                e.Graphics.FillEllipse(bgEmpty, 57, 109, 80, 80);
                e.Graphics.DrawString("0%", Font, Brushes.SaddleBrown, 82, 140);
                return;
            }

            float angle = -90;
            for (int i = 0; i < _categoryPercents.Length; i++)
            {
                using SolidBrush brush = new SolidBrush(colors[i % colors.Length]);
                float sweep = _categoryPercents[i] * 3.6f;
                e.Graphics.FillPie(brush, r, angle, sweep);
                angle += sweep;

                e.Graphics.FillRectangle(brush, 195, 72 + i * 32, 14, 14);
                e.Graphics.DrawString($"{_categoryName[i]} {_categoryPercents[i]}%", Font, Brushes.SaddleBrown, 218, 70 + i * 32);
            }

            using SolidBrush bg = new SolidBrush(pnlCategoryChart.BackColor);
            e.Graphics.FillEllipse(bg, 57, 109, 80, 80);
            e.Graphics.DrawString("100%", Font, Brushes.SaddleBrown, 72, 140);
        }
    }
}

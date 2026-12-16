using LibraryManagement.DAO;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
// using LibraryManagement.DAO; // Mở comment dòng này nếu DataProvider nằm trong thư mục/namespace DAO

namespace LibraryManagement
{
    public partial class UCHome : UserControl
    {
        private int[] _chartData = new int[7];
        private string[] _chartLabels = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };
        private string _currentMode = "7DAYS";

        public UCHome()
        {
            InitializeComponent();
            timerClock_Tick(this, EventArgs.Empty);
            pnlChartArea.Resize += (s, e) => pnlChartArea.Invalidate();
            this.Load += UCHome_Load;
        }

        private void UCHome_Load(object? sender, EventArgs e)
        {
            LoadDuLieuTrangChu();
        }

        /// <summary>
        /// Gọi hàm này khi mở Trang Chủ hoặc khi chuyển từ tab khác quay lại Trang Chủ
        /// </summary>
        public void LoadDuLieuTrangChu()
        {
            try
            {
                LoadTheTongQuan();
                LoadBieuDoMuonSach(_currentMode);
                LoadKhungThongBao();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu trang chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTheTongQuan()
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery("EXEC USP_ThongKeTrangChu");
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                lblBooksTitle.Text = r["TongSach"].ToString();
                lblDocGia.Text = r["DocGia"].ToString();
                lblLuotMuon.Text = r["LuotMuon"].ToString();
                lblSachSapHet.Text = r["SachSapHet"].ToString();
            }
        }

        private void LoadBieuDoMuonSach(string cheDo)
        {
            _currentMode = cheDo;
            CapNhatMauNutLoc(cheDo);

            DataTable dt = DataProvider.Instance.ExecuteQuery(
                "EXEC USP_ThongKeBieuDoTrangChu @CheDo",
                new object[] { cheDo }
            );

            if (cheDo == "7DAYS")
            {
                int soNgay = 7;
                _chartData = new int[soNgay];
                _chartLabels = new string[soNgay];
                string[] thuVN = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };

                DateTime start = DateTime.Today.AddDays(-(soNgay - 1));
                for (int i = 0; i < soNgay; i++)
                {
                    DateTime d = start.AddDays(i);
                    _chartLabels[i] = thuVN[(int)d.DayOfWeek];
                    _chartData[i] = 0;
                }

                foreach (DataRow row in dt.Rows)
                {
                    DateTime ngay = Convert.ToDateTime(row["MocThoiGian"]).Date;
                    int idx = (ngay - start).Days;
                    if (idx >= 0 && idx < soNgay)
                        _chartData[idx] = Convert.ToInt32(row["SoLuong"]);
                }
            }
            else if (cheDo == "30DAYS")
            {
                int soNgay = 30;
                _chartData = new int[soNgay];
                _chartLabels = new string[soNgay];

                DateTime start = DateTime.Today.AddDays(-(soNgay - 1));
                for (int i = 0; i < soNgay; i++)
                {
                    _chartLabels[i] = start.AddDays(i).ToString("dd/MM");
                    _chartData[i] = 0;
                }

                foreach (DataRow row in dt.Rows)
                {
                    DateTime ngay = Convert.ToDateTime(row["MocThoiGian"]).Date;
                    int idx = (ngay - start).Days;
                    if (idx >= 0 && idx < soNgay)
                        _chartData[idx] = Convert.ToInt32(row["SoLuong"]);
                }
            }
            else // "YEAR"
            {
                _chartData = new int[12];
                _chartLabels = new string[12];
                for (int i = 0; i < 12; i++)
                {
                    _chartLabels[i] = "T" + (i + 1);
                    _chartData[i] = 0;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int thang = Convert.ToInt32(row["MocThoiGian"]);
                    if (thang >= 1 && thang <= 12)
                        _chartData[thang - 1] = Convert.ToInt32(row["SoLuong"]);
                }
            }

            pnlChartArea.Invalidate();
        }

        private void LoadKhungThongBao()
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery("EXEC USP_ThongBaoTrangChu");

            Label[] lblThongBaos = { lblNotice1, lblNotice2, lblNotice3, lblNotice4 };
            for (int i = 0; i < lblThongBaos.Length; i++)
            {
                if (i < dt.Rows.Count)
                    lblThongBaos[i].Text = dt.Rows[i]["NoiDung"].ToString();
                else
                    lblThongBaos[i].Text = (i == 0) ? "Không có thông báo mới." : "";
            }
        }

        private void CapNhatMauNutLoc(string cheDo)
        {
            Color activeBg = Color.FromArgb(235, 96, 80);
            Color normalBg = Color.Transparent;
            Color normalText = Color.FromArgb(73, 52, 45);

            rdo7Days.BackColor = (cheDo == "7DAYS") ? activeBg : normalBg;
            rdo7Days.ForeColor = (cheDo == "7DAYS") ? Color.White : normalText;

            rdo30Days.BackColor = (cheDo == "30DAYS") ? activeBg : normalBg;
            rdo30Days.ForeColor = (cheDo == "30DAYS") ? Color.White : normalText;

            rdoYear.BackColor = (cheDo == "YEAR") ? activeBg : normalBg;
            rdoYear.ForeColor = (cheDo == "YEAR") ? Color.White : normalText;
        }

        private void lbl30Day_Click(object sender, EventArgs e) // Tên hàm do VS tự sinh theo tên control của bạn
        {
            LoadBieuDoMuonSach("30DAYS");
        }
        private void btn7Days_Click(object? sender, EventArgs e)
        {
            LoadBieuDoMuonSach("7DAYS");
        }
        private void btnYear_Click(object? sender, EventArgs e)
        {
            LoadBieuDoMuonSach("YEAR");
        }

        private void pnlChartArea_Paint(object? sender, PaintEventArgs e)
        {
            int count = Math.Min(_chartData.Length, _chartLabels.Length);
            if (count < 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 35;
            int top = 15;
            int right = pnlChartArea.Width - 20;
            int bottom = pnlChartArea.Height - 30;

            if (right <= left || bottom <= top)
                return;

            // Tự động chia mốc trục Y theo dữ liệu thực tế (tối thiểu 20, chia hết cho 4)
            int maxData = _chartData.Take(count).Max();
            int maxVal = Math.Max(20, (int)Math.Ceiling(maxData / 4.0) * 4);
            int gridStep = maxVal / 4;

            float stepX = (right - left) / (float)(count - 1);
            float stepY = (bottom - top) / (float)maxVal;

            using Pen gridPen = new Pen(Color.FromArgb(230, 220, 215));
            using Pen linePen = new Pen(Color.FromArgb(235, 96, 80), 3);
            using SolidBrush textBrush = new SolidBrush(Color.FromArgb(73, 52, 45));
            using SolidBrush areaBrush = new SolidBrush(Color.FromArgb(80, 235, 96, 80));
            using SolidBrush pointBrush = new SolidBrush(Color.FromArgb(235, 96, 80));
            using Font font = new Font("Segoe UI", 9);

            // Vẽ đường kẻ ngang
            for (int i = 0; i <= maxVal; i += gridStep)
            {
                float y = bottom - i * stepY;
                g.DrawLine(gridPen, left, y, right, y);
                g.DrawString(i.ToString(), font, textBrush, 5, y - 8);
            }

            PointF[] points = new PointF[count];
            int labelStep = (count > 14) ? 5 : 1; // Giãn nhãn khi hiển thị 30 ngày để tránh đè chữ

            // Tính vị trí các điểm & vẽ lưới dọc
            for (int i = 0; i < count; i++)
            {
                float x = left + i * stepX;
                float y = bottom - _chartData[i] * stepY;
                points[i] = new PointF(x, y);

                if (i % labelStep == 0 || i == count - 1)
                {
                    g.DrawLine(gridPen, x, top, x, bottom);
                    float lblW = g.MeasureString(_chartLabels[i], font).Width;
                    g.DrawString(_chartLabels[i], font, textBrush, x - lblW / 2f, bottom + 8);
                }
            }

            // Tô màu bên dưới biểu đồ (dùng points[count - 1] thay vì cố định points[6])
            using GraphicsPath area = new GraphicsPath();
            area.AddLines(points);
            area.AddLine(points[count - 1].X, points[count - 1].Y, points[count - 1].X, bottom);
            area.AddLine(points[count - 1].X, bottom, points[0].X, bottom);
            area.CloseFigure();

            g.FillPath(areaBrush, area);

            // Vẽ đường biểu đồ
            g.DrawLines(linePen, points);

            // Vẽ các chấm tròn
            foreach (PointF p in points)
            {
                g.FillEllipse(pointBrush, p.X - 4, p.Y - 4, 8, 8);
            }
        }

        private void timerClock_Tick(object? sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy", new System.Globalization.CultureInfo("vi-VN"));
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
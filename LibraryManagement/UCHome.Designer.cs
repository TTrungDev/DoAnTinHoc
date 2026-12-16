using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCHome
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCHome));
            pnlHome = new Panel();
            pnlNotification = new Panel();
            lblNotice4 = new Label();
            lblNotice3 = new Label();
            lblNotice2 = new Label();
            lblNotice1 = new Label();
            lblNotification = new Label();
            picBell = new PictureBox();
            pnlLowStock = new Panel();
            lblSachSapHet = new Label();
            label6 = new Label();
            pictureBox3 = new PictureBox();
            pnlChart = new Panel();
            pnlChartArea = new Panel();
            rdoYear = new RadioButton();
            rdo30Days = new RadioButton();
            rdo7Days = new RadioButton();
            picChart = new PictureBox();
            lblChartTitle = new Label();
            pnlTotalBorrow = new Panel();
            lblLuotMuon = new Label();
            label4 = new Label();
            pictureBox2 = new PictureBox();
            pnlTotalReaders = new Panel();
            lblDocGia = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            pnlTotalBooks = new Panel();
            lblBooksTitle = new Label();
            lblTotalBooks = new Label();
            picTotalBooks = new PictureBox();
            pnlDateTime = new Panel();
            lblTime = new Label();
            lblDate = new Label();
            lblWelcome = new Label();
            lblAdminTitle = new Label();
            picAdmin = new PictureBox();
            timerClock = new System.Windows.Forms.Timer(components);
            pnlHome.SuspendLayout();
            pnlNotification.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBell).BeginInit();
            pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picChart).BeginInit();
            pnlTotalBorrow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlTotalReaders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlTotalBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTotalBooks).BeginInit();
            pnlDateTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).BeginInit();
            SuspendLayout();
            // 
            // pnlHome
            // 
            pnlHome.AutoScroll = true;
            pnlHome.BackColor = Color.FromArgb(255, 245, 238);
            pnlHome.Controls.Add(pnlNotification);
            pnlHome.Controls.Add(pnlLowStock);
            pnlHome.Controls.Add(pnlChart);
            pnlHome.Controls.Add(pnlTotalBorrow);
            pnlHome.Controls.Add(pnlTotalReaders);
            pnlHome.Controls.Add(pnlTotalBooks);
            pnlHome.Controls.Add(pnlDateTime);
            pnlHome.Controls.Add(lblWelcome);
            pnlHome.Controls.Add(lblAdminTitle);
            pnlHome.Controls.Add(picAdmin);
            pnlHome.Dock = DockStyle.Fill;
            pnlHome.Location = new Point(0, 0);
            pnlHome.Name = "pnlHome";
            pnlHome.Size = new Size(972, 653);
            pnlHome.TabIndex = 0;
            // 
            // pnlNotification
            // 
            pnlNotification.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlNotification.BackColor = Color.FromArgb(255, 252, 250);
            pnlNotification.Controls.Add(lblNotice4);
            pnlNotification.Controls.Add(lblNotice3);
            pnlNotification.Controls.Add(lblNotice2);
            pnlNotification.Controls.Add(lblNotice1);
            pnlNotification.Controls.Add(lblNotification);
            pnlNotification.Controls.Add(picBell);
            pnlNotification.Location = new Point(635, 260);
            pnlNotification.Name = "pnlNotification";
            pnlNotification.Size = new Size(310, 320);
            pnlNotification.TabIndex = 8;
            // 
            // lblNotice4
            // 
            lblNotice4.Font = new Font("Segoe UI", 9F);
            lblNotice4.Location = new Point(25, 260);
            lblNotice4.Name = "lblNotice4";
            lblNotice4.Size = new Size(266, 45);
            lblNotice4.TabIndex = 5;
            lblNotice4.Text = "Có thể nối lại DAO sau";
            // 
            // lblNotice3
            // 
            lblNotice3.Font = new Font("Segoe UI", 9F);
            lblNotice3.Location = new Point(25, 190);
            lblNotice3.Name = "lblNotice3";
            lblNotice3.Size = new Size(270, 45);
            lblNotice3.TabIndex = 4;
            lblNotice3.Text = "Số liệu biểu đồ minh họa";
            // 
            // lblNotice2
            // 
            lblNotice2.Font = new Font("Segoe UI", 9F);
            lblNotice2.Location = new Point(25, 131);
            lblNotice2.Name = "lblNotice2";
            lblNotice2.Size = new Size(270, 45);
            lblNotice2.TabIndex = 3;
            lblNotice2.Text = "Chưa kết nối dữ liệu SQL";
            // 
            // lblNotice1
            // 
            lblNotice1.Font = new Font("Segoe UI", 9F);
            lblNotice1.Location = new Point(25, 75);
            lblNotice1.Name = "lblNotice1";
            lblNotice1.Size = new Size(270, 45);
            lblNotice1.TabIndex = 2;
            lblNotice1.Text = "Dữ liệu thông báo mẫu";
            // 
            // lblNotification
            // 
            lblNotification.AutoSize = true;
            lblNotification.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotification.Location = new Point(50, 15);
            lblNotification.Name = "lblNotification";
            lblNotification.Size = new Size(130, 31);
            lblNotification.TabIndex = 1;
            lblNotification.Text = "Thông Báo";
            // 
            // picBell
            // 
            picBell.Image = (Image)resources.GetObject("picBell.Image");
            picBell.Location = new Point(15, 15);
            picBell.Name = "picBell";
            picBell.Size = new Size(25, 25);
            picBell.SizeMode = PictureBoxSizeMode.Zoom;
            picBell.TabIndex = 0;
            picBell.TabStop = false;
            // 
            // pnlLowStock
            // 
            pnlLowStock.BackColor = Color.FromArgb(255, 252, 250);
            pnlLowStock.Controls.Add(lblSachSapHet);
            pnlLowStock.Controls.Add(label6);
            pnlLowStock.Controls.Add(pictureBox3);
            pnlLowStock.Location = new Point(725, 130);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(220, 110);
            pnlLowStock.TabIndex = 5;
            // 
            // lblSachSapHet
            // 
            lblSachSapHet.AutoSize = true;
            lblSachSapHet.ForeColor = Color.FromArgb(73, 52, 45);
            lblSachSapHet.Location = new Point(90, 65);
            lblSachSapHet.Name = "lblSachSapHet";
            lblSachSapHet.Size = new Size(111, 23);
            lblSachSapHet.TabIndex = 2;
            lblSachSapHet.Text = "Sách Sắp Hết";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(58, 36, 30);
            label6.Location = new Point(81, 25);
            label6.Name = "label6";
            label6.Size = new Size(131, 28);
            label6.TabIndex = 1;
            label6.Text = "Sách sắp hết";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(15, 25);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(60, 60);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // pnlChart
            // 
            pnlChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlChart.BackColor = Color.FromArgb(255, 252, 250);
            pnlChart.Controls.Add(pnlChartArea);
            pnlChart.Controls.Add(rdoYear);
            pnlChart.Controls.Add(rdo30Days);
            pnlChart.Controls.Add(rdo7Days);
            pnlChart.Controls.Add(picChart);
            pnlChart.Controls.Add(lblChartTitle);
            pnlChart.Location = new Point(20, 260);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(600, 320);
            pnlChart.TabIndex = 7;
            pnlChart.Paint += pnlChart_Paint;
            // 
            // pnlChartArea
            // 
            pnlChartArea.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlChartArea.Location = new Point(15, 60);
            pnlChartArea.Name = "pnlChartArea";
            pnlChartArea.Size = new Size(570, 245);
            pnlChartArea.TabIndex = 5;
            pnlChartArea.Paint += pnlChartArea_Paint;
            // 
            // rdoYear
            // 
            rdoYear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoYear.Appearance = Appearance.Button;
            rdoYear.AutoSize = true;
            rdoYear.FlatAppearance.BorderColor = Color.SeaShell;
            rdoYear.FlatAppearance.BorderSize = 0;
            rdoYear.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoYear.FlatStyle = FlatStyle.Flat;
            rdoYear.Font = new Font("Segoe UI", 9F);
            rdoYear.Location = new Point(524, 16);
            rdoYear.Name = "rdoYear";
            rdoYear.Size = new Size(51, 30);
            rdoYear.TabIndex = 4;
            rdoYear.Text = "Năm";
            rdoYear.TextAlign = ContentAlignment.MiddleCenter;
            rdoYear.UseVisualStyleBackColor = true;
            rdoYear.Click += btnYear_Click;
            // 
            // rdo30Days
            // 
            rdo30Days.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdo30Days.Appearance = Appearance.Button;
            rdo30Days.AutoSize = true;
            rdo30Days.FlatAppearance.BorderColor = Color.SeaShell;
            rdo30Days.FlatAppearance.BorderSize = 0;
            rdo30Days.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdo30Days.FlatStyle = FlatStyle.Flat;
            rdo30Days.Font = new Font("Segoe UI", 9F);
            rdo30Days.Location = new Point(444, 16);
            rdo30Days.Name = "rdo30Days";
            rdo30Days.Size = new Size(74, 30);
            rdo30Days.TabIndex = 3;
            rdo30Days.Text = "30 Ngày";
            rdo30Days.TextAlign = ContentAlignment.MiddleCenter;
            rdo30Days.UseVisualStyleBackColor = true;
            rdo30Days.Click += lbl30Day_Click;
            // 
            // rdo7Days
            // 
            rdo7Days.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdo7Days.Appearance = Appearance.Button;
            rdo7Days.AutoSize = true;
            rdo7Days.Checked = true;
            rdo7Days.FlatAppearance.BorderColor = Color.SeaShell;
            rdo7Days.FlatAppearance.BorderSize = 0;
            rdo7Days.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdo7Days.FlatStyle = FlatStyle.Flat;
            rdo7Days.Font = new Font("Segoe UI", 9F);
            rdo7Days.Location = new Point(369, 16);
            rdo7Days.Name = "rdo7Days";
            rdo7Days.Size = new Size(66, 30);
            rdo7Days.TabIndex = 2;
            rdo7Days.TabStop = true;
            rdo7Days.Text = "7 Ngày";
            rdo7Days.TextAlign = ContentAlignment.MiddleCenter;
            rdo7Days.UseVisualStyleBackColor = true;
            rdo7Days.Click += btn7Days_Click;
            // 
            // picChart
            // 
            picChart.Image = (Image)resources.GetObject("picChart.Image");
            picChart.Location = new Point(12, 15);
            picChart.Name = "picChart";
            picChart.Size = new Size(25, 25);
            picChart.SizeMode = PictureBoxSizeMode.Zoom;
            picChart.TabIndex = 1;
            picChart.TabStop = false;
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChartTitle.ForeColor = Color.FromArgb(58, 36, 30);
            lblChartTitle.Location = new Point(53, 15);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(243, 31);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Thống Kê Mượn Sách";
            // 
            // pnlTotalBorrow
            // 
            pnlTotalBorrow.BackColor = Color.FromArgb(255, 252, 250);
            pnlTotalBorrow.Controls.Add(lblLuotMuon);
            pnlTotalBorrow.Controls.Add(label4);
            pnlTotalBorrow.Controls.Add(pictureBox2);
            pnlTotalBorrow.Location = new Point(490, 130);
            pnlTotalBorrow.Name = "pnlTotalBorrow";
            pnlTotalBorrow.Size = new Size(220, 110);
            pnlTotalBorrow.TabIndex = 6;
            // 
            // lblLuotMuon
            // 
            lblLuotMuon.AutoSize = true;
            lblLuotMuon.ForeColor = Color.FromArgb(73, 52, 45);
            lblLuotMuon.Location = new Point(90, 69);
            lblLuotMuon.Name = "lblLuotMuon";
            lblLuotMuon.Size = new Size(94, 23);
            lblLuotMuon.TabIndex = 2;
            lblLuotMuon.Text = "Lượt Mượn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(58, 36, 30);
            label4.Location = new Point(81, 25);
            label4.Name = "label4";
            label4.Size = new Size(134, 31);
            label4.TabIndex = 1;
            label4.Text = "Lượt mượn";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(15, 25);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(60, 60);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // pnlTotalReaders
            // 
            pnlTotalReaders.BackColor = Color.FromArgb(255, 252, 250);
            pnlTotalReaders.Controls.Add(lblDocGia);
            pnlTotalReaders.Controls.Add(label2);
            pnlTotalReaders.Controls.Add(pictureBox1);
            pnlTotalReaders.Location = new Point(255, 130);
            pnlTotalReaders.Name = "pnlTotalReaders";
            pnlTotalReaders.Size = new Size(220, 110);
            pnlTotalReaders.TabIndex = 5;
            // 
            // lblDocGia
            // 
            lblDocGia.AutoSize = true;
            lblDocGia.ForeColor = Color.FromArgb(73, 52, 45);
            lblDocGia.Location = new Point(90, 65);
            lblDocGia.Name = "lblDocGia";
            lblDocGia.Size = new Size(70, 23);
            lblDocGia.TabIndex = 2;
            lblDocGia.Text = "Độc Giả";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(58, 36, 30);
            label2.Location = new Point(81, 25);
            label2.Name = "label2";
            label2.Size = new Size(95, 31);
            label2.TabIndex = 1;
            label2.Text = "Độc giả";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(60, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlTotalBooks
            // 
            pnlTotalBooks.BackColor = Color.FromArgb(255, 252, 250);
            pnlTotalBooks.Controls.Add(lblBooksTitle);
            pnlTotalBooks.Controls.Add(lblTotalBooks);
            pnlTotalBooks.Controls.Add(picTotalBooks);
            pnlTotalBooks.Location = new Point(20, 130);
            pnlTotalBooks.Name = "pnlTotalBooks";
            pnlTotalBooks.Size = new Size(220, 110);
            pnlTotalBooks.TabIndex = 4;
            // 
            // lblBooksTitle
            // 
            lblBooksTitle.AutoSize = true;
            lblBooksTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblBooksTitle.Location = new Point(90, 65);
            lblBooksTitle.Name = "lblBooksTitle";
            lblBooksTitle.Size = new Size(90, 23);
            lblBooksTitle.TabIndex = 2;
            lblBooksTitle.Text = "Tổng Sách";
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.AutoSize = true;
            lblTotalBooks.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBooks.ForeColor = Color.FromArgb(58, 36, 30);
            lblTotalBooks.Location = new Point(81, 27);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(122, 31);
            lblTotalBooks.TabIndex = 1;
            lblTotalBooks.Text = "Tổng sách";
            // 
            // picTotalBooks
            // 
            picTotalBooks.Image = (Image)resources.GetObject("picTotalBooks.Image");
            picTotalBooks.Location = new Point(15, 25);
            picTotalBooks.Name = "picTotalBooks";
            picTotalBooks.Size = new Size(60, 60);
            picTotalBooks.SizeMode = PictureBoxSizeMode.Zoom;
            picTotalBooks.TabIndex = 0;
            picTotalBooks.TabStop = false;
            // 
            // pnlDateTime
            // 
            pnlDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlDateTime.BackColor = Color.FromArgb(251, 209, 203);
            pnlDateTime.Controls.Add(lblTime);
            pnlDateTime.Controls.Add(lblDate);
            pnlDateTime.Location = new Point(755, 20);
            pnlDateTime.Name = "pnlDateTime";
            pnlDateTime.Size = new Size(195, 80);
            pnlDateTime.TabIndex = 3;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTime.ForeColor = Color.FromArgb(73, 52, 45);
            lblTime.Location = new Point(15, 43);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(80, 25);
            lblTime.TabIndex = 1;
            lblTime.Text = "21:30:45";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(73, 52, 45);
            lblDate.Location = new Point(15, 12);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(160, 25);
            lblDate.TabIndex = 0;
            lblDate.Text = "Thứ 4, 25/11/2026";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.ForeColor = Color.FromArgb(73, 52, 45);
            lblWelcome.Location = new Point(101, 85);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(139, 23);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Chào mừng bạn!";
            // 
            // lblAdminTitle
            // 
            lblAdminTitle.AutoSize = true;
            lblAdminTitle.BackColor = Color.Transparent;
            lblAdminTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdminTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblAdminTitle.Location = new Point(96, 25);
            lblAdminTitle.Name = "lblAdminTitle";
            lblAdminTitle.Size = new Size(333, 60);
            lblAdminTitle.TabIndex = 1;
            lblAdminTitle.Text = "Trang Quản Trị";
            // 
            // picAdmin
            // 
            picAdmin.BackColor = Color.Transparent;
            picAdmin.Image = (Image)resources.GetObject("picAdmin.Image");
            picAdmin.Location = new Point(25, 35);
            picAdmin.Name = "picAdmin";
            picAdmin.Size = new Size(65, 65);
            picAdmin.SizeMode = PictureBoxSizeMode.Zoom;
            picAdmin.TabIndex = 0;
            picAdmin.TabStop = false;
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            // 
            // UCHome
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(pnlHome);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCHome";
            Size = new Size(972, 653);
            pnlHome.ResumeLayout(false);
            pnlHome.PerformLayout();
            pnlNotification.ResumeLayout(false);
            pnlNotification.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBell).EndInit();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlChart.ResumeLayout(false);
            pnlChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picChart).EndInit();
            pnlTotalBorrow.ResumeLayout(false);
            pnlTotalBorrow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlTotalReaders.ResumeLayout(false);
            pnlTotalReaders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlTotalBooks.ResumeLayout(false);
            pnlTotalBooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTotalBooks).EndInit();
            pnlDateTime.ResumeLayout(false);
            pnlDateTime.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAdmin).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private Panel pnlHome;
        private Panel pnlNotification;
        private Label lblNotice4;
        private Label lblNotice3;
        private Label lblNotice2;
        private Label lblNotice1;
        private Label lblNotification;
        private PictureBox picBell;
        private Panel pnlChart;
        private Panel pnlChartArea;
        private RadioButton rdoYear;
        private RadioButton rdo30Days;
        private RadioButton rdo7Days;
        private PictureBox picChart;
        private Label lblChartTitle;
        private Panel pnlLowStock;
        private Label lblSachSapHet;
        private Label label6;
        private PictureBox pictureBox3;
        private Panel pnlTotalBorrow;
        private Label lblLuotMuon;
        private Label label4;
        private PictureBox pictureBox2;
        private Panel pnlTotalReaders;
        private Label lblDocGia;
        private Label label2;
        private PictureBox pictureBox1;
        private Panel pnlTotalBooks;
        private Label lblBooksTitle;
        private Label lblTotalBooks;
        private PictureBox picTotalBooks;
        private Panel pnlDateTime;
        private Label lblTime;
        private Label lblDate;
        private Label lblWelcome;
        private Label lblAdminTitle;
        private PictureBox picAdmin;
        private System.Windows.Forms.Timer timerClock;
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class FormAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdmin));
            pnlSidebar = new Panel();
            lblLogo = new Label();
            picLogo = new PictureBox();
            pnlLine = new Panel();
            rdoNavHome = new RadioButton();
            rdoNavReaders = new RadioButton();
            rdoNavBooks = new RadioButton();
            rdoNavBorrow = new RadioButton();
            rdoNavReports = new RadioButton();
            rdoNavSettings = new RadioButton();
            btnLogout = new Button();
            pnlMain = new Panel();
            ucHome1 = new UCHome();
            ucAdminReader1 = new UCAdminReader();
            ucAdminBook1 = new UCAdminBook();
            ucAdminBorrow1 = new UCAdminBorrow();
            ucAdminReport1 = new UCAdminReport();
            ucAdminSettings1 = new UCAdminSettings();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(73, 52, 45);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(picLogo);
            pnlSidebar.Controls.Add(pnlLine);
            pnlSidebar.Controls.Add(rdoNavHome);
            pnlSidebar.Controls.Add(rdoNavReaders);
            pnlSidebar.Controls.Add(rdoNavBooks);
            pnlSidebar.Controls.Add(rdoNavBorrow);
            pnlSidebar.Controls.Add(rdoNavReports);
            pnlSidebar.Controls.Add(rdoNavSettings);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(190, 653);
            pnlSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 85);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(190, 35);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "Thư Viện";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(58, 17);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(70, 65);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // pnlLine
            // 
            pnlLine.BackColor = Color.FromArgb(130, 105, 95);
            pnlLine.Location = new Point(15, 490);
            pnlLine.Name = "pnlLine";
            pnlLine.Size = new Size(160, 2);
            pnlLine.TabIndex = 7;
            // 
            // rdoNavHome
            // 
            rdoNavHome.Appearance = Appearance.Button;
            rdoNavHome.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavHome.Checked = true;
            rdoNavHome.FlatAppearance.BorderSize = 0;
            rdoNavHome.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavHome.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rdoNavHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavHome.FlatStyle = FlatStyle.Flat;
            rdoNavHome.ForeColor = Color.White;
            rdoNavHome.Location = new Point(7, 145);
            rdoNavHome.Name = "rdoNavHome";
            rdoNavHome.Size = new Size(180, 50);
            rdoNavHome.TabIndex = 1;
            rdoNavHome.TabStop = true;
            rdoNavHome.Text = "Trang Chủ";
            rdoNavHome.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavHome.UseVisualStyleBackColor = false;
            rdoNavHome.CheckedChanged += rdoNavHome_CheckedChanged;
            // 
            // rdoNavReaders
            // 
            rdoNavReaders.Appearance = Appearance.Button;
            rdoNavReaders.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavReaders.FlatAppearance.BorderSize = 0;
            rdoNavReaders.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavReaders.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rdoNavReaders.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavReaders.FlatStyle = FlatStyle.Flat;
            rdoNavReaders.ForeColor = Color.White;
            rdoNavReaders.Location = new Point(5, 195);
            rdoNavReaders.Name = "rdoNavReaders";
            rdoNavReaders.Size = new Size(180, 50);
            rdoNavReaders.TabIndex = 9;
            rdoNavReaders.Text = "Quản Lý Độc Giả";
            rdoNavReaders.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavReaders.UseVisualStyleBackColor = false;
            rdoNavReaders.CheckedChanged += rdoNavReaders_CheckedChanged;
            // 
            // rdoNavBooks
            // 
            rdoNavBooks.Appearance = Appearance.Button;
            rdoNavBooks.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavBooks.FlatAppearance.BorderSize = 0;
            rdoNavBooks.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavBooks.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rdoNavBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavBooks.FlatStyle = FlatStyle.Flat;
            rdoNavBooks.ForeColor = Color.White;
            rdoNavBooks.Location = new Point(5, 250);
            rdoNavBooks.Name = "rdoNavBooks";
            rdoNavBooks.Size = new Size(180, 50);
            rdoNavBooks.TabIndex = 10;
            rdoNavBooks.Text = "Quản Lý Sách";
            rdoNavBooks.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavBooks.UseVisualStyleBackColor = false;
            rdoNavBooks.CheckedChanged += rdoNavBooks_CheckedChanged;
            // 
            // rdoNavBorrow
            // 
            rdoNavBorrow.Appearance = Appearance.Button;
            rdoNavBorrow.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavBorrow.FlatAppearance.BorderSize = 0;
            rdoNavBorrow.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavBorrow.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rdoNavBorrow.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavBorrow.FlatStyle = FlatStyle.Flat;
            rdoNavBorrow.ForeColor = Color.White;
            rdoNavBorrow.Location = new Point(5, 305);
            rdoNavBorrow.Name = "rdoNavBorrow";
            rdoNavBorrow.Size = new Size(180, 50);
            rdoNavBorrow.TabIndex = 11;
            rdoNavBorrow.Text = "Quản Lý Mượn Trả";
            rdoNavBorrow.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavBorrow.UseVisualStyleBackColor = false;
            rdoNavBorrow.CheckedChanged += rdoNavBorrow_CheckedChanged;
            // 
            // rdoNavReports
            // 
            rdoNavReports.Appearance = Appearance.Button;
            rdoNavReports.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavReports.FlatAppearance.BorderSize = 0;
            rdoNavReports.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavReports.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rdoNavReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavReports.FlatStyle = FlatStyle.Flat;
            rdoNavReports.ForeColor = Color.White;
            rdoNavReports.Location = new Point(5, 360);
            rdoNavReports.Name = "rdoNavReports";
            rdoNavReports.Size = new Size(180, 50);
            rdoNavReports.TabIndex = 12;
            rdoNavReports.Text = "Thống Kê";
            rdoNavReports.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavReports.UseVisualStyleBackColor = false;
            rdoNavReports.CheckedChanged += rdoNavReports_CheckedChanged;
            // 
            // rdoNavSettings
            // 
            rdoNavSettings.Appearance = Appearance.Button;
            rdoNavSettings.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavSettings.FlatAppearance.BorderSize = 0;
            rdoNavSettings.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavSettings.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rdoNavSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavSettings.FlatStyle = FlatStyle.Flat;
            rdoNavSettings.ForeColor = Color.White;
            rdoNavSettings.Location = new Point(5, 415);
            rdoNavSettings.Name = "rdoNavSettings";
            rdoNavSettings.Size = new Size(180, 50);
            rdoNavSettings.TabIndex = 13;
            rdoNavSettings.Text = "Cài Đặt";
            rdoNavSettings.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavSettings.UseVisualStyleBackColor = false;
            rdoNavSettings.CheckedChanged += rdoNavSettings_CheckedChanged;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.FromArgb(90, 65, 58);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(5, 530);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(180, 50);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Đăng Xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(255, 245, 238);
            pnlMain.Controls.Add(ucHome1);
            pnlMain.Controls.Add(ucAdminReader1);
            pnlMain.Controls.Add(ucAdminBook1);
            pnlMain.Controls.Add(ucAdminBorrow1);
            pnlMain.Controls.Add(ucAdminReport1);
            pnlMain.Controls.Add(ucAdminSettings1);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(190, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(972, 653);
            pnlMain.TabIndex = 14;
            // 
            // ucHome1
            // 
            ucHome1.BackColor = Color.FromArgb(255, 245, 238);
            ucHome1.Dock = DockStyle.Fill;
            ucHome1.Font = new Font("Segoe UI", 10F);
            ucHome1.ForeColor = Color.FromArgb(73, 52, 45);
            ucHome1.Location = new Point(0, 0);
            ucHome1.Name = "ucHome1";
            ucHome1.Size = new Size(972, 653);
            ucHome1.TabIndex = 0;
            // 
            // ucAdminReader1
            // 
            ucAdminReader1.AutoScroll = true;
            ucAdminReader1.BackColor = Color.FromArgb(255, 245, 238);
            ucAdminReader1.Dock = DockStyle.Fill;
            ucAdminReader1.Font = new Font("Segoe UI", 10F);
            ucAdminReader1.ForeColor = Color.FromArgb(73, 52, 45);
            ucAdminReader1.Location = new Point(0, 0);
            ucAdminReader1.Name = "ucAdminReader1";
            ucAdminReader1.Size = new Size(972, 653);
            ucAdminReader1.TabIndex = 1;
            // 
            // ucAdminBook1
            // 
            ucAdminBook1.AutoScroll = true;
            ucAdminBook1.BackColor = Color.FromArgb(255, 245, 238);
            ucAdminBook1.Dock = DockStyle.Fill;
            ucAdminBook1.Font = new Font("Segoe UI", 10F);
            ucAdminBook1.ForeColor = Color.FromArgb(73, 52, 45);
            ucAdminBook1.Location = new Point(0, 0);
            ucAdminBook1.Name = "ucAdminBook1";
            ucAdminBook1.Size = new Size(972, 653);
            ucAdminBook1.TabIndex = 2;
            // 
            // ucAdminBorrow1
            // 
            ucAdminBorrow1.AutoScroll = true;
            ucAdminBorrow1.BackColor = Color.FromArgb(255, 245, 238);
            ucAdminBorrow1.Dock = DockStyle.Fill;
            ucAdminBorrow1.Font = new Font("Segoe UI", 10F);
            ucAdminBorrow1.ForeColor = Color.FromArgb(73, 52, 45);
            ucAdminBorrow1.Location = new Point(0, 0);
            ucAdminBorrow1.Name = "ucAdminBorrow1";
            ucAdminBorrow1.Size = new Size(972, 653);
            ucAdminBorrow1.TabIndex = 3;
            // 
            // ucAdminReport1
            // 
            ucAdminReport1.AutoScroll = true;
            ucAdminReport1.BackColor = Color.FromArgb(255, 245, 238);
            ucAdminReport1.Dock = DockStyle.Fill;
            ucAdminReport1.Font = new Font("Segoe UI", 10F);
            ucAdminReport1.ForeColor = Color.FromArgb(73, 52, 45);
            ucAdminReport1.Location = new Point(0, 0);
            ucAdminReport1.Name = "ucAdminReport1";
            ucAdminReport1.Size = new Size(972, 653);
            ucAdminReport1.TabIndex = 4;
            // 
            // ucAdminSettings1
            // 
            ucAdminSettings1.AutoScroll = true;
            ucAdminSettings1.BackColor = Color.FromArgb(255, 245, 238);
            ucAdminSettings1.Dock = DockStyle.Fill;
            ucAdminSettings1.Font = new Font("Segoe UI", 10F);
            ucAdminSettings1.ForeColor = Color.FromArgb(73, 52, 45);
            ucAdminSettings1.Location = new Point(0, 0);
            ucAdminSettings1.Name = "ucAdminSettings1";
            ucAdminSettings1.Size = new Size(972, 653);
            ucAdminSettings1.TabIndex = 5;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            ClientSize = new Size(1162, 653);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            MinimumSize = new Size(1000, 640);
            Name = "FormAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thư viện - Admin";
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlMain.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
        private Panel pnlSidebar;
        private Label lblLogo;
        private PictureBox picLogo;
        private Panel pnlLine;
        private RadioButton rdoNavHome;
        private Button btnLogout;
        private RadioButton rdoNavReaders;
        private RadioButton rdoNavBooks;
        private RadioButton rdoNavBorrow;
        private RadioButton rdoNavReports;
        private RadioButton rdoNavSettings;
        private Panel pnlMain;
        private UCHome ucHome1;
        private UCAdminReader ucAdminReader1;
        private UCAdminBook ucAdminBook1;
        private UCAdminBorrow ucAdminBorrow1;
        private UCAdminReport ucAdminReport1;
        private UCAdminSettings ucAdminSettings1;
    }
}

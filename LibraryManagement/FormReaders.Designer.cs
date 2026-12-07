using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class FormReaders
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReaders));
            panel1 = new Panel();
            picLogo = new PictureBox();
            lblLogo = new Label();
            lblRole = new Label();
            rdoNavSearch = new RadioButton();
            rdoNavBorrow = new RadioButton();
            rdoNavProfile = new RadioButton();
            pnlLine = new Panel();
            btnLogout = new Button();
            panel2 = new Panel();
            ucSearchBooks1 = new UCSearchBooks();
            ucReaderBorrow1 = new UCReaderBorrow();
            ucReaderProfile1 = new UCReaderProfile();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(73, 52, 45);
            panel1.Controls.Add(picLogo);
            panel1.Controls.Add(lblLogo);
            panel1.Controls.Add(lblRole);
            panel1.Controls.Add(rdoNavSearch);
            panel1.Controls.Add(rdoNavBorrow);
            panel1.Controls.Add(rdoNavProfile);
            panel1.Controls.Add(pnlLine);
            panel1.Controls.Add(btnLogout);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(190, 653);
            panel1.TabIndex = 1;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(58, 17);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(70, 65);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(255, 255, 255);
            lblLogo.Location = new Point(0, 85);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(190, 35);
            lblLogo.TabIndex = 3;
            lblLogo.Text = "Thư Viện";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(234, 217, 204);
            lblRole.Location = new Point(0, 120);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(190, 25);
            lblRole.TabIndex = 4;
            lblRole.Text = "ĐỘC GIẢ";
            lblRole.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rdoNavSearch
            // 
            rdoNavSearch.Appearance = Appearance.Button;
            rdoNavSearch.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavSearch.Checked = true;
            rdoNavSearch.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoNavSearch.FlatAppearance.BorderSize = 0;
            rdoNavSearch.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavSearch.FlatStyle = FlatStyle.Flat;
            rdoNavSearch.ForeColor = Color.White;
            rdoNavSearch.Location = new Point(5, 160);
            rdoNavSearch.Name = "rdoNavSearch";
            rdoNavSearch.Size = new Size(180, 50);
            rdoNavSearch.TabIndex = 5;
            rdoNavSearch.TabStop = true;
            rdoNavSearch.Text = "Tra cứu sách";
            rdoNavSearch.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavSearch.UseVisualStyleBackColor = false;
            rdoNavSearch.CheckedChanged += rdoNavSearch_CheckedChanged;
            // 
            // rdoNavBorrow
            // 
            rdoNavBorrow.Appearance = Appearance.Button;
            rdoNavBorrow.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavBorrow.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoNavBorrow.FlatAppearance.BorderSize = 0;
            rdoNavBorrow.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavBorrow.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavBorrow.FlatStyle = FlatStyle.Flat;
            rdoNavBorrow.ForeColor = Color.White;
            rdoNavBorrow.Location = new Point(5, 215);
            rdoNavBorrow.Name = "rdoNavBorrow";
            rdoNavBorrow.Size = new Size(180, 50);
            rdoNavBorrow.TabIndex = 6;
            rdoNavBorrow.Text = "Phiếu mượn trả";
            rdoNavBorrow.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavBorrow.UseVisualStyleBackColor = false;
            rdoNavBorrow.CheckedChanged += rdoNavBorrow_CheckedChanged;
            // 
            // rdoNavProfile
            // 
            rdoNavProfile.Appearance = Appearance.Button;
            rdoNavProfile.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavProfile.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoNavProfile.FlatAppearance.BorderSize = 0;
            rdoNavProfile.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rdoNavProfile.FlatStyle = FlatStyle.Flat;
            rdoNavProfile.ForeColor = Color.White;
            rdoNavProfile.Location = new Point(5, 270);
            rdoNavProfile.Name = "rdoNavProfile";
            rdoNavProfile.Size = new Size(180, 50);
            rdoNavProfile.TabIndex = 7;
            rdoNavProfile.Text = "Thông tin cá nhân";
            rdoNavProfile.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavProfile.UseVisualStyleBackColor = false;
            rdoNavProfile.CheckedChanged += rdoNavProfile_CheckedChanged;
            // 
            // pnlLine
            // 
            pnlLine.BackColor = Color.FromArgb(130, 105, 95);
            pnlLine.Location = new Point(15, 338);
            pnlLine.Name = "pnlLine";
            pnlLine.Size = new Size(160, 2);
            pnlLine.TabIndex = 8;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.FromArgb(90, 65, 58);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(5, 575);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(180, 48);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 245, 238);
            panel2.Controls.Add(ucReaderBorrow1);
            panel2.Controls.Add(ucReaderProfile1);
            panel2.Controls.Add(ucSearchBooks1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(190, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(972, 653);
            panel2.TabIndex = 10;
            // 
            // ucSearchBooks1
            // 
            ucSearchBooks1.AutoScroll = true;
            ucSearchBooks1.AutoScrollMinSize = new Size(950, 630);
            ucSearchBooks1.BackColor = Color.FromArgb(255, 245, 238);
            ucSearchBooks1.Dock = DockStyle.Fill;
            ucSearchBooks1.Font = new Font("Segoe UI", 10F);
            ucSearchBooks1.ForeColor = Color.FromArgb(73, 52, 45);
            ucSearchBooks1.Location = new Point(0, 0);
            ucSearchBooks1.Name = "ucSearchBooks1";
            ucSearchBooks1.Size = new Size(972, 653);
            ucSearchBooks1.TabIndex = 11;
            // 
            // ucReaderBorrow1
            // 
            ucReaderBorrow1.AutoScroll = true;
            ucReaderBorrow1.AutoScrollMinSize = new Size(950, 630);
            ucReaderBorrow1.BackColor = Color.FromArgb(255, 245, 238);
            ucReaderBorrow1.Dock = DockStyle.Fill;
            ucReaderBorrow1.Font = new Font("Segoe UI", 10F);
            ucReaderBorrow1.ForeColor = Color.FromArgb(73, 52, 45);
            ucReaderBorrow1.Location = new Point(0, 0);
            ucReaderBorrow1.Name = "ucReaderBorrow1";
            ucReaderBorrow1.Size = new Size(972, 653);
            ucReaderBorrow1.TabIndex = 12;
            // 
            // ucReaderProfile1
            // 
            ucReaderProfile1.AutoScroll = true;
            ucReaderProfile1.AutoScrollMinSize = new Size(950, 630);
            ucReaderProfile1.BackColor = Color.FromArgb(255, 245, 238);
            ucReaderProfile1.Dock = DockStyle.Fill;
            ucReaderProfile1.Font = new Font("Segoe UI", 10F);
            ucReaderProfile1.ForeColor = Color.FromArgb(73, 52, 45);
            ucReaderProfile1.Location = new Point(0, 0);
            ucReaderProfile1.Name = "ucReaderProfile1";
            ucReaderProfile1.Size = new Size(972, 653);
            ucReaderProfile1.TabIndex = 13;
            // 
            // FormReaders
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            ClientSize = new Size(1162, 653);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            MinimumSize = new Size(1000, 640);
            Name = "FormReaders";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thư viện - Độc giả";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private Panel panel1 = null!;
        private PictureBox picLogo = null!;
        private Label lblLogo = null!;
        private Label lblRole = null!;
        private RadioButton rdoNavSearch = null!;
        private RadioButton rdoNavBorrow = null!;
        private RadioButton rdoNavProfile = null!;
        private Panel pnlLine = null!;
        private Button btnLogout = null!;
        private Panel panel2 = null!;
        private UCSearchBooks ucSearchBooks1 = null!;
        private UCReaderBorrow ucReaderBorrow1 = null!;
        private UCReaderProfile ucReaderProfile1 = null!;
    }
}

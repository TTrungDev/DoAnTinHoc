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
            components = new System.ComponentModel.Container();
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
            SuspendLayout();
            panel1.SuspendLayout();
            pnlLine.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            // panel1
            panel1.Location = new Point(0, 0);
            panel1.Size = new Size(190, 653);
            panel1.Name = "panel1";
            panel1.TabIndex = 1;
            panel1.BackColor = Color.FromArgb(73, 52, 45);
            panel1.Dock = DockStyle.Left;
            // picLogo
            picLogo.Location = new Point(58, 17);
            picLogo.Size = new Size(70, 65);
            picLogo.Name = "picLogo";
            picLogo.TabIndex = 2;
            picLogo.Image = (Image?)resources.GetObject("picLogo.Image");
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;
            // lblLogo
            lblLogo.Location = new Point(0, 85);
            lblLogo.Size = new Size(190, 35);
            lblLogo.Name = "lblLogo";
            lblLogo.TabIndex = 3;
            lblLogo.Text = "Thư Viện";
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(255, 255, 255);
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // lblRole
            lblRole.Location = new Point(0, 120);
            lblRole.Size = new Size(190, 25);
            lblRole.Name = "lblRole";
            lblRole.TabIndex = 4;
            lblRole.Text = "ĐỘC GIẢ";
            lblRole.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(234, 217, 204);
            lblRole.TextAlign = ContentAlignment.MiddleLeft;
            lblRole.TextAlign = ContentAlignment.MiddleCenter;
            // rdoNavSearch
            rdoNavSearch.Location = new Point(5, 160);
            rdoNavSearch.Size = new Size(180, 50);
            rdoNavSearch.Name = "rdoNavSearch";
            rdoNavSearch.TabIndex = 5;
            rdoNavSearch.Text = "Tra cứu sách";
            rdoNavSearch.Appearance = Appearance.Button;
            rdoNavSearch.AutoSize = false;
            rdoNavSearch.AutoCheck = true;
            rdoNavSearch.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavSearch.ForeColor = Color.White;
            rdoNavSearch.FlatStyle = FlatStyle.Flat;
            rdoNavSearch.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavSearch.UseVisualStyleBackColor = false;
            rdoNavSearch.Checked = true;
            rdoNavSearch.FlatAppearance.BorderSize = 0;
            rdoNavSearch.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoNavSearch.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            // rdoNavBorrow
            rdoNavBorrow.Location = new Point(5, 215);
            rdoNavBorrow.Size = new Size(180, 50);
            rdoNavBorrow.Name = "rdoNavBorrow";
            rdoNavBorrow.TabIndex = 6;
            rdoNavBorrow.Text = "Phiếu mượn trả";
            rdoNavBorrow.Appearance = Appearance.Button;
            rdoNavBorrow.AutoSize = false;
            rdoNavBorrow.AutoCheck = true;
            rdoNavBorrow.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavBorrow.ForeColor = Color.White;
            rdoNavBorrow.FlatStyle = FlatStyle.Flat;
            rdoNavBorrow.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavBorrow.UseVisualStyleBackColor = false;
            rdoNavBorrow.Checked = false;
            rdoNavBorrow.FlatAppearance.BorderSize = 0;
            rdoNavBorrow.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoNavBorrow.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavBorrow.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            // rdoNavProfile
            rdoNavProfile.Location = new Point(5, 270);
            rdoNavProfile.Size = new Size(180, 50);
            rdoNavProfile.Name = "rdoNavProfile";
            rdoNavProfile.TabIndex = 7;
            rdoNavProfile.Text = "Thông tin cá nhân";
            rdoNavProfile.Appearance = Appearance.Button;
            rdoNavProfile.AutoSize = false;
            rdoNavProfile.AutoCheck = true;
            rdoNavProfile.BackColor = Color.FromArgb(73, 52, 45);
            rdoNavProfile.ForeColor = Color.White;
            rdoNavProfile.FlatStyle = FlatStyle.Flat;
            rdoNavProfile.TextAlign = ContentAlignment.MiddleCenter;
            rdoNavProfile.UseVisualStyleBackColor = false;
            rdoNavProfile.Checked = false;
            rdoNavProfile.FlatAppearance.BorderSize = 0;
            rdoNavProfile.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoNavProfile.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rdoNavProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            // pnlLine
            pnlLine.Location = new Point(15, 338);
            pnlLine.Size = new Size(160, 2);
            pnlLine.Name = "pnlLine";
            pnlLine.TabIndex = 8;
            pnlLine.BackColor = Color.FromArgb(130, 105, 95);
            // btnLogout
            btnLogout.Location = new Point(5, 575);
            btnLogout.Size = new Size(180, 48);
            btnLogout.Name = "btnLogout";
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Đăng xuất";
            btnLogout.BackColor = Color.FromArgb(235, 96, 80);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.BackColor = Color.FromArgb(90, 65, 58);
            // panel2
            panel2.Location = new Point(190, 0);
            panel2.Size = new Size(972, 653);
            panel2.Name = "panel2";
            panel2.TabIndex = 10;
            panel2.BackColor = Color.FromArgb(255, 245, 238);
            panel2.Dock = DockStyle.Fill;
            // ucSearchBooks1
            ucSearchBooks1.Location = new Point(0, 0);
            ucSearchBooks1.Size = new Size(972, 653);
            ucSearchBooks1.Name = "ucSearchBooks1";
            ucSearchBooks1.TabIndex = 11;
            ucSearchBooks1.Dock = DockStyle.Fill;
            ucSearchBooks1.Visible = true;
            // ucReaderBorrow1
            ucReaderBorrow1.Location = new Point(0, 0);
            ucReaderBorrow1.Size = new Size(972, 653);
            ucReaderBorrow1.Name = "ucReaderBorrow1";
            ucReaderBorrow1.TabIndex = 12;
            ucReaderBorrow1.Dock = DockStyle.Fill;
            ucReaderBorrow1.Visible = true;
            // ucReaderProfile1
            ucReaderProfile1.Location = new Point(0, 0);
            ucReaderProfile1.Size = new Size(972, 653);
            ucReaderProfile1.Name = "ucReaderProfile1";
            ucReaderProfile1.TabIndex = 13;
            ucReaderProfile1.Dock = DockStyle.Fill;
            ucReaderProfile1.Visible = true;
            this.Controls.Add(panel2);
            this.Controls.Add(panel1);
            panel1.Controls.Add(picLogo);
            panel1.Controls.Add(lblLogo);
            panel1.Controls.Add(lblRole);
            panel1.Controls.Add(rdoNavSearch);
            panel1.Controls.Add(rdoNavBorrow);
            panel1.Controls.Add(rdoNavProfile);
            panel1.Controls.Add(pnlLine);
            panel1.Controls.Add(btnLogout);
            panel2.Controls.Add(ucSearchBooks1);
            panel2.Controls.Add(ucReaderBorrow1);
            panel2.Controls.Add(ucReaderProfile1);
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            ForeColor = Color.FromArgb(73, 52, 45);
            Font = new Font("Segoe UI", 10F);
            Name = "FormReaders";
            ClientSize = new Size(1162, 653);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thư viện - Độc giả";
            rdoNavSearch.CheckedChanged += rdoNavSearch_CheckedChanged;
            rdoNavBorrow.CheckedChanged += rdoNavBorrow_CheckedChanged;
            rdoNavProfile.CheckedChanged += rdoNavProfile_CheckedChanged;
            btnLogout.Click += btnLogout_Click;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panel2.ResumeLayout(false);
            pnlLine.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlLine.PerformLayout();
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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

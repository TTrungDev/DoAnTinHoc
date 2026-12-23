using System.Drawing;
using System.Windows.Forms;
namespace LibraryManagement
{
    partial class FormLibrarian
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            ucAuthorPublisher1 = new UCAuthorPublisher();
            ucCategory1 = new UCCategory();
            ucBook1 = new UCBook();
            ucReader1 = new UCReader();
            ucBorrowRecord1 = new UCBorrowRecord();
            ucReturnRecord1 = new UCReturnRecord();
            ucStatistical1 = new UCStatistical();
            ucOverdue1 = new UCOverdue();
            panel1 = new Panel();
            rbtnAuPu = new RadioButton();
            lblLibraryBrand = new Label();
            lblLibraryRole = new Label();
            pnlSidebarDivider = new Panel();
            btnLogOut = new Button();
            rbtnStatistical = new RadioButton();
            rbtnOverdue = new RadioButton();
            rbtnReturnRecord = new RadioButton();
            rbtnReader = new RadioButton();
            rbtnBook = new RadioButton();
            rbtnBorrowRecord = new RadioButton();
            rbtnCategory = new RadioButton();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 245, 238);
            panel2.Controls.Add(ucAuthorPublisher1);
            panel2.Controls.Add(ucCategory1);
            panel2.Controls.Add(ucBook1);
            panel2.Controls.Add(ucReader1);
            panel2.Controls.Add(ucBorrowRecord1);
            panel2.Controls.Add(ucReturnRecord1);
            panel2.Controls.Add(ucStatistical1);
            panel2.Controls.Add(ucOverdue1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(190, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(972, 653);
            panel2.TabIndex = 6;
            // 
            // ucAuthorPublisher1
            // 
            ucAuthorPublisher1.AutoScroll = true;
            ucAuthorPublisher1.AutoScrollMinSize = new Size(950, 630);
            ucAuthorPublisher1.BackColor = Color.FromArgb(255, 245, 238);
            ucAuthorPublisher1.Dock = DockStyle.Fill;
            ucAuthorPublisher1.Font = new Font("Segoe UI", 10F);
            ucAuthorPublisher1.ForeColor = Color.FromArgb(73, 52, 45);
            ucAuthorPublisher1.Location = new Point(0, 0);
            ucAuthorPublisher1.Name = "ucAuthorPublisher1";
            ucAuthorPublisher1.Size = new Size(972, 653);
            ucAuthorPublisher1.TabIndex = 7;
            // 
            // ucCategory1
            // 
            ucCategory1.AutoScroll = true;
            ucCategory1.BackColor = Color.FromArgb(255, 245, 238);
            ucCategory1.Dock = DockStyle.Fill;
            ucCategory1.Font = new Font("Segoe UI", 10F);
            ucCategory1.ForeColor = Color.FromArgb(73, 52, 45);
            ucCategory1.Location = new Point(0, 0);
            ucCategory1.Name = "ucCategory1";
            ucCategory1.Size = new Size(972, 653);
            ucCategory1.TabIndex = 0;
            // 
            // ucBook1
            // 
            ucBook1.AutoScroll = true;
            ucBook1.BackColor = Color.FromArgb(255, 245, 238);
            ucBook1.Dock = DockStyle.Fill;
            ucBook1.Font = new Font("Segoe UI", 10F);
            ucBook1.ForeColor = Color.FromArgb(73, 52, 45);
            ucBook1.Location = new Point(0, 0);
            ucBook1.Name = "ucBook1";
            ucBook1.Size = new Size(972, 653);
            ucBook1.TabIndex = 1;
            // 
            // ucReader1
            // 
            ucReader1.AutoScroll = true;
            ucReader1.BackColor = Color.FromArgb(255, 245, 238);
            ucReader1.Dock = DockStyle.Fill;
            ucReader1.Font = new Font("Segoe UI", 10F);
            ucReader1.ForeColor = Color.FromArgb(73, 52, 45);
            ucReader1.Location = new Point(0, 0);
            ucReader1.Name = "ucReader1";
            ucReader1.Size = new Size(972, 653);
            ucReader1.TabIndex = 2;
            // 
            // ucBorrowRecord1
            // 
            ucBorrowRecord1.AutoScroll = true;
            ucBorrowRecord1.BackColor = Color.FromArgb(255, 245, 238);
            ucBorrowRecord1.Dock = DockStyle.Fill;
            ucBorrowRecord1.Font = new Font("Segoe UI", 10F);
            ucBorrowRecord1.ForeColor = Color.FromArgb(73, 52, 45);
            ucBorrowRecord1.Location = new Point(0, 0);
            ucBorrowRecord1.Name = "ucBorrowRecord1";
            ucBorrowRecord1.Size = new Size(972, 653);
            ucBorrowRecord1.TabIndex = 3;
            // 
            // ucReturnRecord1
            // 
            ucReturnRecord1.AutoScroll = true;
            ucReturnRecord1.BackColor = Color.FromArgb(255, 245, 238);
            ucReturnRecord1.Dock = DockStyle.Fill;
            ucReturnRecord1.Font = new Font("Segoe UI", 10F);
            ucReturnRecord1.ForeColor = Color.FromArgb(73, 52, 45);
            ucReturnRecord1.Location = new Point(0, 0);
            ucReturnRecord1.Name = "ucReturnRecord1";
            ucReturnRecord1.Size = new Size(972, 653);
            ucReturnRecord1.TabIndex = 4;
            // 
            // ucStatistical1
            // 
            ucStatistical1.AutoScroll = true;
            ucStatistical1.BackColor = Color.FromArgb(255, 245, 238);
            ucStatistical1.Dock = DockStyle.Fill;
            ucStatistical1.Font = new Font("Segoe UI", 10F);
            ucStatistical1.ForeColor = Color.FromArgb(73, 52, 45);
            ucStatistical1.Location = new Point(0, 0);
            ucStatistical1.Name = "ucStatistical1";
            ucStatistical1.Size = new Size(972, 653);
            ucStatistical1.TabIndex = 6;
            // 
            // ucOverdue1
            // 
            ucOverdue1.AutoScroll = true;
            ucOverdue1.BackColor = Color.FromArgb(255, 245, 238);
            ucOverdue1.Dock = DockStyle.Fill;
            ucOverdue1.Font = new Font("Segoe UI", 10F);
            ucOverdue1.ForeColor = Color.FromArgb(73, 52, 45);
            ucOverdue1.Location = new Point(0, 0);
            ucOverdue1.Name = "ucOverdue1";
            ucOverdue1.Size = new Size(972, 653);
            ucOverdue1.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(73, 52, 45);
            panel1.Controls.Add(rbtnAuPu);
            panel1.Controls.Add(lblLibraryBrand);
            panel1.Controls.Add(lblLibraryRole);
            panel1.Controls.Add(pnlSidebarDivider);
            panel1.Controls.Add(btnLogOut);
            panel1.Controls.Add(rbtnStatistical);
            panel1.Controls.Add(rbtnOverdue);
            panel1.Controls.Add(rbtnReturnRecord);
            panel1.Controls.Add(rbtnReader);
            panel1.Controls.Add(rbtnBook);
            panel1.Controls.Add(rbtnBorrowRecord);
            panel1.Controls.Add(rbtnCategory);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(190, 653);
            panel1.TabIndex = 9;
            // 
            // rbtnAuPu
            // 
            rbtnAuPu.Appearance = Appearance.Button;
            rbtnAuPu.BackColor = Color.FromArgb(73, 52, 45);
            rbtnAuPu.Cursor = Cursors.Hand;
            rbtnAuPu.FlatAppearance.BorderSize = 0;
            rbtnAuPu.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnAuPu.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnAuPu.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnAuPu.FlatStyle = FlatStyle.Flat;
            rbtnAuPu.Font = new Font("Segoe UI", 10.8F);
            rbtnAuPu.ForeColor = Color.White;
            rbtnAuPu.Location = new Point(5, 250);
            rbtnAuPu.Name = "rbtnAuPu";
            rbtnAuPu.Size = new Size(180, 50);
            rbtnAuPu.TabIndex = 8;
            rbtnAuPu.TabStop = true;
            rbtnAuPu.Text = "Tác giả và NXB";
            rbtnAuPu.TextAlign = ContentAlignment.MiddleCenter;
            rbtnAuPu.UseVisualStyleBackColor = false;
            rbtnAuPu.CheckedChanged += rbtnAuPu_CheckedChanged;
            // 
            // lblLibraryBrand
            // 
            lblLibraryBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLibraryBrand.ForeColor = Color.White;
            lblLibraryBrand.Location = new Point(0, 10);
            lblLibraryBrand.Name = "lblLibraryBrand";
            lblLibraryBrand.Size = new Size(190, 33);
            lblLibraryBrand.TabIndex = 1;
            lblLibraryBrand.Text = "Thư Viện";
            lblLibraryBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLibraryRole
            // 
            lblLibraryRole.Font = new Font("Segoe UI", 9F);
            lblLibraryRole.ForeColor = Color.FromArgb(224, 207, 196);
            lblLibraryRole.Location = new Point(0, 43);
            lblLibraryRole.Name = "lblLibraryRole";
            lblLibraryRole.Size = new Size(190, 23);
            lblLibraryRole.TabIndex = 2;
            lblLibraryRole.Text = "THỦ THƯ";
            lblLibraryRole.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSidebarDivider
            // 
            pnlSidebarDivider.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebarDivider.BackColor = Color.FromArgb(130, 105, 95);
            pnlSidebarDivider.Location = new Point(15, 545);
            pnlSidebarDivider.Name = "pnlSidebarDivider";
            pnlSidebarDivider.Size = new Size(160, 2);
            pnlSidebarDivider.TabIndex = 3;
            // 
            // btnLogOut
            // 
            btnLogOut.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogOut.BackColor = Color.FromArgb(90, 65, 58);
            btnLogOut.Cursor = Cursors.Hand;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            btnLogOut.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            btnLogOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI", 10.8F);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.Location = new Point(5, 565);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(180, 50);
            btnLogOut.TabIndex = 7;
            btnLogOut.Text = "Đăng xuất";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // rbtnStatistical
            // 
            rbtnStatistical.Appearance = Appearance.Button;
            rbtnStatistical.BackColor = Color.FromArgb(73, 52, 45);
            rbtnStatistical.Cursor = Cursors.Hand;
            rbtnStatistical.FlatAppearance.BorderSize = 0;
            rbtnStatistical.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnStatistical.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnStatistical.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnStatistical.FlatStyle = FlatStyle.Flat;
            rbtnStatistical.Font = new Font("Segoe UI", 10.8F);
            rbtnStatistical.ForeColor = Color.White;
            rbtnStatistical.Location = new Point(5, 470);
            rbtnStatistical.Name = "rbtnStatistical";
            rbtnStatistical.Size = new Size(180, 50);
            rbtnStatistical.TabIndex = 6;
            rbtnStatistical.TabStop = true;
            rbtnStatistical.Text = "Thống kê";
            rbtnStatistical.TextAlign = ContentAlignment.MiddleCenter;
            rbtnStatistical.UseVisualStyleBackColor = false;
            rbtnStatistical.CheckedChanged += rbtnStatistical_CheckedChanged;
            // 
            // rbtnOverdue
            // 
            rbtnOverdue.Appearance = Appearance.Button;
            rbtnOverdue.BackColor = Color.FromArgb(73, 52, 45);
            rbtnOverdue.Cursor = Cursors.Hand;
            rbtnOverdue.FlatAppearance.BorderSize = 0;
            rbtnOverdue.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnOverdue.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnOverdue.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnOverdue.FlatStyle = FlatStyle.Flat;
            rbtnOverdue.Font = new Font("Segoe UI", 10.8F);
            rbtnOverdue.ForeColor = Color.White;
            rbtnOverdue.Location = new Point(5, 415);
            rbtnOverdue.Name = "rbtnOverdue";
            rbtnOverdue.Size = new Size(180, 50);
            rbtnOverdue.TabIndex = 5;
            rbtnOverdue.TabStop = true;
            rbtnOverdue.Text = "Quá hạn";
            rbtnOverdue.TextAlign = ContentAlignment.MiddleCenter;
            rbtnOverdue.UseVisualStyleBackColor = false;
            rbtnOverdue.CheckedChanged += rbtnOverdue_CheckedChanged;
            // 
            // rbtnReturnRecord
            // 
            rbtnReturnRecord.Appearance = Appearance.Button;
            rbtnReturnRecord.BackColor = Color.FromArgb(73, 52, 45);
            rbtnReturnRecord.Cursor = Cursors.Hand;
            rbtnReturnRecord.FlatAppearance.BorderSize = 0;
            rbtnReturnRecord.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnReturnRecord.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnReturnRecord.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnReturnRecord.FlatStyle = FlatStyle.Flat;
            rbtnReturnRecord.Font = new Font("Segoe UI", 10.8F);
            rbtnReturnRecord.ForeColor = Color.White;
            rbtnReturnRecord.Location = new Point(5, 360);
            rbtnReturnRecord.Name = "rbtnReturnRecord";
            rbtnReturnRecord.Size = new Size(180, 50);
            rbtnReturnRecord.TabIndex = 4;
            rbtnReturnRecord.TabStop = true;
            rbtnReturnRecord.Text = "Trả sách";
            rbtnReturnRecord.TextAlign = ContentAlignment.MiddleCenter;
            rbtnReturnRecord.UseVisualStyleBackColor = false;
            rbtnReturnRecord.CheckedChanged += rbtnReturnRecord_CheckedChanged;
            // 
            // rbtnReader
            // 
            rbtnReader.Appearance = Appearance.Button;
            rbtnReader.BackColor = Color.FromArgb(73, 52, 45);
            rbtnReader.Cursor = Cursors.Hand;
            rbtnReader.FlatAppearance.BorderSize = 0;
            rbtnReader.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnReader.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnReader.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnReader.FlatStyle = FlatStyle.Flat;
            rbtnReader.Font = new Font("Segoe UI", 10.8F);
            rbtnReader.ForeColor = Color.White;
            rbtnReader.Location = new Point(5, 195);
            rbtnReader.Name = "rbtnReader";
            rbtnReader.Size = new Size(180, 50);
            rbtnReader.TabIndex = 2;
            rbtnReader.TabStop = true;
            rbtnReader.Text = "Độc giả";
            rbtnReader.TextAlign = ContentAlignment.MiddleCenter;
            rbtnReader.UseVisualStyleBackColor = false;
            rbtnReader.CheckedChanged += rbtnReader_CheckedChanged;
            // 
            // rbtnBook
            // 
            rbtnBook.Appearance = Appearance.Button;
            rbtnBook.BackColor = Color.FromArgb(73, 52, 45);
            rbtnBook.Cursor = Cursors.Hand;
            rbtnBook.FlatAppearance.BorderSize = 0;
            rbtnBook.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnBook.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnBook.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnBook.FlatStyle = FlatStyle.Flat;
            rbtnBook.Font = new Font("Segoe UI", 10.8F);
            rbtnBook.ForeColor = Color.White;
            rbtnBook.Location = new Point(5, 140);
            rbtnBook.Name = "rbtnBook";
            rbtnBook.Size = new Size(180, 50);
            rbtnBook.TabIndex = 1;
            rbtnBook.TabStop = true;
            rbtnBook.Text = "Sách";
            rbtnBook.TextAlign = ContentAlignment.MiddleCenter;
            rbtnBook.UseVisualStyleBackColor = false;
            rbtnBook.CheckedChanged += rbtnBook_CheckedChanged;
            // 
            // rbtnBorrowRecord
            // 
            rbtnBorrowRecord.Appearance = Appearance.Button;
            rbtnBorrowRecord.BackColor = Color.FromArgb(73, 52, 45);
            rbtnBorrowRecord.Cursor = Cursors.Hand;
            rbtnBorrowRecord.FlatAppearance.BorderSize = 0;
            rbtnBorrowRecord.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnBorrowRecord.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnBorrowRecord.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnBorrowRecord.FlatStyle = FlatStyle.Flat;
            rbtnBorrowRecord.Font = new Font("Segoe UI", 10.8F);
            rbtnBorrowRecord.ForeColor = Color.White;
            rbtnBorrowRecord.Location = new Point(5, 305);
            rbtnBorrowRecord.Name = "rbtnBorrowRecord";
            rbtnBorrowRecord.Size = new Size(180, 50);
            rbtnBorrowRecord.TabIndex = 3;
            rbtnBorrowRecord.TabStop = true;
            rbtnBorrowRecord.Text = "Mượn sách";
            rbtnBorrowRecord.TextAlign = ContentAlignment.MiddleCenter;
            rbtnBorrowRecord.UseVisualStyleBackColor = false;
            rbtnBorrowRecord.CheckedChanged += rbtnBorrowRecord_CheckedChanged;
            // 
            // rbtnCategory
            // 
            rbtnCategory.Appearance = Appearance.Button;
            rbtnCategory.BackColor = Color.FromArgb(73, 52, 45);
            rbtnCategory.Checked = true;
            rbtnCategory.Cursor = Cursors.Hand;
            rbtnCategory.FlatAppearance.BorderSize = 0;
            rbtnCategory.FlatAppearance.CheckedBackColor = Color.FromArgb(235, 96, 80);
            rbtnCategory.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 78, 65);
            rbtnCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 72, 63);
            rbtnCategory.FlatStyle = FlatStyle.Flat;
            rbtnCategory.Font = new Font("Segoe UI", 10.8F);
            rbtnCategory.ForeColor = Color.White;
            rbtnCategory.Location = new Point(5, 85);
            rbtnCategory.Name = "rbtnCategory";
            rbtnCategory.Size = new Size(180, 50);
            rbtnCategory.TabIndex = 0;
            rbtnCategory.TabStop = true;
            rbtnCategory.Text = "Thể loại";
            rbtnCategory.TextAlign = ContentAlignment.MiddleCenter;
            rbtnCategory.UseVisualStyleBackColor = false;
            rbtnCategory.CheckedChanged += rbtnCategory_CheckedChanged;
            // 
            // FormLibrarian
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            ClientSize = new Size(1162, 653);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1162, 690);
            Name = "FormLibrarian";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Thư Viện (Thủ Thư)";
            Load += FormLibrarian_Load;
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel panel1;
        private RadioButton rbtnStatistical;
        private RadioButton rbtnOverdue;
        private RadioButton rbtnReturnRecord;
        private RadioButton rbtnBorrowRecord;
        private RadioButton rbtnReader;
        private RadioButton rbtnBook;
        private RadioButton rbtnCategory;
        private Button btnLogOut;
        private UCBook ucBook1;
        private UCCategory ucCategory1;
        private UCStatistical ucStatistical1;
        private UCOverdue ucOverdue1;
        private UCReturnRecord ucReturnRecord1;
        private UCBorrowRecord ucBorrowRecord1;
        private UCReader ucReader1;
        private Label lblLibraryBrand;
        private Label lblLibraryRole;
        private Panel pnlSidebarDivider;
        private RadioButton rbtnAuPu;
        private UCAuthorPublisher ucAuthorPublisher1;
    }
}
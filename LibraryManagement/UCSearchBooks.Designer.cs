using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCSearchBooks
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
            lblTitle = new Label();
            lblDemo = new Label();
            panel4 = new Panel();
            lblSearchTitle = new Label();
            rdoSearchName = new RadioButton();
            rdoSearchAuthor = new RadioButton();
            rdoSearchCategory = new RadioButton();
            txtBookSearch = new TextBox();
            btnSearchBook = new Button();
            btnResetSearch = new Button();
            panel5 = new Panel();
            lblListTitle = new Label();
            dgvBooks = new DataGridView();
            colBookID = new DataGridViewTextBoxColumn();
            colBookName = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblBookCount = new Label();
            SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            // lblTitle
            lblTitle.Location = new Point(20, 18);
            lblTitle.Size = new Size(920, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Tra cứu sách";
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblDemo
            lblDemo.Location = new Point(22, 70);
            lblDemo.Size = new Size(920, 30);
            lblDemo.Name = "lblDemo";
            lblDemo.TabIndex = 2;
            lblDemo.Text = "Tìm theo tên sách, tác giả hoặc thể loại • Dữ liệu minh họa";
            lblDemo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // panel4
            panel4.Location = new Point(20, 110);
            panel4.Size = new Size(930, 132);
            panel4.Name = "panel4";
            panel4.TabIndex = 3;
            panel4.BackColor = Color.FromArgb(255, 252, 250);
            // lblSearchTitle
            lblSearchTitle.Location = new Point(15, 8);
            lblSearchTitle.Size = new Size(900, 30);
            lblSearchTitle.Name = "lblSearchTitle";
            lblSearchTitle.TabIndex = 4;
            lblSearchTitle.Text = "Tìm kiếm sách";
            lblSearchTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSearchTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblSearchTitle.TextAlign = ContentAlignment.MiddleLeft;
            // rdoSearchName
            rdoSearchName.Location = new Point(15, 43);
            rdoSearchName.Size = new Size(125, 34);
            rdoSearchName.Name = "rdoSearchName";
            rdoSearchName.TabIndex = 5;
            rdoSearchName.Text = "Tên sách";
            rdoSearchName.Appearance = Appearance.Button;
            rdoSearchName.AutoSize = false;
            rdoSearchName.AutoCheck = true;
            rdoSearchName.BackColor = Color.FromArgb(255, 252, 250);
            rdoSearchName.ForeColor = Color.FromArgb(73, 52, 45);
            rdoSearchName.FlatStyle = FlatStyle.Flat;
            rdoSearchName.TextAlign = ContentAlignment.MiddleCenter;
            rdoSearchName.UseVisualStyleBackColor = false;
            rdoSearchName.Checked = true;
            rdoSearchName.FlatAppearance.BorderSize = 1;
            rdoSearchName.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoSearchName.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoSearchName.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            // rdoSearchAuthor
            rdoSearchAuthor.Location = new Point(150, 43);
            rdoSearchAuthor.Size = new Size(125, 34);
            rdoSearchAuthor.Name = "rdoSearchAuthor";
            rdoSearchAuthor.TabIndex = 6;
            rdoSearchAuthor.Text = "Tác giả";
            rdoSearchAuthor.Appearance = Appearance.Button;
            rdoSearchAuthor.AutoSize = false;
            rdoSearchAuthor.AutoCheck = true;
            rdoSearchAuthor.BackColor = Color.FromArgb(255, 252, 250);
            rdoSearchAuthor.ForeColor = Color.FromArgb(73, 52, 45);
            rdoSearchAuthor.FlatStyle = FlatStyle.Flat;
            rdoSearchAuthor.TextAlign = ContentAlignment.MiddleCenter;
            rdoSearchAuthor.UseVisualStyleBackColor = false;
            rdoSearchAuthor.Checked = false;
            rdoSearchAuthor.FlatAppearance.BorderSize = 1;
            rdoSearchAuthor.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoSearchAuthor.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoSearchAuthor.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            // rdoSearchCategory
            rdoSearchCategory.Location = new Point(285, 43);
            rdoSearchCategory.Size = new Size(125, 34);
            rdoSearchCategory.Name = "rdoSearchCategory";
            rdoSearchCategory.TabIndex = 7;
            rdoSearchCategory.Text = "Thể loại";
            rdoSearchCategory.Appearance = Appearance.Button;
            rdoSearchCategory.AutoSize = false;
            rdoSearchCategory.AutoCheck = true;
            rdoSearchCategory.BackColor = Color.FromArgb(255, 252, 250);
            rdoSearchCategory.ForeColor = Color.FromArgb(73, 52, 45);
            rdoSearchCategory.FlatStyle = FlatStyle.Flat;
            rdoSearchCategory.TextAlign = ContentAlignment.MiddleCenter;
            rdoSearchCategory.UseVisualStyleBackColor = false;
            rdoSearchCategory.Checked = false;
            rdoSearchCategory.FlatAppearance.BorderSize = 1;
            rdoSearchCategory.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoSearchCategory.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoSearchCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            // txtBookSearch
            txtBookSearch.Location = new Point(15, 85);
            txtBookSearch.Size = new Size(635, 30);
            txtBookSearch.Name = "txtBookSearch";
            txtBookSearch.TabIndex = 8;
            txtBookSearch.Text = "";
            txtBookSearch.ReadOnly = false;
            txtBookSearch.BackColor = Color.White;
            txtBookSearch.ForeColor = Color.FromArgb(73, 52, 45);
            txtBookSearch.BorderStyle = BorderStyle.FixedSingle;
            txtBookSearch.Font = new Font("Segoe UI", 11F);
            // btnSearchBook
            btnSearchBook.Location = new Point(665, 82);
            btnSearchBook.Size = new Size(120, 36);
            btnSearchBook.Name = "btnSearchBook";
            btnSearchBook.TabIndex = 9;
            btnSearchBook.Text = "Tìm kiếm";
            btnSearchBook.BackColor = Color.FromArgb(235, 96, 80);
            btnSearchBook.ForeColor = Color.White;
            btnSearchBook.FlatStyle = FlatStyle.Flat;
            btnSearchBook.UseVisualStyleBackColor = false;
            btnSearchBook.FlatAppearance.BorderSize = 0;
            // btnResetSearch
            btnResetSearch.Location = new Point(795, 82);
            btnResetSearch.Size = new Size(120, 36);
            btnResetSearch.Name = "btnResetSearch";
            btnResetSearch.TabIndex = 10;
            btnResetSearch.Text = "Làm mới";
            btnResetSearch.BackColor = Color.FromArgb(235, 96, 80);
            btnResetSearch.ForeColor = Color.White;
            btnResetSearch.FlatStyle = FlatStyle.Flat;
            btnResetSearch.UseVisualStyleBackColor = false;
            btnResetSearch.FlatAppearance.BorderSize = 0;
            // panel5
            panel5.Location = new Point(20, 258);
            panel5.Size = new Size(930, 365);
            panel5.Name = "panel5";
            panel5.TabIndex = 11;
            panel5.BackColor = Color.FromArgb(255, 252, 250);
            // lblListTitle
            lblListTitle.Location = new Point(15, 8);
            lblListTitle.Size = new Size(900, 38);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.TabIndex = 12;
            lblListTitle.Text = "Danh sách sách";
            lblListTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            // dgvBooks
            dgvBooks.Location = new Point(15, 54);
            dgvBooks.Size = new Size(900, 267);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.TabIndex = 13;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeRows = false;
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.MultiSelect = false;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.ColumnHeadersHeight = 40;
            dgvBooks.GridColor = Color.FromArgb(234, 217, 204);
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 96, 80);
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvBooks.DefaultCellStyle.ForeColor = Color.FromArgb(73, 52, 45);
            dgvBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dgvBooks.DefaultCellStyle.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 245, 238);
            dgvBooks.RowTemplate.Height = 38;
            // colBookID
            colBookID.Name = "colBookID";
            colBookID.HeaderText = "Mã sách";
            colBookID.FillWeight = 65F;
            colBookID.ReadOnly = true;
            // colBookName
            colBookName.Name = "colBookName";
            colBookName.HeaderText = "Tên sách";
            colBookName.FillWeight = 160F;
            colBookName.ReadOnly = true;
            // colAuthor
            colAuthor.Name = "colAuthor";
            colAuthor.HeaderText = "Tác giả";
            colAuthor.FillWeight = 115F;
            colAuthor.ReadOnly = true;
            // colCategory
            colCategory.Name = "colCategory";
            colCategory.HeaderText = "Thể loại";
            colCategory.FillWeight = 95F;
            colCategory.ReadOnly = true;
            // colQuantity
            colQuantity.Name = "colQuantity";
            colQuantity.HeaderText = "Còn lại";
            colQuantity.FillWeight = 65F;
            colQuantity.ReadOnly = true;
            // colStatus
            colStatus.Name = "colStatus";
            colStatus.HeaderText = "Trạng thái";
            colStatus.FillWeight = 100F;
            colStatus.ReadOnly = true;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colBookID, colBookName, colAuthor, colCategory, colQuantity, colStatus });
            // lblBookCount
            lblBookCount.Location = new Point(15, 327);
            lblBookCount.Size = new Size(900, 28);
            lblBookCount.Name = "lblBookCount";
            lblBookCount.TabIndex = 20;
            lblBookCount.Text = "";
            lblBookCount.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblBookCount.ForeColor = Color.FromArgb(111, 100, 95);
            lblBookCount.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDemo);
            this.Controls.Add(panel4);
            this.Controls.Add(panel5);
            panel4.Controls.Add(lblSearchTitle);
            panel4.Controls.Add(rdoSearchName);
            panel4.Controls.Add(rdoSearchAuthor);
            panel4.Controls.Add(rdoSearchCategory);
            panel4.Controls.Add(txtBookSearch);
            panel4.Controls.Add(btnSearchBook);
            panel4.Controls.Add(btnResetSearch);
            panel5.Controls.Add(lblListTitle);
            panel5.Controls.Add(dgvBooks);
            panel5.Controls.Add(lblBookCount);
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            ForeColor = Color.FromArgb(73, 52, 45);
            Font = new Font("Segoe UI", 10F);
            Name = "UCSearchBooks";
            Size = new Size(972, 653);
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            rdoSearchName.CheckedChanged += SearchMode_CheckedChanged;
            rdoSearchAuthor.CheckedChanged += SearchMode_CheckedChanged;
            rdoSearchCategory.CheckedChanged += SearchMode_CheckedChanged;
            txtBookSearch.KeyDown += txtBookSearch_KeyDown;
            btnSearchBook.Click += btnSearchBook_Click;
            btnResetSearch.Click += btnResetSearch_Click;
            dgvBooks.CellFormatting += dgvBooks_CellFormatting;
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            panel5.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblTitle = null!;
        private Label lblDemo = null!;
        private Panel panel4 = null!;
        private Label lblSearchTitle = null!;
        private RadioButton rdoSearchName = null!;
        private RadioButton rdoSearchAuthor = null!;
        private RadioButton rdoSearchCategory = null!;
        private TextBox txtBookSearch = null!;
        private Button btnSearchBook = null!;
        private Button btnResetSearch = null!;
        private Panel panel5 = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvBooks = null!;
        private DataGridViewTextBoxColumn colBookID = null!;
        private DataGridViewTextBoxColumn colBookName = null!;
        private DataGridViewTextBoxColumn colAuthor = null!;
        private DataGridViewTextBoxColumn colCategory = null!;
        private DataGridViewTextBoxColumn colQuantity = null!;
        private DataGridViewTextBoxColumn colStatus = null!;
        private Label lblBookCount = null!;
    }
}

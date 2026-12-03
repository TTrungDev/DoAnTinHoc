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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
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
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(920, 48);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Tra cứu sách";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.Location = new Point(22, 70);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(920, 30);
            lblDemo.TabIndex = 2;
            lblDemo.Text = "Tìm theo tên sách, tác giả hoặc thể loại • Dữ liệu minh họa";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.FromArgb(255, 252, 250);
            panel4.Controls.Add(lblSearchTitle);
            panel4.Controls.Add(rdoSearchName);
            panel4.Controls.Add(rdoSearchAuthor);
            panel4.Controls.Add(rdoSearchCategory);
            panel4.Controls.Add(txtBookSearch);
            panel4.Controls.Add(btnSearchBook);
            panel4.Controls.Add(btnResetSearch);
            panel4.Location = new Point(20, 110);
            panel4.Name = "panel4";
            panel4.Size = new Size(930, 132);
            panel4.TabIndex = 3;
            // 
            // lblSearchTitle
            // 
            lblSearchTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSearchTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblSearchTitle.Location = new Point(15, 8);
            lblSearchTitle.Name = "lblSearchTitle";
            lblSearchTitle.Size = new Size(900, 30);
            lblSearchTitle.TabIndex = 4;
            lblSearchTitle.Text = "Tìm kiếm sách";
            lblSearchTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // rdoSearchName
            // 
            rdoSearchName.Appearance = Appearance.Button;
            rdoSearchName.BackColor = Color.FromArgb(255, 252, 250);
            rdoSearchName.Checked = true;
            rdoSearchName.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoSearchName.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoSearchName.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            rdoSearchName.FlatStyle = FlatStyle.Flat;
            rdoSearchName.ForeColor = Color.FromArgb(73, 52, 45);
            rdoSearchName.Location = new Point(15, 43);
            rdoSearchName.Name = "rdoSearchName";
            rdoSearchName.Size = new Size(125, 34);
            rdoSearchName.TabIndex = 5;
            rdoSearchName.TabStop = true;
            rdoSearchName.Text = "Tên sách";
            rdoSearchName.TextAlign = ContentAlignment.MiddleCenter;
            rdoSearchName.UseVisualStyleBackColor = false;
            rdoSearchName.CheckedChanged += SearchMode_CheckedChanged;
            // 
            // rdoSearchAuthor
            // 
            rdoSearchAuthor.Appearance = Appearance.Button;
            rdoSearchAuthor.BackColor = Color.FromArgb(255, 252, 250);
            rdoSearchAuthor.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoSearchAuthor.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoSearchAuthor.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            rdoSearchAuthor.FlatStyle = FlatStyle.Flat;
            rdoSearchAuthor.ForeColor = Color.FromArgb(73, 52, 45);
            rdoSearchAuthor.Location = new Point(150, 43);
            rdoSearchAuthor.Name = "rdoSearchAuthor";
            rdoSearchAuthor.Size = new Size(125, 34);
            rdoSearchAuthor.TabIndex = 6;
            rdoSearchAuthor.Text = "Tác giả";
            rdoSearchAuthor.TextAlign = ContentAlignment.MiddleCenter;
            rdoSearchAuthor.UseVisualStyleBackColor = false;
            rdoSearchAuthor.CheckedChanged += SearchMode_CheckedChanged;
            // 
            // rdoSearchCategory
            // 
            rdoSearchCategory.Appearance = Appearance.Button;
            rdoSearchCategory.BackColor = Color.FromArgb(255, 252, 250);
            rdoSearchCategory.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoSearchCategory.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoSearchCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            rdoSearchCategory.FlatStyle = FlatStyle.Flat;
            rdoSearchCategory.ForeColor = Color.FromArgb(73, 52, 45);
            rdoSearchCategory.Location = new Point(285, 43);
            rdoSearchCategory.Name = "rdoSearchCategory";
            rdoSearchCategory.Size = new Size(125, 34);
            rdoSearchCategory.TabIndex = 7;
            rdoSearchCategory.Text = "Thể loại";
            rdoSearchCategory.TextAlign = ContentAlignment.MiddleCenter;
            rdoSearchCategory.UseVisualStyleBackColor = false;
            rdoSearchCategory.CheckedChanged += SearchMode_CheckedChanged;
            // 
            // txtBookSearch
            // 
            txtBookSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBookSearch.BackColor = Color.White;
            txtBookSearch.BorderStyle = BorderStyle.FixedSingle;
            txtBookSearch.Font = new Font("Segoe UI", 11F);
            txtBookSearch.ForeColor = Color.FromArgb(73, 52, 45);
            txtBookSearch.Location = new Point(15, 85);
            txtBookSearch.Name = "txtBookSearch";
            txtBookSearch.Size = new Size(635, 32);
            txtBookSearch.TabIndex = 8;
            txtBookSearch.KeyDown += txtBookSearch_KeyDown;
            // 
            // btnSearchBook
            // 
            btnSearchBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearchBook.BackColor = Color.FromArgb(235, 96, 80);
            btnSearchBook.FlatAppearance.BorderSize = 0;
            btnSearchBook.FlatStyle = FlatStyle.Flat;
            btnSearchBook.ForeColor = Color.White;
            btnSearchBook.Location = new Point(665, 82);
            btnSearchBook.Name = "btnSearchBook";
            btnSearchBook.Size = new Size(120, 36);
            btnSearchBook.TabIndex = 9;
            btnSearchBook.Text = "Tìm kiếm";
            btnSearchBook.UseVisualStyleBackColor = false;
            btnSearchBook.Click += btnSearchBook_Click;
            // 
            // btnResetSearch
            // 
            btnResetSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetSearch.BackColor = Color.FromArgb(235, 96, 80);
            btnResetSearch.FlatAppearance.BorderSize = 0;
            btnResetSearch.FlatStyle = FlatStyle.Flat;
            btnResetSearch.ForeColor = Color.White;
            btnResetSearch.Location = new Point(795, 82);
            btnResetSearch.Name = "btnResetSearch";
            btnResetSearch.Size = new Size(120, 36);
            btnResetSearch.TabIndex = 10;
            btnResetSearch.Text = "Làm mới";
            btnResetSearch.UseVisualStyleBackColor = false;
            btnResetSearch.Click += btnResetSearch_Click;
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BackColor = Color.FromArgb(255, 252, 250);
            panel5.Controls.Add(lblListTitle);
            panel5.Controls.Add(dgvBooks);
            panel5.Controls.Add(lblBookCount);
            panel5.Location = new Point(20, 258);
            panel5.Name = "panel5";
            panel5.Size = new Size(930, 365);
            panel5.TabIndex = 11;
            // 
            // lblListTitle
            // 
            lblListTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblListTitle.Location = new Point(15, 8);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(900, 38);
            lblListTitle.TabIndex = 12;
            lblListTitle.Text = "Danh sách sách";
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 245, 238);
            dgvBooks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBooks.ColumnHeadersHeight = 40;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colBookID, colBookName, colAuthor, colCategory, colQuantity, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBooks.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.GridColor = Color.FromArgb(234, 217, 204);
            dgvBooks.Location = new Point(15, 54);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.RowTemplate.Height = 38;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(900, 267);
            dgvBooks.TabIndex = 13;
            dgvBooks.CellFormatting += dgvBooks_CellFormatting;
            // 
            // colBookID
            // 
            colBookID.FillWeight = 65F;
            colBookID.HeaderText = "Mã sách";
            colBookID.MinimumWidth = 6;
            colBookID.Name = "colBookID";
            colBookID.ReadOnly = true;
            // 
            // colBookName
            // 
            colBookName.FillWeight = 160F;
            colBookName.HeaderText = "Tên sách";
            colBookName.MinimumWidth = 6;
            colBookName.Name = "colBookName";
            colBookName.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.FillWeight = 115F;
            colAuthor.HeaderText = "Tác giả";
            colAuthor.MinimumWidth = 6;
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 95F;
            colCategory.HeaderText = "Thể loại";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 65F;
            colQuantity.HeaderText = "Còn lại";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblBookCount
            // 
            lblBookCount.Font = new Font("Segoe UI", 10F);
            lblBookCount.ForeColor = Color.FromArgb(111, 100, 95);
            lblBookCount.Location = new Point(15, 327);
            lblBookCount.Name = "lblBookCount";
            lblBookCount.Size = new Size(900, 28);
            lblBookCount.TabIndex = 20;
            lblBookCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UCSearchBooks
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(panel4);
            Controls.Add(panel5);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCSearchBooks";
            Size = new Size(972, 653);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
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

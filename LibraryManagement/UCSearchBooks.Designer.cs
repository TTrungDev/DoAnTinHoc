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
            txtBookSearch = new TextBox();
            btnSearchBook = new Button();
            btnResetSearch = new Button();
            panel5 = new Panel();
            lblListTitle = new Label();
            dgvBooks = new DataGridView();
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
            lblDemo.Text = "Tìm theo tên sách, tác giả hoặc thể loại";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.FromArgb(255, 252, 250);
            panel4.Controls.Add(lblSearchTitle);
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
        private TextBox txtBookSearch = null!;
        private Button btnSearchBook = null!;
        private Button btnResetSearch = null!;
        private Panel panel5 = null!;
        private Label lblListTitle = null!;
        private DataGridView dgvBooks = null!;
    }
}

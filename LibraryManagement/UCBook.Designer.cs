using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCBook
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTitle = new Label();
            pnlCard1 = new Panel();
            lblCardValue1 = new Label();
            lblCardTitle1 = new Label();
            pnlCard2 = new Panel();
            lblCardValue2 = new Label();
            lblCardTitle2 = new Label();
            pnlCard3 = new Panel();
            lblCardValue3 = new Label();
            lblCardTitle3 = new Label();
            pnlBooksList = new Panel();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            dgvBooks = new DataGridView();
            lblCount = new Label();
            pnlCard1.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlBooksList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(920, 77);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý sách";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(255, 252, 250);
            pnlCard1.Controls.Add(lblCardValue1);
            pnlCard1.Controls.Add(lblCardTitle1);
            pnlCard1.Location = new Point(20, 110);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(302, 92);
            pnlCard1.TabIndex = 2;
            // 
            // lblCardValue1
            // 
            lblCardValue1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCardValue1.ForeColor = Color.FromArgb(235, 96, 80);
            lblCardValue1.Location = new Point(15, 8);
            lblCardValue1.Name = "lblCardValue1";
            lblCardValue1.Size = new Size(272, 42);
            lblCardValue1.TabIndex = 0;
            lblCardValue1.Text = "3";
            lblCardValue1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCardTitle1
            // 
            lblCardTitle1.Font = new Font("Segoe UI", 10F);
            lblCardTitle1.ForeColor = Color.FromArgb(73, 52, 45);
            lblCardTitle1.Location = new Point(15, 50);
            lblCardTitle1.Name = "lblCardTitle1";
            lblCardTitle1.Size = new Size(272, 30);
            lblCardTitle1.TabIndex = 1;
            lblCardTitle1.Text = "Đầu sách";
            lblCardTitle1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(255, 252, 250);
            pnlCard2.Controls.Add(lblCardValue2);
            pnlCard2.Controls.Add(lblCardTitle2);
            pnlCard2.Location = new Point(334, 110);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(302, 92);
            pnlCard2.TabIndex = 3;
            // 
            // lblCardValue2
            // 
            lblCardValue2.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCardValue2.ForeColor = Color.FromArgb(235, 96, 80);
            lblCardValue2.Location = new Point(15, 8);
            lblCardValue2.Name = "lblCardValue2";
            lblCardValue2.Size = new Size(272, 42);
            lblCardValue2.TabIndex = 0;
            lblCardValue2.Text = "2";
            lblCardValue2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCardTitle2
            // 
            lblCardTitle2.Font = new Font("Segoe UI", 10F);
            lblCardTitle2.ForeColor = Color.FromArgb(73, 52, 45);
            lblCardTitle2.Location = new Point(15, 50);
            lblCardTitle2.Name = "lblCardTitle2";
            lblCardTitle2.Size = new Size(272, 30);
            lblCardTitle2.TabIndex = 1;
            lblCardTitle2.Text = "Còn sách";
            lblCardTitle2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(255, 252, 250);
            pnlCard3.Controls.Add(lblCardValue3);
            pnlCard3.Controls.Add(lblCardTitle3);
            pnlCard3.Location = new Point(648, 110);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(302, 92);
            pnlCard3.TabIndex = 4;
            // 
            // lblCardValue3
            // 
            lblCardValue3.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCardValue3.ForeColor = Color.FromArgb(235, 96, 80);
            lblCardValue3.Location = new Point(15, 8);
            lblCardValue3.Name = "lblCardValue3";
            lblCardValue3.Size = new Size(272, 42);
            lblCardValue3.TabIndex = 0;
            lblCardValue3.Text = "1";
            lblCardValue3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCardTitle3
            // 
            lblCardTitle3.Font = new Font("Segoe UI", 10F);
            lblCardTitle3.ForeColor = Color.FromArgb(73, 52, 45);
            lblCardTitle3.Location = new Point(15, 50);
            lblCardTitle3.Name = "lblCardTitle3";
            lblCardTitle3.Size = new Size(272, 30);
            lblCardTitle3.TabIndex = 1;
            lblCardTitle3.Text = "Hết sách";
            lblCardTitle3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBooksList
            // 
            pnlBooksList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBooksList.BackColor = Color.FromArgb(255, 252, 250);
            pnlBooksList.Controls.Add(btnRefresh);
            pnlBooksList.Controls.Add(txtSearch);
            pnlBooksList.Controls.Add(btnSearch);
            pnlBooksList.Controls.Add(btnAdd);
            pnlBooksList.Controls.Add(btnEdit);
            pnlBooksList.Controls.Add(btnDelete);
            pnlBooksList.Controls.Add(dgvBooks);
            pnlBooksList.Controls.Add(lblCount);
            pnlBooksList.Location = new Point(20, 220);
            pnlBooksList.Name = "pnlBooksList";
            pnlBooksList.Size = new Size(932, 405);
            pnlBooksList.TabIndex = 5;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(255, 252, 250);
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.FromArgb(73, 52, 45);
            btnRefresh.Location = new Point(466, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 36);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.ForeColor = Color.FromArgb(73, 52, 45);
            txtSearch.Location = new Point(15, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm kiếm trong dữ liệu mẫu...";
            txtSearch.Size = new Size(340, 30);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(235, 96, 80);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(365, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 36);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(235, 96, 80);
            btnAdd.Enabled = false;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(620, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 36);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(235, 96, 80);
            btnEdit.Enabled = false;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(720, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 36);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(235, 96, 80);
            btnDelete.Enabled = false;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(820, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 36);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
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
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBooks.ColumnHeadersHeight = 40;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.MistyRose;
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBooks.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.GridColor = Color.FromArgb(234, 217, 204);
            dgvBooks.Location = new Point(15, 65);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.RowTemplate.Height = 38;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(902, 285);
            dgvBooks.TabIndex = 5;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.ForeColor = Color.FromArgb(73, 52, 45);
            lblCount.Location = new Point(15, 360);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(880, 28);
            lblCount.TabIndex = 6;
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UCBook
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(pnlCard1);
            Controls.Add(pnlCard2);
            Controls.Add(pnlCard3);
            Controls.Add(pnlBooksList);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCBook";
            Size = new Size(972, 653);
            pnlCard1.ResumeLayout(false);
            pnlCard2.ResumeLayout(false);
            pnlCard3.ResumeLayout(false);
            pnlBooksList.ResumeLayout(false);
            pnlBooksList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private Label lblTitle;
        private Panel pnlCard1;
        private Label lblCardValue1;
        private Label lblCardTitle1;
        private Panel pnlCard2;
        private Label lblCardValue2;
        private Label lblCardTitle2;
        private Panel pnlCard3;
        private Label lblCardValue3;
        private Label lblCardTitle3;
        private Panel pnlBooksList;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView dgvBooks;
        private Label lblCount;
        private Button btnRefresh;
    }
}

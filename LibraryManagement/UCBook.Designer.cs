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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDemo = new Label();
            pnlCard1 = new Panel();
            txtQuantity = new TextBox();
            txtCategory = new TextBox();
            label6 = new Label();
            label5 = new Label();
            txtAuthorID = new TextBox();
            label4 = new Label();
            txtPublishYear = new TextBox();
            label3 = new Label();
            txtPublisherID = new TextBox();
            label2 = new Label();
            txtTitle = new TextBox();
            label1 = new Label();
            lblCardTitle1 = new Label();
            pnlBooksList = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            dgvBooks = new DataGridView();
            colBookID = new DataGridViewTextBoxColumn();
            colBookName = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblCount = new Label();
            btnRefresh = new Button();
            pnlCard1.SuspendLayout();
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
            lblTitle.Size = new Size(920, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý sách";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(73, 52, 45);
            lblDemo.Location = new Point(22, 72);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(900, 28);
            lblDemo.TabIndex = 1;
            lblDemo.Text = "Giao diện mẫu — chưa kết nối cơ sở dữ liệu";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(255, 252, 250);
            pnlCard1.Controls.Add(txtQuantity);
            pnlCard1.Controls.Add(txtCategory);
            pnlCard1.Controls.Add(label6);
            pnlCard1.Controls.Add(label5);
            pnlCard1.Controls.Add(txtAuthorID);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Controls.Add(txtPublishYear);
            pnlCard1.Controls.Add(label3);
            pnlCard1.Controls.Add(txtPublisherID);
            pnlCard1.Controls.Add(label2);
            pnlCard1.Controls.Add(txtTitle);
            pnlCard1.Controls.Add(label1);
            pnlCard1.Controls.Add(lblCardTitle1);
            pnlCard1.Location = new Point(20, 103);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(932, 160);
            pnlCard1.TabIndex = 2;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.White;
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.ForeColor = Color.FromArgb(73, 52, 45);
            txtQuantity.Location = new Point(628, 122);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(290, 30);
            txtQuantity.TabIndex = 13;
            // 
            // txtCategory
            // 
            txtCategory.BackColor = Color.White;
            txtCategory.BorderStyle = BorderStyle.FixedSingle;
            txtCategory.ForeColor = Color.FromArgb(73, 52, 45);
            txtCategory.Location = new Point(628, 62);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(290, 30);
            txtCategory.TabIndex = 12;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.FromArgb(73, 52, 45);
            label6.Location = new Point(628, 95);
            label6.Name = "label6";
            label6.Size = new Size(90, 24);
            label6.TabIndex = 11;
            label6.Text = "số  lượng";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(73, 52, 45);
            label5.Location = new Point(628, 35);
            label5.Name = "label5";
            label5.Size = new Size(72, 24);
            label5.TabIndex = 10;
            label5.Text = "thể loại";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAuthorID
            // 
            txtAuthorID.BackColor = Color.White;
            txtAuthorID.BorderStyle = BorderStyle.FixedSingle;
            txtAuthorID.ForeColor = Color.FromArgb(73, 52, 45);
            txtAuthorID.Location = new Point(319, 122);
            txtAuthorID.Name = "txtAuthorID";
            txtAuthorID.Size = new Size(290, 30);
            txtAuthorID.TabIndex = 9;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(73, 52, 45);
            label4.Location = new Point(319, 95);
            label4.Name = "label4";
            label4.Size = new Size(72, 24);
            label4.TabIndex = 8;
            label4.Text = "tác giả";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPublishYear
            // 
            txtPublishYear.BackColor = Color.White;
            txtPublishYear.BorderStyle = BorderStyle.FixedSingle;
            txtPublishYear.ForeColor = Color.FromArgb(73, 52, 45);
            txtPublishYear.Location = new Point(319, 62);
            txtPublishYear.Name = "txtPublishYear";
            txtPublishYear.Size = new Size(290, 30);
            txtPublishYear.TabIndex = 7;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.Location = new Point(319, 35);
            label3.Name = "label3";
            label3.Size = new Size(126, 24);
            label3.TabIndex = 6;
            label3.Text = "Năm xuất bản";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPublisherID
            // 
            txtPublisherID.BackColor = Color.White;
            txtPublisherID.BorderStyle = BorderStyle.FixedSingle;
            txtPublisherID.ForeColor = Color.FromArgb(73, 52, 45);
            txtPublisherID.Location = new Point(13, 122);
            txtPublisherID.Name = "txtPublisherID";
            txtPublisherID.Size = new Size(273, 30);
            txtPublisherID.TabIndex = 5;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(73, 52, 45);
            label2.Location = new Point(8, 95);
            label2.Name = "label2";
            label2.Size = new Size(140, 24);
            label2.TabIndex = 4;
            label2.Text = "Mã nhà xuất bản";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.Click += label2_Click;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.White;
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.ForeColor = Color.FromArgb(73, 52, 45);
            txtTitle.Location = new Point(13, 62);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(273, 30);
            txtTitle.TabIndex = 3;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(73, 52, 45);
            label1.Location = new Point(8, 35);
            label1.Name = "label1";
            label1.Size = new Size(82, 24);
            label1.TabIndex = 2;
            label1.Text = "Tên Sách";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCardTitle1
            // 
            lblCardTitle1.Font = new Font("Segoe UI", 10F);
            lblCardTitle1.ForeColor = Color.FromArgb(73, 52, 45);
            lblCardTitle1.Location = new Point(8, 11);
            lblCardTitle1.Name = "lblCardTitle1";
            lblCardTitle1.Size = new Size(130, 24);
            lblCardTitle1.TabIndex = 1;
            lblCardTitle1.Text = "Thông tin sách";
            lblCardTitle1.TextAlign = ContentAlignment.MiddleLeft;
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
            pnlBooksList.Location = new Point(20, 269);
            pnlBooksList.Name = "pnlBooksList";
            pnlBooksList.Size = new Size(932, 356);
            pnlBooksList.TabIndex = 5;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.ForeColor = Color.FromArgb(73, 52, 45);
            txtSearch.Location = new Point(8, 16);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm kiếm trong dữ liệu mẫu...";
            txtSearch.Size = new Size(340, 30);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(235, 96, 80);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(364, 16);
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
            btnAdd.Location = new Point(561, 16);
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
            btnEdit.Location = new Point(657, 16);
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
            btnDelete.Location = new Point(753, 16);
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
            dataGridViewCellStyle4.BackColor = Color.FromArgb(255, 245, 238);
            dgvBooks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvBooks.ColumnHeadersHeight = 40;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colBookID, colBookName, colAuthor, colCategory, colQuantity, colStatus });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle6.SelectionBackColor = Color.MistyRose;
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvBooks.DefaultCellStyle = dataGridViewCellStyle6;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.GridColor = Color.FromArgb(234, 217, 204);
            dgvBooks.Location = new Point(8, 73);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.RowTemplate.Height = 38;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(902, 266);
            dgvBooks.TabIndex = 5;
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
            colBookName.FillWeight = 170F;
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
            colQuantity.HeaderText = "Số lượng";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 95F;
            colStatus.HeaderText = "Tình trạng";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.ForeColor = Color.FromArgb(73, 52, 45);
            lblCount.Location = new Point(15, 311);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(880, 28);
            lblCount.TabIndex = 6;
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(235, 96, 80);
            btnRefresh.Enabled = false;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(465, 16);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 36);
            btnRefresh.TabIndex = 28;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // UCBook
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlCard1);
            Controls.Add(pnlBooksList);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCBook";
            Size = new Size(972, 653);
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlBooksList.ResumeLayout(false);
            pnlBooksList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private Label lblTitle;
        private Label lblDemo;
        private Panel pnlCard1;
        private Label lblCardTitle1;
        private Panel pnlBooksList;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView dgvBooks;
        private DataGridViewTextBoxColumn colBookID;
        private DataGridViewTextBoxColumn colBookName;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblCount;
        private Label label2;
        private Label label1;
        private Label label5;
        
        private Label label4;
        private TextBox txtPublishYear;
        private Label label3;
        private TextBox txtQuantity;
        private TextBox txtCategory;
        private Label label6;
        private TextBox txtTitle;
        private TextBox txtAuthorID;
        private TextBox txtPublisherID;
        

        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private Button btnRefresh;
    }
}

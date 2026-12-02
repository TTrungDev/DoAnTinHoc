using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCOverdue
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
            pnlList = new Panel();
            lblListTitle = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            btnDetail = new Button();
            btnNotify = new Button();
            dataGridView1 = new DataGridView();
            colBorrowID = new DataGridViewTextBoxColumn();
            colReader = new DataGridViewTextBoxColumn();
            colBook = new DataGridViewTextBoxColumn();
            colDue = new DataGridViewTextBoxColumn();
            colLateDays = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblCount = new Label();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(920, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quá hạn";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.Location = new Point(22, 70);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(920, 28);
            lblDemo.TabIndex = 1;
            lblDemo.Text = "Theo dõi phiếu trễ hạn • Số ngày minh họa, không tính phí thật";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlList
            // 
            pnlList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlList.BackColor = Color.FromArgb(255, 252, 250);
            pnlList.Controls.Add(lblListTitle);
            pnlList.Controls.Add(txtSearch);
            pnlList.Controls.Add(btnSearch);
            pnlList.Controls.Add(btnRefresh);
            pnlList.Controls.Add(btnDetail);
            pnlList.Controls.Add(btnNotify);
            pnlList.Controls.Add(dataGridView1);
            pnlList.Controls.Add(lblCount);
            pnlList.Location = new Point(20, 110);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(932, 515);
            pnlList.TabIndex = 2;
            // 
            // lblListTitle
            // 
            lblListTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblListTitle.Location = new Point(15, 12);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(900, 34);
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Danh sách quá hạn";
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(73, 52, 45);
            txtSearch.Location = new Point(15, 60);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập từ khóa...";
            txtSearch.Size = new Size(490, 30);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(235, 96, 80);
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(520, 58);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(115, 36);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(255, 252, 250);
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.FromArgb(73, 52, 45);
            btnRefresh.Location = new Point(650, 58);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 36);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDetail
            // 
            btnDetail.BackColor = Color.FromArgb(235, 96, 80);
            btnDetail.Enabled = false;
            btnDetail.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnDetail.FlatAppearance.BorderSize = 0;
            btnDetail.FlatStyle = FlatStyle.Flat;
            btnDetail.ForeColor = Color.White;
            btnDetail.Location = new Point(15, 108);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(135, 36);
            btnDetail.TabIndex = 4;
            btnDetail.Text = "Chi tiết phiếu";
            btnDetail.UseVisualStyleBackColor = false;
            // 
            // btnNotify
            // 
            btnNotify.BackColor = Color.FromArgb(255, 252, 250);
            btnNotify.Enabled = false;
            btnNotify.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnNotify.FlatStyle = FlatStyle.Flat;
            btnNotify.ForeColor = Color.FromArgb(73, 52, 45);
            btnNotify.Location = new Point(160, 108);
            btnNotify.Name = "btnNotify";
            btnNotify.Size = new Size(135, 36);
            btnNotify.TabIndex = 5;
            btnNotify.Text = "Nhắc trả sách";
            btnNotify.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 245, 238);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colBorrowID, colReader, colBook, colDue, colLateDays, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(234, 217, 204);
            dataGridView1.Location = new Point(15, 160);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(902, 300);
            dataGridView1.TabIndex = 6;
            // 
            // colBorrowID
            // 
            colBorrowID.HeaderText = "Mã phiếu";
            colBorrowID.MinimumWidth = 6;
            colBorrowID.Name = "colBorrowID";
            colBorrowID.ReadOnly = true;
            colBorrowID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colReader
            // 
            colReader.HeaderText = "Độc giả";
            colReader.MinimumWidth = 6;
            colReader.Name = "colReader";
            colReader.ReadOnly = true;
            colReader.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBook
            // 
            colBook.HeaderText = "Tên sách";
            colBook.MinimumWidth = 6;
            colBook.Name = "colBook";
            colBook.ReadOnly = true;
            colBook.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDue
            // 
            colDue.HeaderText = "Hạn trả";
            colDue.MinimumWidth = 6;
            colDue.Name = "colDue";
            colDue.ReadOnly = true;
            colDue.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLateDays
            // 
            colLateDays.HeaderText = "Số ngày trễ";
            colLateDays.MinimumWidth = 6;
            colLateDays.Name = "colLateDays";
            colLateDays.ReadOnly = true;
            colLateDays.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Tình trạng";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblCount
            // 
            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.ForeColor = Color.FromArgb(111, 100, 95);
            lblCount.Location = new Point(15, 468);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(900, 32);
            lblCount.TabIndex = 7;
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UCOverdue
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlList);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCOverdue";
            Size = new Size(972, 653);
            pnlList.ResumeLayout(false);
            pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private Label lblTitle = null!;
        private Label lblDemo = null!;
        private Panel pnlList = null!;
        private Label lblListTitle = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private Button btnRefresh = null!;
        private Button btnDetail = null!;
        private Button btnNotify = null!;
        private DataGridView dataGridView1 = null!;
        private DataGridViewTextBoxColumn colBorrowID = null!;
        private DataGridViewTextBoxColumn colReader = null!;
        private DataGridViewTextBoxColumn colBook = null!;
        private DataGridViewTextBoxColumn colDue = null!;
        private DataGridViewTextBoxColumn colLateDays = null!;
        private DataGridViewTextBoxColumn colStatus = null!;
        private Label lblCount = null!;
    }
}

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
            components = new System.ComponentModel.Container();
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
            SuspendLayout();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            // lblTitle
            lblTitle.Location = new Point(20, 16);
            lblTitle.Size = new Size(920, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Quá hạn";
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblDemo
            lblDemo.Location = new Point(22, 70);
            lblDemo.Size = new Size(920, 28);
            lblDemo.Name = "lblDemo";
            lblDemo.Text = "Theo dõi phiếu trễ hạn • Số ngày minh họa, không tính phí thật";
            lblDemo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // pnlList
            pnlList.Location = new Point(20, 110);
            pnlList.Size = new Size(932, 515);
            pnlList.Name = "pnlList";
            pnlList.BackColor = Color.FromArgb(255, 252, 250);
            // lblListTitle
            lblListTitle.Location = new Point(15, 12);
            lblListTitle.Size = new Size(900, 34);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Text = "Danh sách quá hạn";
            lblListTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            // txtSearch
            txtSearch.Location = new Point(15, 60);
            txtSearch.Size = new Size(490, 34);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập từ khóa...";
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.ForeColor = Color.FromArgb(73, 52, 45);
            txtSearch.Font = new Font("Segoe UI", 10F);
            // btnSearch
            btnSearch.Location = new Point(520, 58);
            btnSearch.Size = new Size(115, 36);
            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Tìm kiếm";
            btnSearch.BackColor = Color.FromArgb(235, 96, 80);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Enabled = true;
            // btnRefresh
            btnRefresh.Location = new Point(650, 58);
            btnRefresh.Size = new Size(120, 36);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Text = "Làm mới";
            btnRefresh.BackColor = Color.FromArgb(255, 252, 250);
            btnRefresh.ForeColor = Color.FromArgb(73, 52, 45);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Enabled = true;
            // btnDetail
            btnDetail.Location = new Point(15, 108);
            btnDetail.Size = new Size(135, 36);
            btnDetail.Name = "btnDetail";
            btnDetail.Text = "Chi tiết phiếu";
            btnDetail.BackColor = Color.FromArgb(235, 96, 80);
            btnDetail.ForeColor = Color.White;
            btnDetail.FlatStyle = FlatStyle.Flat;
            btnDetail.FlatAppearance.BorderSize = 0;
            btnDetail.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnDetail.UseVisualStyleBackColor = false;
            btnDetail.Enabled = false;
            // btnNotify
            btnNotify.Location = new Point(160, 108);
            btnNotify.Size = new Size(135, 36);
            btnNotify.Name = "btnNotify";
            btnNotify.Text = "Nhắc trả sách";
            btnNotify.BackColor = Color.FromArgb(255, 252, 250);
            btnNotify.ForeColor = Color.FromArgb(73, 52, 45);
            btnNotify.FlatStyle = FlatStyle.Flat;
            btnNotify.FlatAppearance.BorderSize = 1;
            btnNotify.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnNotify.UseVisualStyleBackColor = false;
            btnNotify.Enabled = false;
            // dataGridView1
            dataGridView1.Location = new Point(15, 160);
            dataGridView1.Size = new Size(902, 300);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(234, 217, 204);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 96, 80);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 245, 238);
            // colBorrowID
            colBorrowID.Name = "colBorrowID";
            colBorrowID.HeaderText = "Mã phiếu";
            colBorrowID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colReader
            colReader.Name = "colReader";
            colReader.HeaderText = "Độc giả";
            colReader.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colBook
            colBook.Name = "colBook";
            colBook.HeaderText = "Tên sách";
            colBook.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colDue
            colDue.Name = "colDue";
            colDue.HeaderText = "Hạn trả";
            colDue.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colLateDays
            colLateDays.Name = "colLateDays";
            colLateDays.HeaderText = "Số ngày trễ";
            colLateDays.SortMode = DataGridViewColumnSortMode.NotSortable;
            // colStatus
            colStatus.Name = "colStatus";
            colStatus.HeaderText = "Tình trạng";
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns.AddRange(colBorrowID, colReader, colBook, colDue, colLateDays, colStatus);
            // lblCount
            lblCount.Location = new Point(15, 468);
            lblCount.Size = new Size(900, 32);
            lblCount.Name = "lblCount";
            lblCount.Text = "";
            lblCount.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblCount.ForeColor = Color.FromArgb(111, 100, 95);
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlList);
            pnlList.Controls.Add(lblListTitle);
            pnlList.Controls.Add(txtSearch);
            pnlList.Controls.Add(btnSearch);
            pnlList.Controls.Add(btnRefresh);
            pnlList.Controls.Add(btnDetail);
            pnlList.Controls.Add(btnNotify);
            pnlList.Controls.Add(dataGridView1);
            pnlList.Controls.Add(lblCount);
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            ForeColor = Color.FromArgb(73, 52, 45);
            Font = new Font("Segoe UI", 10F);
            Name = "UCOverdue";
            Size = new Size(972, 653);
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
            pnlList.ResumeLayout(false);
            pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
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

using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCReturnRecord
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDemo = new Label();
            pnlList = new Panel();
            lblListTitle = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            btnReturn = new Button();
            btnDetail = new Button();
            dataGridView1 = new DataGridView();
            colBorrowID = new DataGridViewTextBoxColumn();
            colReader = new DataGridViewTextBoxColumn();
            colBook = new DataGridViewTextBoxColumn();
            colDue = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblCount = new Label();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(920, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Trả sách";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDemo
            // 
            lblDemo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.Location = new Point(22, 70);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(920, 28);
            lblDemo.TabIndex = 1;
            lblDemo.Text = "Tìm phiếu để tiếp nhận trả sách • Dữ liệu minh họa";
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
            pnlList.Controls.Add(btnReturn);
            pnlList.Controls.Add(btnDetail);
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
            lblListTitle.Text = "Danh sách trả sách";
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
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(235, 96, 80);
            btnReturn.Enabled = false;
            btnReturn.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(15, 108);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(135, 36);
            btnReturn.TabIndex = 4;
            btnReturn.Text = "Xác nhận trả";
            btnReturn.UseVisualStyleBackColor = false;
            // 
            // btnDetail
            // 
            btnDetail.BackColor = Color.FromArgb(255, 252, 250);
            btnDetail.Enabled = false;
            btnDetail.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnDetail.FlatStyle = FlatStyle.Flat;
            btnDetail.ForeColor = Color.FromArgb(73, 52, 45);
            btnDetail.Location = new Point(160, 108);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(135, 36);
            btnDetail.TabIndex = 5;
            btnDetail.Text = "Chi tiết";
            btnDetail.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(255, 245, 238);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colBorrowID, colReader, colBook, colDue, colStatus });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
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
            // UCReturnRecord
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
            Name = "UCReturnRecord";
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
        private Button btnReturn = null!;
        private Button btnDetail = null!;
        private DataGridView dataGridView1 = null!;
        private DataGridViewTextBoxColumn colBorrowID = null!;
        private DataGridViewTextBoxColumn colReader = null!;
        private DataGridViewTextBoxColumn colBook = null!;
        private DataGridViewTextBoxColumn colDue = null!;
        private DataGridViewTextBoxColumn colStatus = null!;
        private Label lblCount = null!;
    }
}

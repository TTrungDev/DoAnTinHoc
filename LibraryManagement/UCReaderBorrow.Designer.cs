using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCReaderBorrow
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
            pnlBorrowing = new Panel();
            lblBorrowingCount = new Label();
            lblBorrowingCountTitle = new Label();
            pnlReturned = new Panel();
            lblReturnedCount = new Label();
            lblReturnedCountTitle = new Label();
            pnlOverdue = new Panel();
            lblOverdueCount = new Label();
            lblOverdueCountTitle = new Label();
            pnlBorrowList = new Panel();
            lblListTitle = new Label();
            pnlBorrowFilter = new Panel();
            rdoAll = new RadioButton();
            rdoBorrowing = new RadioButton();
            rdoReturned = new RadioButton();
            rdoOverdue = new RadioButton();
            dgvBorrow = new DataGridView();
            colBorrowID = new DataGridViewTextBoxColumn();
            colBorrowBook = new DataGridViewTextBoxColumn();
            colBorrowDate = new DataGridViewTextBoxColumn();
            colBorrowDueDate = new DataGridViewTextBoxColumn();
            colBorrowStatus = new DataGridViewTextBoxColumn();
            lblBorrowCount = new Label();
            btnDetail = new Button();
            btnRefresh = new Button();
            btnRenew = new Button();
            pnlBorrowing.SuspendLayout();
            pnlReturned.SuspendLayout();
            pnlOverdue.SuspendLayout();
            pnlBorrowList.SuspendLayout();
            pnlBorrowFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).BeginInit();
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
            lblTitle.Text = "Phiếu mượn trả";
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
            lblDemo.Text = "Theo dõi sách đang mượn, đã trả và quá hạn • Dữ liệu minh họa";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBorrowing
            // 
            pnlBorrowing.BackColor = Color.FromArgb(255, 252, 250);
            pnlBorrowing.Controls.Add(lblBorrowingCount);
            pnlBorrowing.Controls.Add(lblBorrowingCountTitle);
            pnlBorrowing.Location = new Point(20, 110);
            pnlBorrowing.Name = "pnlBorrowing";
            pnlBorrowing.Size = new Size(300, 105);
            pnlBorrowing.TabIndex = 3;
            // 
            // lblBorrowingCount
            // 
            lblBorrowingCount.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblBorrowingCount.ForeColor = Color.FromArgb(235, 96, 80);
            lblBorrowingCount.Location = new Point(18, 8);
            lblBorrowingCount.Name = "lblBorrowingCount";
            lblBorrowingCount.Size = new Size(264, 56);
            lblBorrowingCount.TabIndex = 4;
            lblBorrowingCount.Text = "0";
            lblBorrowingCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBorrowingCountTitle
            // 
            lblBorrowingCountTitle.Font = new Font("Segoe UI", 11F);
            lblBorrowingCountTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblBorrowingCountTitle.Location = new Point(18, 65);
            lblBorrowingCountTitle.Name = "lblBorrowingCountTitle";
            lblBorrowingCountTitle.Size = new Size(264, 30);
            lblBorrowingCountTitle.TabIndex = 5;
            lblBorrowingCountTitle.Text = "Đang mượn";
            lblBorrowingCountTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlReturned
            // 
            pnlReturned.BackColor = Color.FromArgb(255, 252, 250);
            pnlReturned.Controls.Add(lblReturnedCount);
            pnlReturned.Controls.Add(lblReturnedCountTitle);
            pnlReturned.Location = new Point(335, 110);
            pnlReturned.Name = "pnlReturned";
            pnlReturned.Size = new Size(300, 105);
            pnlReturned.TabIndex = 6;
            // 
            // lblReturnedCount
            // 
            lblReturnedCount.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblReturnedCount.ForeColor = Color.FromArgb(45, 120, 75);
            lblReturnedCount.Location = new Point(18, 8);
            lblReturnedCount.Name = "lblReturnedCount";
            lblReturnedCount.Size = new Size(264, 56);
            lblReturnedCount.TabIndex = 7;
            lblReturnedCount.Text = "0";
            lblReturnedCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblReturnedCountTitle
            // 
            lblReturnedCountTitle.Font = new Font("Segoe UI", 11F);
            lblReturnedCountTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblReturnedCountTitle.Location = new Point(18, 65);
            lblReturnedCountTitle.Name = "lblReturnedCountTitle";
            lblReturnedCountTitle.Size = new Size(264, 30);
            lblReturnedCountTitle.TabIndex = 8;
            lblReturnedCountTitle.Text = "Đã trả";
            lblReturnedCountTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlOverdue
            // 
            pnlOverdue.BackColor = Color.FromArgb(255, 252, 250);
            pnlOverdue.Controls.Add(lblOverdueCount);
            pnlOverdue.Controls.Add(lblOverdueCountTitle);
            pnlOverdue.Location = new Point(650, 110);
            pnlOverdue.Name = "pnlOverdue";
            pnlOverdue.Size = new Size(300, 105);
            pnlOverdue.TabIndex = 9;
            // 
            // lblOverdueCount
            // 
            lblOverdueCount.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblOverdueCount.ForeColor = Color.FromArgb(201, 74, 68);
            lblOverdueCount.Location = new Point(18, 8);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.Size = new Size(264, 56);
            lblOverdueCount.TabIndex = 10;
            lblOverdueCount.Text = "0";
            lblOverdueCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOverdueCountTitle
            // 
            lblOverdueCountTitle.Font = new Font("Segoe UI", 11F);
            lblOverdueCountTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblOverdueCountTitle.Location = new Point(18, 65);
            lblOverdueCountTitle.Name = "lblOverdueCountTitle";
            lblOverdueCountTitle.Size = new Size(264, 30);
            lblOverdueCountTitle.TabIndex = 11;
            lblOverdueCountTitle.Text = "Quá hạn";
            lblOverdueCountTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBorrowList
            // 
            pnlBorrowList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBorrowList.BackColor = Color.FromArgb(255, 252, 250);
            pnlBorrowList.Controls.Add(btnRenew);
            pnlBorrowList.Controls.Add(btnRefresh);
            pnlBorrowList.Controls.Add(btnDetail);
            pnlBorrowList.Controls.Add(lblListTitle);
            pnlBorrowList.Controls.Add(pnlBorrowFilter);
            pnlBorrowList.Controls.Add(dgvBorrow);
            pnlBorrowList.Controls.Add(lblBorrowCount);
            pnlBorrowList.Location = new Point(20, 232);
            pnlBorrowList.Name = "pnlBorrowList";
            pnlBorrowList.Size = new Size(930, 391);
            pnlBorrowList.TabIndex = 12;
            // 
            // lblListTitle
            // 
            lblListTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblListTitle.Location = new Point(15, 8);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(900, 34);
            lblListTitle.TabIndex = 13;
            lblListTitle.Text = "Danh sách phiếu mượn";
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBorrowFilter
            // 
            pnlBorrowFilter.BackColor = Color.FromArgb(255, 252, 250);
            pnlBorrowFilter.Controls.Add(rdoAll);
            pnlBorrowFilter.Controls.Add(rdoBorrowing);
            pnlBorrowFilter.Controls.Add(rdoReturned);
            pnlBorrowFilter.Controls.Add(rdoOverdue);
            pnlBorrowFilter.Location = new Point(15, 48);
            pnlBorrowFilter.Name = "pnlBorrowFilter";
            pnlBorrowFilter.Size = new Size(493, 40);
            pnlBorrowFilter.TabIndex = 14;
            // 
            // rdoAll
            // 
            rdoAll.Appearance = Appearance.Button;
            rdoAll.BackColor = Color.FromArgb(255, 252, 250);
            rdoAll.Checked = true;
            rdoAll.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoAll.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoAll.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            rdoAll.FlatStyle = FlatStyle.Flat;
            rdoAll.ForeColor = Color.FromArgb(73, 52, 45);
            rdoAll.Location = new Point(0, 2);
            rdoAll.Name = "rdoAll";
            rdoAll.Size = new Size(115, 34);
            rdoAll.TabIndex = 15;
            rdoAll.TabStop = true;
            rdoAll.Text = "Tất cả";
            rdoAll.TextAlign = ContentAlignment.MiddleCenter;
            rdoAll.UseVisualStyleBackColor = false;
            rdoAll.CheckedChanged += BorrowFilter_CheckedChanged;
            // 
            // rdoBorrowing
            // 
            rdoBorrowing.Appearance = Appearance.Button;
            rdoBorrowing.BackColor = Color.FromArgb(255, 252, 250);
            rdoBorrowing.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoBorrowing.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoBorrowing.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            rdoBorrowing.FlatStyle = FlatStyle.Flat;
            rdoBorrowing.ForeColor = Color.FromArgb(73, 52, 45);
            rdoBorrowing.Location = new Point(125, 2);
            rdoBorrowing.Name = "rdoBorrowing";
            rdoBorrowing.Size = new Size(115, 34);
            rdoBorrowing.TabIndex = 16;
            rdoBorrowing.Text = "Đang mượn";
            rdoBorrowing.TextAlign = ContentAlignment.MiddleCenter;
            rdoBorrowing.UseVisualStyleBackColor = false;
            rdoBorrowing.CheckedChanged += BorrowFilter_CheckedChanged;
            // 
            // rdoReturned
            // 
            rdoReturned.Appearance = Appearance.Button;
            rdoReturned.BackColor = Color.FromArgb(255, 252, 250);
            rdoReturned.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoReturned.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoReturned.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            rdoReturned.FlatStyle = FlatStyle.Flat;
            rdoReturned.ForeColor = Color.FromArgb(73, 52, 45);
            rdoReturned.Location = new Point(250, 2);
            rdoReturned.Name = "rdoReturned";
            rdoReturned.Size = new Size(115, 34);
            rdoReturned.TabIndex = 17;
            rdoReturned.Text = "Đã trả";
            rdoReturned.TextAlign = ContentAlignment.MiddleCenter;
            rdoReturned.UseVisualStyleBackColor = false;
            rdoReturned.CheckedChanged += BorrowFilter_CheckedChanged;
            // 
            // rdoOverdue
            // 
            rdoOverdue.Appearance = Appearance.Button;
            rdoOverdue.BackColor = Color.FromArgb(255, 252, 250);
            rdoOverdue.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoOverdue.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoOverdue.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            rdoOverdue.FlatStyle = FlatStyle.Flat;
            rdoOverdue.ForeColor = Color.FromArgb(73, 52, 45);
            rdoOverdue.Location = new Point(375, 2);
            rdoOverdue.Name = "rdoOverdue";
            rdoOverdue.Size = new Size(115, 34);
            rdoOverdue.TabIndex = 18;
            rdoOverdue.Text = "Quá hạn";
            rdoOverdue.TextAlign = ContentAlignment.MiddleCenter;
            rdoOverdue.UseVisualStyleBackColor = false;
            rdoOverdue.CheckedChanged += BorrowFilter_CheckedChanged;
            // 
            // dgvBorrow
            // 
            dgvBorrow.AllowUserToAddRows = false;
            dgvBorrow.AllowUserToDeleteRows = false;
            dgvBorrow.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 245, 238);
            dgvBorrow.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBorrow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBorrow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrow.BackgroundColor = Color.White;
            dgvBorrow.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBorrow.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBorrow.ColumnHeadersHeight = 40;
            dgvBorrow.Columns.AddRange(new DataGridViewColumn[] { colBorrowID, colBorrowBook, colBorrowDate, colBorrowDueDate, colBorrowStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBorrow.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBorrow.EnableHeadersVisualStyles = false;
            dgvBorrow.GridColor = Color.FromArgb(234, 217, 204);
            dgvBorrow.Location = new Point(15, 100);
            dgvBorrow.MultiSelect = false;
            dgvBorrow.Name = "dgvBorrow";
            dgvBorrow.ReadOnly = true;
            dgvBorrow.RowHeadersVisible = false;
            dgvBorrow.RowHeadersWidth = 51;
            dgvBorrow.RowTemplate.Height = 38;
            dgvBorrow.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrow.Size = new Size(900, 245);
            dgvBorrow.TabIndex = 19;
            dgvBorrow.CellFormatting += dgvBorrow_CellFormatting;
            // 
            // colBorrowID
            // 
            colBorrowID.FillWeight = 70F;
            colBorrowID.HeaderText = "Mã phiếu";
            colBorrowID.MinimumWidth = 6;
            colBorrowID.Name = "colBorrowID";
            colBorrowID.ReadOnly = true;
            // 
            // colBorrowBook
            // 
            colBorrowBook.FillWeight = 160F;
            colBorrowBook.HeaderText = "Tên sách";
            colBorrowBook.MinimumWidth = 6;
            colBorrowBook.Name = "colBorrowBook";
            colBorrowBook.ReadOnly = true;
            // 
            // colBorrowDate
            // 
            colBorrowDate.FillWeight = 90F;
            colBorrowDate.HeaderText = "Ngày mượn";
            colBorrowDate.MinimumWidth = 6;
            colBorrowDate.Name = "colBorrowDate";
            colBorrowDate.ReadOnly = true;
            // 
            // colBorrowDueDate
            // 
            colBorrowDueDate.FillWeight = 90F;
            colBorrowDueDate.HeaderText = "Hạn trả";
            colBorrowDueDate.MinimumWidth = 6;
            colBorrowDueDate.Name = "colBorrowDueDate";
            colBorrowDueDate.ReadOnly = true;
            // 
            // colBorrowStatus
            // 
            colBorrowStatus.HeaderText = "Trạng thái";
            colBorrowStatus.MinimumWidth = 6;
            colBorrowStatus.Name = "colBorrowStatus";
            colBorrowStatus.ReadOnly = true;
            // 
            // lblBorrowCount
            // 
            lblBorrowCount.Font = new Font("Segoe UI", 10F);
            lblBorrowCount.ForeColor = Color.FromArgb(111, 100, 95);
            lblBorrowCount.Location = new Point(15, 350);
            lblBorrowCount.Name = "lblBorrowCount";
            lblBorrowCount.Size = new Size(900, 30);
            lblBorrowCount.TabIndex = 25;
            lblBorrowCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnDetail
            // 
            btnDetail.BackColor = Color.FromArgb(235, 96, 80);
            btnDetail.Enabled = false;
            btnDetail.FlatAppearance.BorderSize = 0;
            btnDetail.FlatStyle = FlatStyle.Flat;
            btnDetail.ForeColor = Color.White;
            btnDetail.Location = new Point(525, 52);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(90, 36);
            btnDetail.TabIndex = 26;
            btnDetail.Text = "Chi tiết";
            btnDetail.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(235, 96, 80);
            btnRefresh.Enabled = false;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(621, 52);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 36);
            btnRefresh.TabIndex = 27;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnRenew
            // 
            btnRenew.BackColor = Color.FromArgb(235, 96, 80);
            btnRenew.Enabled = false;
            btnRenew.FlatAppearance.BorderSize = 0;
            btnRenew.FlatStyle = FlatStyle.Flat;
            btnRenew.ForeColor = Color.White;
            btnRenew.Location = new Point(717, 52);
            btnRenew.Name = "btnRenew";
            btnRenew.Size = new Size(90, 36);
            btnRenew.TabIndex = 28;
            btnRenew.Text = "Gia hạn";
            btnRenew.UseVisualStyleBackColor = false;
            // 
            // UCReaderBorrow
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlBorrowing);
            Controls.Add(pnlReturned);
            Controls.Add(pnlOverdue);
            Controls.Add(pnlBorrowList);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCReaderBorrow";
            Size = new Size(972, 653);
            pnlBorrowing.ResumeLayout(false);
            pnlReturned.ResumeLayout(false);
            pnlOverdue.ResumeLayout(false);
            pnlBorrowList.ResumeLayout(false);
            pnlBorrowFilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).EndInit();
            ResumeLayout(false);
        }
        #endregion

        private Label lblTitle = null!;
        private Label lblDemo = null!;
        private Panel pnlBorrowing = null!;
        private Label lblBorrowingCount = null!;
        private Label lblBorrowingCountTitle = null!;
        private Panel pnlReturned = null!;
        private Label lblReturnedCount = null!;
        private Label lblReturnedCountTitle = null!;
        private Panel pnlOverdue = null!;
        private Label lblOverdueCount = null!;
        private Label lblOverdueCountTitle = null!;
        private Panel pnlBorrowList = null!;
        private Label lblListTitle = null!;
        private Panel pnlBorrowFilter = null!;
        private RadioButton rdoAll = null!;
        private RadioButton rdoBorrowing = null!;
        private RadioButton rdoReturned = null!;
        private RadioButton rdoOverdue = null!;
        private DataGridView dgvBorrow = null!;
        private DataGridViewTextBoxColumn colBorrowID = null!;
        private DataGridViewTextBoxColumn colBorrowBook = null!;
        private DataGridViewTextBoxColumn colBorrowDate = null!;
        private DataGridViewTextBoxColumn colBorrowDueDate = null!;
        private DataGridViewTextBoxColumn colBorrowStatus = null!;
        private Label lblBorrowCount = null!;
        private Button btnRefresh;
        private Button btnDetail;
        private Button btnRenew;
    }
}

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
            components = new System.ComponentModel.Container();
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
            SuspendLayout();
            pnlBorrowing.SuspendLayout();
            pnlReturned.SuspendLayout();
            pnlOverdue.SuspendLayout();
            pnlBorrowList.SuspendLayout();
            pnlBorrowFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).BeginInit();
            // lblTitle
            lblTitle.Location = new Point(20, 18);
            lblTitle.Size = new Size(920, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Phiếu mượn trả";
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblDemo
            lblDemo.Location = new Point(22, 70);
            lblDemo.Size = new Size(920, 30);
            lblDemo.Name = "lblDemo";
            lblDemo.TabIndex = 2;
            lblDemo.Text = "Theo dõi sách đang mượn, đã trả và quá hạn • Dữ liệu minh họa";
            lblDemo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // pnlBorrowing
            pnlBorrowing.Location = new Point(20, 110);
            pnlBorrowing.Size = new Size(300, 105);
            pnlBorrowing.Name = "pnlBorrowing";
            pnlBorrowing.TabIndex = 3;
            pnlBorrowing.BackColor = Color.FromArgb(255, 252, 250);
            // lblBorrowingCount
            lblBorrowingCount.Location = new Point(18, 8);
            lblBorrowingCount.Size = new Size(264, 56);
            lblBorrowingCount.Name = "lblBorrowingCount";
            lblBorrowingCount.TabIndex = 4;
            lblBorrowingCount.Text = "0";
            lblBorrowingCount.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblBorrowingCount.ForeColor = Color.FromArgb(235, 96, 80);
            lblBorrowingCount.TextAlign = ContentAlignment.MiddleLeft;
            // lblBorrowingCountTitle
            lblBorrowingCountTitle.Location = new Point(18, 65);
            lblBorrowingCountTitle.Size = new Size(264, 30);
            lblBorrowingCountTitle.Name = "lblBorrowingCountTitle";
            lblBorrowingCountTitle.TabIndex = 5;
            lblBorrowingCountTitle.Text = "Đang mượn";
            lblBorrowingCountTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblBorrowingCountTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblBorrowingCountTitle.TextAlign = ContentAlignment.MiddleLeft;
            // pnlReturned
            pnlReturned.Location = new Point(335, 110);
            pnlReturned.Size = new Size(300, 105);
            pnlReturned.Name = "pnlReturned";
            pnlReturned.TabIndex = 6;
            pnlReturned.BackColor = Color.FromArgb(255, 252, 250);
            // lblReturnedCount
            lblReturnedCount.Location = new Point(18, 8);
            lblReturnedCount.Size = new Size(264, 56);
            lblReturnedCount.Name = "lblReturnedCount";
            lblReturnedCount.TabIndex = 7;
            lblReturnedCount.Text = "0";
            lblReturnedCount.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblReturnedCount.ForeColor = Color.FromArgb(45, 120, 75);
            lblReturnedCount.TextAlign = ContentAlignment.MiddleLeft;
            // lblReturnedCountTitle
            lblReturnedCountTitle.Location = new Point(18, 65);
            lblReturnedCountTitle.Size = new Size(264, 30);
            lblReturnedCountTitle.Name = "lblReturnedCountTitle";
            lblReturnedCountTitle.TabIndex = 8;
            lblReturnedCountTitle.Text = "Đã trả";
            lblReturnedCountTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblReturnedCountTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblReturnedCountTitle.TextAlign = ContentAlignment.MiddleLeft;
            // pnlOverdue
            pnlOverdue.Location = new Point(650, 110);
            pnlOverdue.Size = new Size(300, 105);
            pnlOverdue.Name = "pnlOverdue";
            pnlOverdue.TabIndex = 9;
            pnlOverdue.BackColor = Color.FromArgb(255, 252, 250);
            // lblOverdueCount
            lblOverdueCount.Location = new Point(18, 8);
            lblOverdueCount.Size = new Size(264, 56);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.TabIndex = 10;
            lblOverdueCount.Text = "0";
            lblOverdueCount.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblOverdueCount.ForeColor = Color.FromArgb(201, 74, 68);
            lblOverdueCount.TextAlign = ContentAlignment.MiddleLeft;
            // lblOverdueCountTitle
            lblOverdueCountTitle.Location = new Point(18, 65);
            lblOverdueCountTitle.Size = new Size(264, 30);
            lblOverdueCountTitle.Name = "lblOverdueCountTitle";
            lblOverdueCountTitle.TabIndex = 11;
            lblOverdueCountTitle.Text = "Quá hạn";
            lblOverdueCountTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblOverdueCountTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblOverdueCountTitle.TextAlign = ContentAlignment.MiddleLeft;
            // pnlBorrowList
            pnlBorrowList.Location = new Point(20, 232);
            pnlBorrowList.Size = new Size(930, 391);
            pnlBorrowList.Name = "pnlBorrowList";
            pnlBorrowList.TabIndex = 12;
            pnlBorrowList.BackColor = Color.FromArgb(255, 252, 250);
            // lblListTitle
            lblListTitle.Location = new Point(15, 8);
            lblListTitle.Size = new Size(900, 34);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.TabIndex = 13;
            lblListTitle.Text = "Danh sách phiếu mượn";
            lblListTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblListTitle.TextAlign = ContentAlignment.MiddleLeft;
            // pnlBorrowFilter
            pnlBorrowFilter.Location = new Point(15, 48);
            pnlBorrowFilter.Size = new Size(900, 40);
            pnlBorrowFilter.Name = "pnlBorrowFilter";
            pnlBorrowFilter.TabIndex = 14;
            pnlBorrowFilter.BackColor = Color.FromArgb(255, 252, 250);
            // rdoAll
            rdoAll.Location = new Point(0, 2);
            rdoAll.Size = new Size(115, 34);
            rdoAll.Name = "rdoAll";
            rdoAll.TabIndex = 15;
            rdoAll.Text = "Tất cả";
            rdoAll.Appearance = Appearance.Button;
            rdoAll.AutoSize = false;
            rdoAll.AutoCheck = true;
            rdoAll.BackColor = Color.FromArgb(255, 252, 250);
            rdoAll.ForeColor = Color.FromArgb(73, 52, 45);
            rdoAll.FlatStyle = FlatStyle.Flat;
            rdoAll.TextAlign = ContentAlignment.MiddleCenter;
            rdoAll.UseVisualStyleBackColor = false;
            rdoAll.Checked = true;
            rdoAll.FlatAppearance.BorderSize = 1;
            rdoAll.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoAll.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoAll.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            // rdoBorrowing
            rdoBorrowing.Location = new Point(125, 2);
            rdoBorrowing.Size = new Size(115, 34);
            rdoBorrowing.Name = "rdoBorrowing";
            rdoBorrowing.TabIndex = 16;
            rdoBorrowing.Text = "Đang mượn";
            rdoBorrowing.Appearance = Appearance.Button;
            rdoBorrowing.AutoSize = false;
            rdoBorrowing.AutoCheck = true;
            rdoBorrowing.BackColor = Color.FromArgb(255, 252, 250);
            rdoBorrowing.ForeColor = Color.FromArgb(73, 52, 45);
            rdoBorrowing.FlatStyle = FlatStyle.Flat;
            rdoBorrowing.TextAlign = ContentAlignment.MiddleCenter;
            rdoBorrowing.UseVisualStyleBackColor = false;
            rdoBorrowing.Checked = false;
            rdoBorrowing.FlatAppearance.BorderSize = 1;
            rdoBorrowing.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoBorrowing.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoBorrowing.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            // rdoReturned
            rdoReturned.Location = new Point(250, 2);
            rdoReturned.Size = new Size(115, 34);
            rdoReturned.Name = "rdoReturned";
            rdoReturned.TabIndex = 17;
            rdoReturned.Text = "Đã trả";
            rdoReturned.Appearance = Appearance.Button;
            rdoReturned.AutoSize = false;
            rdoReturned.AutoCheck = true;
            rdoReturned.BackColor = Color.FromArgb(255, 252, 250);
            rdoReturned.ForeColor = Color.FromArgb(73, 52, 45);
            rdoReturned.FlatStyle = FlatStyle.Flat;
            rdoReturned.TextAlign = ContentAlignment.MiddleCenter;
            rdoReturned.UseVisualStyleBackColor = false;
            rdoReturned.Checked = false;
            rdoReturned.FlatAppearance.BorderSize = 1;
            rdoReturned.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoReturned.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoReturned.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            // rdoOverdue
            rdoOverdue.Location = new Point(375, 2);
            rdoOverdue.Size = new Size(115, 34);
            rdoOverdue.Name = "rdoOverdue";
            rdoOverdue.TabIndex = 18;
            rdoOverdue.Text = "Quá hạn";
            rdoOverdue.Appearance = Appearance.Button;
            rdoOverdue.AutoSize = false;
            rdoOverdue.AutoCheck = true;
            rdoOverdue.BackColor = Color.FromArgb(255, 252, 250);
            rdoOverdue.ForeColor = Color.FromArgb(73, 52, 45);
            rdoOverdue.FlatStyle = FlatStyle.Flat;
            rdoOverdue.TextAlign = ContentAlignment.MiddleCenter;
            rdoOverdue.UseVisualStyleBackColor = false;
            rdoOverdue.Checked = false;
            rdoOverdue.FlatAppearance.BorderSize = 1;
            rdoOverdue.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            rdoOverdue.FlatAppearance.CheckedBackColor = Color.FromArgb(250, 219, 216);
            rdoOverdue.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 229);
            // dgvBorrow
            dgvBorrow.Location = new Point(15, 100);
            dgvBorrow.Size = new Size(900, 245);
            dgvBorrow.Name = "dgvBorrow";
            dgvBorrow.TabIndex = 19;
            dgvBorrow.BackgroundColor = Color.White;
            dgvBorrow.BorderStyle = BorderStyle.None;
            dgvBorrow.AllowUserToAddRows = false;
            dgvBorrow.AllowUserToDeleteRows = false;
            dgvBorrow.AllowUserToResizeRows = false;
            dgvBorrow.ReadOnly = true;
            dgvBorrow.RowHeadersVisible = false;
            dgvBorrow.MultiSelect = false;
            dgvBorrow.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrow.EnableHeadersVisualStyles = false;
            dgvBorrow.ColumnHeadersHeight = 40;
            dgvBorrow.GridColor = Color.FromArgb(234, 217, 204);
            dgvBorrow.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 96, 80);
            dgvBorrow.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBorrow.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvBorrow.DefaultCellStyle.ForeColor = Color.FromArgb(73, 52, 45);
            dgvBorrow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dgvBorrow.DefaultCellStyle.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dgvBorrow.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 245, 238);
            dgvBorrow.RowTemplate.Height = 38;
            // colBorrowID
            colBorrowID.Name = "colBorrowID";
            colBorrowID.HeaderText = "Mã phiếu";
            colBorrowID.FillWeight = 70F;
            colBorrowID.ReadOnly = true;
            // colBorrowBook
            colBorrowBook.Name = "colBorrowBook";
            colBorrowBook.HeaderText = "Tên sách";
            colBorrowBook.FillWeight = 160F;
            colBorrowBook.ReadOnly = true;
            // colBorrowDate
            colBorrowDate.Name = "colBorrowDate";
            colBorrowDate.HeaderText = "Ngày mượn";
            colBorrowDate.FillWeight = 90F;
            colBorrowDate.ReadOnly = true;
            // colBorrowDueDate
            colBorrowDueDate.Name = "colBorrowDueDate";
            colBorrowDueDate.HeaderText = "Hạn trả";
            colBorrowDueDate.FillWeight = 90F;
            colBorrowDueDate.ReadOnly = true;
            // colBorrowStatus
            colBorrowStatus.Name = "colBorrowStatus";
            colBorrowStatus.HeaderText = "Trạng thái";
            colBorrowStatus.FillWeight = 100F;
            colBorrowStatus.ReadOnly = true;
            dgvBorrow.Columns.AddRange(new DataGridViewColumn[] { colBorrowID, colBorrowBook, colBorrowDate, colBorrowDueDate, colBorrowStatus });
            // lblBorrowCount
            lblBorrowCount.Location = new Point(15, 350);
            lblBorrowCount.Size = new Size(900, 30);
            lblBorrowCount.Name = "lblBorrowCount";
            lblBorrowCount.TabIndex = 25;
            lblBorrowCount.Text = "";
            lblBorrowCount.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblBorrowCount.ForeColor = Color.FromArgb(111, 100, 95);
            lblBorrowCount.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDemo);
            this.Controls.Add(pnlBorrowing);
            this.Controls.Add(pnlReturned);
            this.Controls.Add(pnlOverdue);
            this.Controls.Add(pnlBorrowList);
            pnlBorrowing.Controls.Add(lblBorrowingCount);
            pnlBorrowing.Controls.Add(lblBorrowingCountTitle);
            pnlReturned.Controls.Add(lblReturnedCount);
            pnlReturned.Controls.Add(lblReturnedCountTitle);
            pnlOverdue.Controls.Add(lblOverdueCount);
            pnlOverdue.Controls.Add(lblOverdueCountTitle);
            pnlBorrowList.Controls.Add(lblListTitle);
            pnlBorrowList.Controls.Add(pnlBorrowFilter);
            pnlBorrowList.Controls.Add(dgvBorrow);
            pnlBorrowList.Controls.Add(lblBorrowCount);
            pnlBorrowFilter.Controls.Add(rdoAll);
            pnlBorrowFilter.Controls.Add(rdoBorrowing);
            pnlBorrowFilter.Controls.Add(rdoReturned);
            pnlBorrowFilter.Controls.Add(rdoOverdue);
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            ForeColor = Color.FromArgb(73, 52, 45);
            Font = new Font("Segoe UI", 10F);
            Name = "UCReaderBorrow";
            Size = new Size(972, 653);
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            rdoAll.CheckedChanged += BorrowFilter_CheckedChanged;
            rdoBorrowing.CheckedChanged += BorrowFilter_CheckedChanged;
            rdoReturned.CheckedChanged += BorrowFilter_CheckedChanged;
            rdoOverdue.CheckedChanged += BorrowFilter_CheckedChanged;
            dgvBorrow.CellFormatting += dgvBorrow_CellFormatting;
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).EndInit();
            pnlBorrowFilter.ResumeLayout(false);
            pnlBorrowList.ResumeLayout(false);
            pnlOverdue.ResumeLayout(false);
            pnlReturned.ResumeLayout(false);
            pnlBorrowing.ResumeLayout(false);
            pnlBorrowing.PerformLayout();
            pnlReturned.PerformLayout();
            pnlOverdue.PerformLayout();
            pnlBorrowList.PerformLayout();
            pnlBorrowFilter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
    }
}

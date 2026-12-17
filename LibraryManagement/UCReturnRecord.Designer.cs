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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDemo = new Label();
            pnlList = new Panel();
            lblListTitle = new Label();
            txtFindReader = new TextBox();
            btnFindReader = new Button();
            btnRefresh = new Button();
            btnConfirmReturn = new Button();
            btnDetail = new Button();
            dgvBorrowRecord = new DataGridView();
            lblCount = new Label();
            pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowRecord).BeginInit();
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
            pnlList.Controls.Add(txtFindReader);
            pnlList.Controls.Add(btnFindReader);
            pnlList.Controls.Add(btnRefresh);
            pnlList.Controls.Add(btnConfirmReturn);
            pnlList.Controls.Add(btnDetail);
            pnlList.Controls.Add(dgvBorrowRecord);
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
            // txtFindReader
            // 
            txtFindReader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFindReader.BorderStyle = BorderStyle.FixedSingle;
            txtFindReader.Font = new Font("Segoe UI", 10F);
            txtFindReader.ForeColor = Color.FromArgb(73, 52, 45);
            txtFindReader.Location = new Point(15, 60);
            txtFindReader.Name = "txtFindReader";
            txtFindReader.PlaceholderText = "Nhập từ khóa...";
            txtFindReader.Size = new Size(490, 30);
            txtFindReader.TabIndex = 1;
            // 
            // btnFindReader
            // 
            btnFindReader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFindReader.BackColor = Color.FromArgb(235, 96, 80);
            btnFindReader.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnFindReader.FlatAppearance.BorderSize = 0;
            btnFindReader.FlatStyle = FlatStyle.Flat;
            btnFindReader.ForeColor = Color.White;
            btnFindReader.Location = new Point(520, 58);
            btnFindReader.Name = "btnFindReader";
            btnFindReader.Size = new Size(115, 36);
            btnFindReader.TabIndex = 2;
            btnFindReader.Text = "Tìm kiếm";
            btnFindReader.UseVisualStyleBackColor = false;
            btnFindReader.Click += btnFindReader_Click;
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
            // btnConfirmReturn
            // 
            btnConfirmReturn.BackColor = Color.FromArgb(235, 96, 80);
            btnConfirmReturn.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnConfirmReturn.FlatAppearance.BorderSize = 0;
            btnConfirmReturn.FlatStyle = FlatStyle.Flat;
            btnConfirmReturn.ForeColor = Color.White;
            btnConfirmReturn.Location = new Point(15, 108);
            btnConfirmReturn.Name = "btnConfirmReturn";
            btnConfirmReturn.Size = new Size(135, 36);
            btnConfirmReturn.TabIndex = 4;
            btnConfirmReturn.Text = "Xác nhận trả";
            btnConfirmReturn.UseVisualStyleBackColor = false;
            btnConfirmReturn.Click += btnConfirmReturn_Click;
            // 
            // btnDetail
            // 
            btnDetail.BackColor = Color.FromArgb(255, 252, 250);
            btnDetail.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnDetail.FlatStyle = FlatStyle.Flat;
            btnDetail.ForeColor = Color.FromArgb(73, 52, 45);
            btnDetail.Location = new Point(160, 108);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(135, 36);
            btnDetail.TabIndex = 5;
            btnDetail.Text = "Chi tiết";
            btnDetail.UseVisualStyleBackColor = false;
            btnDetail.Click += btnDetail_Click;
            // 
            // dgvBorrowRecord
            // 
            dgvBorrowRecord.AllowUserToAddRows = false;
            dgvBorrowRecord.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 245, 238);
            dgvBorrowRecord.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBorrowRecord.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBorrowRecord.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowRecord.BackgroundColor = Color.White;
            dgvBorrowRecord.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBorrowRecord.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBorrowRecord.ColumnHeadersHeight = 38;
            dgvBorrowRecord.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBorrowRecord.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBorrowRecord.EnableHeadersVisualStyles = false;
            dgvBorrowRecord.GridColor = Color.FromArgb(234, 217, 204);
            dgvBorrowRecord.Location = new Point(15, 160);
            dgvBorrowRecord.MultiSelect = false;
            dgvBorrowRecord.Name = "dgvBorrowRecord";
            dgvBorrowRecord.ReadOnly = true;
            dgvBorrowRecord.RowHeadersVisible = false;
            dgvBorrowRecord.RowHeadersWidth = 51;
            dgvBorrowRecord.RowTemplate.Height = 35;
            dgvBorrowRecord.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowRecord.Size = new Size(902, 300);
            dgvBorrowRecord.TabIndex = 6;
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
            ((System.ComponentModel.ISupportInitialize)dgvBorrowRecord).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private Label lblTitle = null!;
        private Label lblDemo = null!;
        private Panel pnlList = null!;
        private Label lblListTitle = null!;
        private TextBox txtFindReader = null!;
        private Button btnFindReader = null!;
        private Button btnRefresh = null!;
        private Button btnConfirmReturn = null!;
        private Button btnDetail = null!;
        private DataGridView dgvBorrowRecord = null!;
        private Label lblCount = null!;
    }
}

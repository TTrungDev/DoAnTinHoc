using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCBorrowRecord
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
            panel2 = new Panel();
            label1 = new Label();
            lblDemo = new Label();
            panel1 = new Panel();
            btnFindBook = new Button();
            cboFindBook = new ComboBox();
            cboFindReader = new ComboBox();
            txtQuantityBook = new TextBox();
            label5 = new Label();
            label3 = new Label();
            btnFindReader = new Button();
            btnRefresh = new Button();
            lblReaderID = new Label();
            lblReaderName = new Label();
            lblPhoneNumberReader = new Label();
            label8 = new Label();
            label7 = new Label();
            label4 = new Label();
            txtRemainingQuantityBook = new TextBox();
            dtpReturnBook = new DateTimePicker();
            btnAddBook = new Button();
            panel3 = new Panel();
            label2 = new Label();
            dgvBorrowDetails = new DataGridView();
            btnDeleteRow = new Button();
            SaveBorrowSlip = new Button();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowDetails).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(255, 252, 250);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblDemo);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(972, 103);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(235, 96, 80);
            label1.Location = new Point(20, 16);
            label1.Name = "label1";
            label1.Size = new Size(920, 50);
            label1.TabIndex = 0;
            label1.Text = "Mượn sách";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.Location = new Point(22, 70);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(920, 28);
            lblDemo.TabIndex = 1;
            lblDemo.Text = "Lập phiếu mượn thử";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(255, 252, 250);
            panel1.Controls.Add(btnFindBook);
            panel1.Controls.Add(cboFindBook);
            panel1.Controls.Add(cboFindReader);
            panel1.Controls.Add(txtQuantityBook);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnFindReader);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(lblReaderID);
            panel1.Controls.Add(lblReaderName);
            panel1.Controls.Add(lblPhoneNumberReader);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtRemainingQuantityBook);
            panel1.Controls.Add(dtpReturnBook);
            panel1.Controls.Add(btnAddBook);
            panel1.Location = new Point(20, 112);
            panel1.Name = "panel1";
            panel1.Size = new Size(932, 210);
            panel1.TabIndex = 1;
            // 
            // btnFindBook
            // 
            btnFindBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFindBook.BackColor = Color.FromArgb(235, 96, 80);
            btnFindBook.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnFindBook.FlatAppearance.BorderSize = 0;
            btnFindBook.FlatStyle = FlatStyle.Flat;
            btnFindBook.ForeColor = Color.White;
            btnFindBook.Location = new Point(253, 148);
            btnFindBook.Name = "btnFindBook";
            btnFindBook.Size = new Size(110, 36);
            btnFindBook.TabIndex = 21;
            btnFindBook.Text = "Tìm kiếm";
            btnFindBook.UseVisualStyleBackColor = false;
            btnFindBook.Click += btnFindBook_Click;
            // 
            // cboFindBook
            // 
            cboFindBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFindBook.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboFindBook.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboFindBook.FormattingEnabled = true;
            cboFindBook.Location = new Point(30, 150);
            cboFindBook.Name = "cboFindBook";
            cboFindBook.Size = new Size(201, 31);
            cboFindBook.TabIndex = 20;
            cboFindBook.SelectedIndexChanged += cboFindBook_SelectedIndexChanged;
            // 
            // cboFindReader
            // 
            cboFindReader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboFindReader.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboFindReader.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboFindReader.FormattingEnabled = true;
            cboFindReader.Location = new Point(30, 47);
            cboFindReader.Name = "cboFindReader";
            cboFindReader.Size = new Size(315, 31);
            cboFindReader.TabIndex = 19;
            cboFindReader.SelectedIndexChanged += cboFindReader_SelectedIndexChanged;
            // 
            // txtQuantityBook
            // 
            txtQuantityBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtQuantityBook.Location = new Point(510, 154);
            txtQuantityBook.Name = "txtQuantityBook";
            txtQuantityBook.Size = new Size(110, 30);
            txtQuantityBook.TabIndex = 17;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(73, 52, 45);
            label5.Location = new Point(512, 120);
            label5.Name = "label5";
            label5.Size = new Size(100, 30);
            label5.TabIndex = 16;
            label5.Text = "Số lượng";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.Location = new Point(15, 8);
            label3.Name = "label3";
            label3.Size = new Size(250, 32);
            label3.TabIndex = 0;
            label3.Text = "1. Độc giả";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnFindReader
            // 
            btnFindReader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFindReader.BackColor = Color.FromArgb(235, 96, 80);
            btnFindReader.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnFindReader.FlatAppearance.BorderSize = 0;
            btnFindReader.FlatStyle = FlatStyle.Flat;
            btnFindReader.ForeColor = Color.White;
            btnFindReader.Location = new Point(385, 44);
            btnFindReader.Name = "btnFindReader";
            btnFindReader.Size = new Size(110, 36);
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
            btnRefresh.Location = new Point(510, 44);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 36);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblReaderID
            // 
            lblReaderID.Font = new Font("Segoe UI", 10F);
            lblReaderID.ForeColor = Color.FromArgb(73, 52, 45);
            lblReaderID.Location = new Point(15, 85);
            lblReaderID.Name = "lblReaderID";
            lblReaderID.Size = new Size(190, 30);
            lblReaderID.TabIndex = 4;
            lblReaderID.Text = "Mã độc giả:  ";
            lblReaderID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblReaderName
            // 
            lblReaderName.Font = new Font("Segoe UI", 10F);
            lblReaderName.ForeColor = Color.FromArgb(73, 52, 45);
            lblReaderName.Location = new Point(215, 85);
            lblReaderName.Name = "lblReaderName";
            lblReaderName.Size = new Size(300, 30);
            lblReaderName.TabIndex = 5;
            lblReaderName.Text = "Tên độc giả: ";
            lblReaderName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPhoneNumberReader
            // 
            lblPhoneNumberReader.Font = new Font("Segoe UI", 10F);
            lblPhoneNumberReader.ForeColor = Color.FromArgb(73, 52, 45);
            lblPhoneNumberReader.Location = new Point(530, 85);
            lblPhoneNumberReader.Name = "lblPhoneNumberReader";
            lblPhoneNumberReader.Size = new Size(375, 30);
            lblPhoneNumberReader.TabIndex = 6;
            lblPhoneNumberReader.Text = "Số điện thoại: ";
            lblPhoneNumberReader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(73, 52, 45);
            label8.Location = new Point(15, 120);
            label8.Name = "label8";
            label8.Size = new Size(330, 30);
            label8.TabIndex = 7;
            label8.Text = "2. Tên sách";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.FromArgb(73, 52, 45);
            label7.Location = new Point(380, 120);
            label7.Name = "label7";
            label7.Size = new Size(127, 30);
            label7.TabIndex = 8;
            label7.Text = "Số lượng còn";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(73, 52, 45);
            label4.Location = new Point(640, 120);
            label4.Name = "label4";
            label4.Size = new Size(140, 30);
            label4.TabIndex = 10;
            label4.Text = "Ngày trả";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtRemainingQuantityBook
            // 
            txtRemainingQuantityBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtRemainingQuantityBook.BorderStyle = BorderStyle.FixedSingle;
            txtRemainingQuantityBook.Font = new Font("Segoe UI", 10F);
            txtRemainingQuantityBook.ForeColor = Color.FromArgb(73, 52, 45);
            txtRemainingQuantityBook.Location = new Point(380, 154);
            txtRemainingQuantityBook.Name = "txtRemainingQuantityBook";
            txtRemainingQuantityBook.ReadOnly = true;
            txtRemainingQuantityBook.Size = new Size(100, 30);
            txtRemainingQuantityBook.TabIndex = 12;
            // 
            // dtpReturnBook
            // 
            dtpReturnBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpReturnBook.Format = DateTimePickerFormat.Short;
            dtpReturnBook.Location = new Point(640, 154);
            dtpReturnBook.Name = "dtpReturnBook";
            dtpReturnBook.Size = new Size(155, 30);
            dtpReturnBook.TabIndex = 14;
            // 
            // btnAddBook
            // 
            btnAddBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddBook.BackColor = Color.FromArgb(235, 96, 80);
            btnAddBook.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnAddBook.FlatAppearance.BorderSize = 0;
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.ForeColor = Color.White;
            btnAddBook.Location = new Point(805, 150);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(112, 38);
            btnAddBook.TabIndex = 15;
            btnAddBook.Text = "Thêm sách";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(255, 252, 250);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dgvBorrowDetails);
            panel3.Controls.Add(btnDeleteRow);
            panel3.Controls.Add(SaveBorrowSlip);
            panel3.Location = new Point(20, 334);
            panel3.Name = "panel3";
            panel3.Size = new Size(932, 291);
            panel3.TabIndex = 2;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(73, 52, 45);
            label2.Location = new Point(15, 8);
            label2.Name = "label2";
            label2.Size = new Size(900, 32);
            label2.TabIndex = 0;
            label2.Text = "3. Chi tiết phiếu";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvBorrowDetails
            // 
            dgvBorrowDetails.AllowUserToAddRows = false;
            dgvBorrowDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 245, 238);
            dgvBorrowDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBorrowDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBorrowDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowDetails.BackgroundColor = Color.White;
            dgvBorrowDetails.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBorrowDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBorrowDetails.ColumnHeadersHeight = 38;
            dgvBorrowDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 219, 216);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBorrowDetails.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBorrowDetails.EnableHeadersVisualStyles = false;
            dgvBorrowDetails.GridColor = Color.FromArgb(234, 217, 204);
            dgvBorrowDetails.Location = new Point(15, 48);
            dgvBorrowDetails.MultiSelect = false;
            dgvBorrowDetails.Name = "dgvBorrowDetails";
            dgvBorrowDetails.ReadOnly = true;
            dgvBorrowDetails.RowHeadersVisible = false;
            dgvBorrowDetails.RowHeadersWidth = 51;
            dgvBorrowDetails.RowTemplate.Height = 35;
            dgvBorrowDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowDetails.Size = new Size(902, 183);
            dgvBorrowDetails.TabIndex = 1;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteRow.BackColor = Color.FromArgb(255, 252, 250);
            btnDeleteRow.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            btnDeleteRow.FlatStyle = FlatStyle.Flat;
            btnDeleteRow.ForeColor = Color.FromArgb(73, 52, 45);
            btnDeleteRow.Location = new Point(650, 242);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(125, 36);
            btnDeleteRow.TabIndex = 2;
            btnDeleteRow.Text = "Xóa dòng";
            btnDeleteRow.UseVisualStyleBackColor = false;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // SaveBorrowSlip
            // 
            SaveBorrowSlip.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SaveBorrowSlip.BackColor = Color.FromArgb(235, 96, 80);
            SaveBorrowSlip.Enabled = false;
            SaveBorrowSlip.FlatAppearance.BorderColor = Color.FromArgb(234, 217, 204);
            SaveBorrowSlip.FlatAppearance.BorderSize = 0;
            SaveBorrowSlip.FlatStyle = FlatStyle.Flat;
            SaveBorrowSlip.ForeColor = Color.White;
            SaveBorrowSlip.Location = new Point(790, 242);
            SaveBorrowSlip.Name = "SaveBorrowSlip";
            SaveBorrowSlip.Size = new Size(127, 36);
            SaveBorrowSlip.TabIndex = 3;
            SaveBorrowSlip.Text = "Lưu phiếu";
            SaveBorrowSlip.UseVisualStyleBackColor = false;
            SaveBorrowSlip.Click += btnSaveBorrowSlip_Click;
            // 
            // UCBorrowRecord
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCBorrowRecord";
            Size = new Size(972, 653);
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBorrowDetails).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private Panel panel2 = null!;
        private Label label1 = null!;
        private Label lblDemo = null!;
        private Panel panel1 = null!;
        private Label label3 = null!;
        private Button btnFindReader = null!;
        private Button btnRefresh = null!;
        private Label lblReaderID = null!;
        private Label lblReaderName = null!;
        private Label lblPhoneNumberReader = null!;
        private Label label8 = null!;
        private Label label7 = null!;
        private Label label4 = null!;
        private TextBox txtRemainingQuantityBook = null!;
        private DateTimePicker dtpReturnBook = null!;
        private Button btnAddBook = null!;
        private Panel panel3 = null!;
        private Label label2 = null!;
        private DataGridView dgvBorrowDetails = null!;
        private Button btnDeleteRow = null!;
        private Button SaveBorrowSlip = null!;
        private Label label5;
        private TextBox txtQuantityBook;
        private ComboBox cboFindReader;
        private CheckBox checkBox1;
        private ComboBox cboFindBook;
        private Button btnFindBook;
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCReader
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
            lblDemo = new Label();
            pnlReadersList = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            dgvReaders = new DataGridView();
            colReaderID = new DataGridViewTextBoxColumn();
            colReaderName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblCount = new Label();
            lblCardTitle1 = new Label();
            pnlCard1 = new Panel();
            txtAddress = new TextBox();
            txtEmail = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtPhone = new TextBox();
            txtFullName = new TextBox();
            label1 = new Label();
            btnRefresh = new Button();
            pnlReadersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReaders).BeginInit();
            pnlCard1.SuspendLayout();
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
            lblTitle.Text = "Quản lý độc giả";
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
            // pnlReadersList
            // 
            pnlReadersList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlReadersList.BackColor = Color.FromArgb(255, 252, 250);
            pnlReadersList.Controls.Add(btnRefresh);
            pnlReadersList.Controls.Add(txtSearch);
            pnlReadersList.Controls.Add(btnSearch);
            pnlReadersList.Controls.Add(btnAdd);
            pnlReadersList.Controls.Add(btnEdit);
            pnlReadersList.Controls.Add(btnDelete);
            pnlReadersList.Controls.Add(dgvReaders);
            pnlReadersList.Controls.Add(lblCount);
            pnlReadersList.Location = new Point(20, 220);
            pnlReadersList.Name = "pnlReadersList";
            pnlReadersList.Size = new Size(932, 405);
            pnlReadersList.TabIndex = 5;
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
            txtSearch.TextChanged += txtSearch_TextChanged;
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
            btnAdd.Location = new Point(562, 12);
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
            btnEdit.Location = new Point(658, 12);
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
            btnDelete.Location = new Point(754, 15);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 36);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // dgvReaders
            // 
            dgvReaders.AllowUserToAddRows = false;
            dgvReaders.AllowUserToDeleteRows = false;
            dgvReaders.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 245, 238);
            dgvReaders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvReaders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReaders.BackgroundColor = Color.White;
            dgvReaders.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvReaders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvReaders.ColumnHeadersHeight = 40;
            dgvReaders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReaders.Columns.AddRange(new DataGridViewColumn[] { colReaderID, colReaderName, colPhone, colEmail, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.SelectionBackColor = Color.MistyRose;
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvReaders.DefaultCellStyle = dataGridViewCellStyle3;
            dgvReaders.EnableHeadersVisualStyles = false;
            dgvReaders.GridColor = Color.FromArgb(234, 217, 204);
            dgvReaders.Location = new Point(15, 65);
            dgvReaders.MultiSelect = false;
            dgvReaders.Name = "dgvReaders";
            dgvReaders.ReadOnly = true;
            dgvReaders.RowHeadersVisible = false;
            dgvReaders.RowHeadersWidth = 51;
            dgvReaders.RowTemplate.Height = 38;
            dgvReaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReaders.Size = new Size(902, 285);
            dgvReaders.TabIndex = 5;
            // 
            // colReaderID
            // 
            colReaderID.FillWeight = 75F;
            colReaderID.HeaderText = "Mã độc giả";
            colReaderID.MinimumWidth = 6;
            colReaderID.Name = "colReaderID";
            colReaderID.ReadOnly = true;
            // 
            // colReaderName
            // 
            colReaderName.FillWeight = 145F;
            colReaderName.HeaderText = "Họ tên";
            colReaderName.MinimumWidth = 6;
            colReaderName.Name = "colReaderName";
            colReaderName.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.FillWeight = 95F;
            colPhone.HeaderText = "Điện thoại";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.FillWeight = 150F;
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 6;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 95F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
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
            // lblCardTitle1
            // 
            lblCardTitle1.Font = new Font("Segoe UI", 10F);
            lblCardTitle1.ForeColor = Color.FromArgb(73, 52, 45);
            lblCardTitle1.Location = new Point(15, 14);
            lblCardTitle1.Name = "lblCardTitle1";
            lblCardTitle1.Size = new Size(92, 30);
            lblCardTitle1.TabIndex = 1;
            lblCardTitle1.Text = "Họ và tên";
            lblCardTitle1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(255, 252, 250);
            pnlCard1.Controls.Add(txtAddress);
            pnlCard1.Controls.Add(txtEmail);
            pnlCard1.Controls.Add(label3);
            pnlCard1.Controls.Add(label2);
            pnlCard1.Controls.Add(txtPhone);
            pnlCard1.Controls.Add(txtFullName);
            pnlCard1.Controls.Add(label1);
            pnlCard1.Controls.Add(lblCardTitle1);
            pnlCard1.Location = new Point(20, 110);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(932, 92);
            pnlCard1.TabIndex = 2;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.White;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddress.Location = new Point(555, 50);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(302, 30);
            txtAddress.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmail.Location = new Point(555, 14);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(302, 30);
            txtEmail.TabIndex = 7;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.Location = new Point(486, 52);
            label3.Name = "label3";
            label3.Size = new Size(70, 30);
            label3.TabIndex = 6;
            label3.Text = "Địa Chỉ";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(73, 52, 45);
            label2.Location = new Point(486, 14);
            label2.Name = "label2";
            label2.Size = new Size(54, 30);
            label2.TabIndex = 5;
            label2.Text = "Email";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.White;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.ForeColor = Color.FromArgb(73, 52, 45);
            txtPhone.Location = new Point(141, 53);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(274, 30);
            txtPhone.TabIndex = 4;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.White;
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.ForeColor = Color.FromArgb(73, 52, 45);
            txtFullName.Location = new Point(113, 14);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(302, 30);
            txtFullName.TabIndex = 3;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(73, 52, 45);
            label1.Location = new Point(15, 53);
            label1.Name = "label1";
            label1.Size = new Size(120, 30);
            label1.TabIndex = 2;
            label1.Text = "Số điện thoại";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(235, 96, 80);
            btnRefresh.Enabled = false;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(466, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 36);
            btnRefresh.TabIndex = 28;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // UCReader
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlCard1);
            Controls.Add(pnlReadersList);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCReader";
            Size = new Size(972, 653);
            pnlReadersList.ResumeLayout(false);
            pnlReadersList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReaders).EndInit();
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            ResumeLayout(false);
        }
        #endregion
        private Label lblTitle;
        private Label lblDemo;
        private Panel pnlReadersList;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView dgvReaders;
        private DataGridViewTextBoxColumn colReaderID;
        private DataGridViewTextBoxColumn colReaderName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblCount;
        private Label lblCardTitle1;
        private Panel pnlCard1;
        private Label label2;
        private TextBox textBox2;
        private TextBox txtFullName;
        private Label label1;
        private TextBox txtAddress;
        private TextBox txtEmail;
        private Label label3;
        private TextBox txtPhone;
        private Button btnRefresh;
    }
}

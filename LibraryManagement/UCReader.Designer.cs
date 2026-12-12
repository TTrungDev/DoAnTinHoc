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
            btnRefresh = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            dgvReaders = new DataGridView();
            lblCount = new Label();
            lblCardTitle1 = new Label();
            pnlCard1 = new Panel();
            cboGender = new ComboBox();
            label6 = new Label();
            dtpBirthDate = new DateTimePicker();
            label5 = new Label();
            label4 = new Label();
            label = new Label();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            txtAddress = new TextBox();
            txtEmail = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtPhone = new TextBox();
            txtFullName = new TextBox();
            label1 = new Label();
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
            pnlReadersList.Location = new Point(20, 278);
            pnlReadersList.Name = "pnlReadersList";
            pnlReadersList.Size = new Size(932, 347);
            pnlReadersList.TabIndex = 5;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(235, 96, 80);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(466, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 36);
            btnRefresh.TabIndex = 28;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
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
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(562, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 36);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(235, 96, 80);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(658, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 36);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(235, 96, 80);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(754, 15);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 36);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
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
            dgvReaders.Location = new Point(18, 57);
            dgvReaders.MultiSelect = false;
            dgvReaders.Name = "dgvReaders";
            dgvReaders.ReadOnly = true;
            dgvReaders.RowHeadersVisible = false;
            dgvReaders.RowHeadersWidth = 51;
            dgvReaders.RowTemplate.Height = 38;
            dgvReaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReaders.Size = new Size(902, 227);
            dgvReaders.TabIndex = 5;
            dgvReaders.CellClick += dgvReaders_CellClick;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.ForeColor = Color.FromArgb(73, 52, 45);
            lblCount.Location = new Point(15, 302);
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
            pnlCard1.Controls.Add(cboGender);
            pnlCard1.Controls.Add(label6);
            pnlCard1.Controls.Add(dtpBirthDate);
            pnlCard1.Controls.Add(label5);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Controls.Add(label);
            pnlCard1.Controls.Add(txtPassword);
            pnlCard1.Controls.Add(txtUsername);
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
            pnlCard1.Size = new Size(932, 162);
            pnlCard1.TabIndex = 2;
            // 
            // cboGender
            // 
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.FormattingEnabled = true;
            cboGender.Items.AddRange(new object[] { "Nam", "", "Nữ" });
            cboGender.Location = new Point(744, 97);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(151, 31);
            cboGender.TabIndex = 16;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.FromArgb(73, 52, 45);
            label6.Location = new Point(657, 98);
            label6.Name = "label6";
            label6.Size = new Size(84, 30);
            label6.TabIndex = 15;
            label6.Text = "Giới tính";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.CustomFormat = "dd/MM/yyyy";
            dtpBirthDate.Format = DateTimePickerFormat.Custom;
            dtpBirthDate.Location = new Point(749, 14);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(146, 30);
            dtpBirthDate.TabIndex = 14;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(73, 52, 45);
            label5.Location = new Point(657, 14);
            label5.Name = "label5";
            label5.Size = new Size(91, 30);
            label5.TabIndex = 13;
            label5.Text = "Ngày sinh";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(73, 52, 45);
            label4.Location = new Point(323, 98);
            label4.Name = "label4";
            label4.Size = new Size(84, 30);
            label4.TabIndex = 12;
            label4.Text = "Mật khẩu";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label
            // 
            label.Font = new Font("Segoe UI", 10F);
            label.ForeColor = Color.FromArgb(73, 52, 45);
            label.Location = new Point(312, 52);
            label.Name = "label";
            label.Size = new Size(126, 30);
            label.TabIndex = 11;
            label.Text = "Tên đăng nhập";
            label.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.ForeColor = Color.FromArgb(73, 52, 45);
            txtPassword.Location = new Point(413, 98);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(215, 30);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.ForeColor = Color.FromArgb(73, 52, 45);
            txtUsername.Location = new Point(444, 54);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(184, 30);
            txtUsername.TabIndex = 9;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.White;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddress.Location = new Point(399, 14);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(229, 30);
            txtAddress.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmail.Location = new Point(104, 55);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(202, 30);
            txtEmail.TabIndex = 7;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.Location = new Point(323, 14);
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
            label2.Location = new Point(18, 53);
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
            txtPhone.Location = new Point(141, 102);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(176, 30);
            txtPhone.TabIndex = 4;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.White;
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.ForeColor = Color.FromArgb(73, 52, 45);
            txtFullName.Location = new Point(104, 14);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(202, 30);
            txtFullName.TabIndex = 3;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(73, 52, 45);
            label1.Location = new Point(15, 100);
            label1.Name = "label1";
            label1.Size = new Size(120, 30);
            label1.TabIndex = 2;
            label1.Text = "Số điện thoại";
            label1.TextAlign = ContentAlignment.MiddleLeft;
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
        private Label label4;
        private Label label;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label label5;
        private ComboBox cboGender;
        private Label label6;
        private DateTimePicker dtpBirthDate;
    }
}

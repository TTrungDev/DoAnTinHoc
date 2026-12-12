using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCAdminSettings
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblDemo = new Label();
            pnlLibraryInfo = new Panel();
            lblLibraryInfo = new Label();
            lblInfo0 = new Label();
            txtLibraryName = new TextBox();
            lblInfo1 = new Label();
            txtEmail = new TextBox();
            lblInfo2 = new Label();
            txtPhone = new TextBox();
            lblInfo3 = new Label();
            txtAddress = new TextBox();
            pnlBorrowSettings = new Panel();
            lblBorrowSettings = new Label();
            lblRule0 = new Label();
            nudMaxBooks = new NumericUpDown();
            lblRule1 = new Label();
            nudBorrowDays = new NumericUpDown();
            lblRule2 = new Label();
            nudFinePerDay = new NumericUpDown();
            lblRule3 = new Label();
            nudMaxRenew = new NumericUpDown();
            pnlDatabaseSettings = new Panel();
            lblDatabase = new Label();
            btnBackup = new Button();
            btnRestore = new Button();
            pnlSecuritySettings = new Panel();
            txtConfirmPassword = new TextBox();
            label4 = new Label();
            txtNewPassword = new TextBox();
            label3 = new Label();
            txtOldPassword = new TextBox();
            label2 = new Label();
            txtUsername = new TextBox();
            label1 = new Label();
            lblSecurity = new Label();
            btnChangePassword = new Button();
            btnManageAccounts = new Button();
            btnResetSettings = new Button();
            btnSaveSettings = new Button();
            label5 = new Label();
            panel4 = new Panel();
            cboRole = new ComboBox();
            txtAccountFullName = new TextBox();
            txtAccountID = new TextBox();
            txtAccountUsername = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            pnlAccounts = new Panel();
            btnCloseAccounts = new Button();
            btnUpdateRole = new Button();
            btnRefreshAccounts = new Button();
            dgvAccounts = new DataGridView();
            pnlLibraryInfo.SuspendLayout();
            pnlBorrowSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaxBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBorrowDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFinePerDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxRenew).BeginInit();
            pnlDatabaseSettings.SuspendLayout();
            pnlSecuritySettings.SuspendLayout();
            panel4.SuspendLayout();
            pnlAccounts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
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
            lblTitle.Text = "Cài đặt hệ thống";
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
            // pnlLibraryInfo
            // 
            pnlLibraryInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLibraryInfo.BackColor = Color.FromArgb(255, 252, 250);
            pnlLibraryInfo.Controls.Add(lblLibraryInfo);
            pnlLibraryInfo.Controls.Add(lblInfo0);
            pnlLibraryInfo.Controls.Add(txtLibraryName);
            pnlLibraryInfo.Controls.Add(lblInfo1);
            pnlLibraryInfo.Controls.Add(txtEmail);
            pnlLibraryInfo.Controls.Add(lblInfo2);
            pnlLibraryInfo.Controls.Add(txtPhone);
            pnlLibraryInfo.Controls.Add(lblInfo3);
            pnlLibraryInfo.Controls.Add(txtAddress);
            pnlLibraryInfo.Location = new Point(20, 110);
            pnlLibraryInfo.Name = "pnlLibraryInfo";
            pnlLibraryInfo.Size = new Size(450, 290);
            pnlLibraryInfo.TabIndex = 2;
            // 
            // lblLibraryInfo
            // 
            lblLibraryInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLibraryInfo.ForeColor = Color.FromArgb(73, 52, 45);
            lblLibraryInfo.Location = new Point(15, 8);
            lblLibraryInfo.Name = "lblLibraryInfo";
            lblLibraryInfo.Size = new Size(420, 40);
            lblLibraryInfo.TabIndex = 0;
            lblLibraryInfo.Text = "Thông tin thư viện";
            lblLibraryInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfo0
            // 
            lblInfo0.Font = new Font("Segoe UI", 10F);
            lblInfo0.ForeColor = Color.FromArgb(73, 52, 45);
            lblInfo0.Location = new Point(15, 58);
            lblInfo0.Name = "lblInfo0";
            lblInfo0.Size = new Size(130, 30);
            lblInfo0.TabIndex = 1;
            lblInfo0.Text = "Tên thư viện";
            lblInfo0.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtLibraryName
            // 
            txtLibraryName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLibraryName.BorderStyle = BorderStyle.FixedSingle;
            txtLibraryName.ForeColor = Color.FromArgb(73, 52, 45);
            txtLibraryName.Location = new Point(145, 58);
            txtLibraryName.Name = "txtLibraryName";
            txtLibraryName.Size = new Size(285, 30);
            txtLibraryName.TabIndex = 2;
            txtLibraryName.Text = "Thư viện";
            // 
            // lblInfo1
            // 
            lblInfo1.Font = new Font("Segoe UI", 10F);
            lblInfo1.ForeColor = Color.FromArgb(73, 52, 45);
            lblInfo1.Location = new Point(15, 112);
            lblInfo1.Name = "lblInfo1";
            lblInfo1.Size = new Size(130, 30);
            lblInfo1.TabIndex = 3;
            lblInfo1.Text = "Email";
            lblInfo1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmail.Location = new Point(145, 112);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(285, 30);
            txtEmail.TabIndex = 4;
            // 
            // lblInfo2
            // 
            lblInfo2.Font = new Font("Segoe UI", 10F);
            lblInfo2.ForeColor = Color.FromArgb(73, 52, 45);
            lblInfo2.Location = new Point(15, 166);
            lblInfo2.Name = "lblInfo2";
            lblInfo2.Size = new Size(130, 30);
            lblInfo2.TabIndex = 5;
            lblInfo2.Text = "Số điện thoại";
            lblInfo2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.ForeColor = Color.FromArgb(73, 52, 45);
            txtPhone.Location = new Point(145, 166);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(285, 30);
            txtPhone.TabIndex = 6;
            // 
            // lblInfo3
            // 
            lblInfo3.Font = new Font("Segoe UI", 10F);
            lblInfo3.ForeColor = Color.FromArgb(73, 52, 45);
            lblInfo3.Location = new Point(15, 220);
            lblInfo3.Name = "lblInfo3";
            lblInfo3.Size = new Size(130, 30);
            lblInfo3.TabIndex = 7;
            lblInfo3.Text = "Địa chỉ";
            lblInfo3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddress.Location = new Point(145, 220);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(285, 30);
            txtAddress.TabIndex = 8;
            // 
            // pnlBorrowSettings
            // 
            pnlBorrowSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlBorrowSettings.BackColor = Color.FromArgb(255, 252, 250);
            pnlBorrowSettings.Controls.Add(lblBorrowSettings);
            pnlBorrowSettings.Controls.Add(lblRule0);
            pnlBorrowSettings.Controls.Add(nudMaxBooks);
            pnlBorrowSettings.Controls.Add(lblRule1);
            pnlBorrowSettings.Controls.Add(nudBorrowDays);
            pnlBorrowSettings.Controls.Add(lblRule2);
            pnlBorrowSettings.Controls.Add(nudFinePerDay);
            pnlBorrowSettings.Controls.Add(lblRule3);
            pnlBorrowSettings.Controls.Add(nudMaxRenew);
            pnlBorrowSettings.Location = new Point(485, 110);
            pnlBorrowSettings.Name = "pnlBorrowSettings";
            pnlBorrowSettings.Size = new Size(467, 290);
            pnlBorrowSettings.TabIndex = 3;
            // 
            // lblBorrowSettings
            // 
            lblBorrowSettings.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBorrowSettings.ForeColor = Color.FromArgb(73, 52, 45);
            lblBorrowSettings.Location = new Point(15, 8);
            lblBorrowSettings.Name = "lblBorrowSettings";
            lblBorrowSettings.Size = new Size(430, 40);
            lblBorrowSettings.TabIndex = 0;
            lblBorrowSettings.Text = "Quy định mượn trả";
            lblBorrowSettings.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRule0
            // 
            lblRule0.Font = new Font("Segoe UI", 10F);
            lblRule0.ForeColor = Color.FromArgb(73, 52, 45);
            lblRule0.Location = new Point(15, 58);
            lblRule0.Name = "lblRule0";
            lblRule0.Size = new Size(235, 30);
            lblRule0.TabIndex = 1;
            lblRule0.Text = "Số sách tối đa";
            lblRule0.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudMaxBooks
            // 
            nudMaxBooks.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudMaxBooks.Location = new Point(260, 58);
            nudMaxBooks.Name = "nudMaxBooks";
            nudMaxBooks.Size = new Size(185, 30);
            nudMaxBooks.TabIndex = 2;
            nudMaxBooks.ThousandsSeparator = true;
            nudMaxBooks.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblRule1
            // 
            lblRule1.Font = new Font("Segoe UI", 10F);
            lblRule1.ForeColor = Color.FromArgb(73, 52, 45);
            lblRule1.Location = new Point(15, 112);
            lblRule1.Name = "lblRule1";
            lblRule1.Size = new Size(235, 30);
            lblRule1.TabIndex = 3;
            lblRule1.Text = "Số ngày mượn";
            lblRule1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudBorrowDays
            // 
            nudBorrowDays.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudBorrowDays.Location = new Point(260, 112);
            nudBorrowDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudBorrowDays.Name = "nudBorrowDays";
            nudBorrowDays.Size = new Size(185, 30);
            nudBorrowDays.TabIndex = 4;
            nudBorrowDays.ThousandsSeparator = true;
            nudBorrowDays.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // lblRule2
            // 
            lblRule2.Font = new Font("Segoe UI", 10F);
            lblRule2.ForeColor = Color.FromArgb(73, 52, 45);
            lblRule2.Location = new Point(15, 166);
            lblRule2.Name = "lblRule2";
            lblRule2.Size = new Size(235, 30);
            lblRule2.TabIndex = 5;
            lblRule2.Text = "Tiền phạt / ngày";
            lblRule2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudFinePerDay
            // 
            nudFinePerDay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudFinePerDay.Location = new Point(260, 166);
            nudFinePerDay.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudFinePerDay.Name = "nudFinePerDay";
            nudFinePerDay.Size = new Size(185, 30);
            nudFinePerDay.TabIndex = 6;
            nudFinePerDay.ThousandsSeparator = true;
            nudFinePerDay.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // lblRule3
            // 
            lblRule3.Font = new Font("Segoe UI", 10F);
            lblRule3.ForeColor = Color.FromArgb(73, 52, 45);
            lblRule3.Location = new Point(15, 220);
            lblRule3.Name = "lblRule3";
            lblRule3.Size = new Size(235, 30);
            lblRule3.TabIndex = 7;
            lblRule3.Text = "Số lần gia hạn";
            lblRule3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudMaxRenew
            // 
            nudMaxRenew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudMaxRenew.Location = new Point(260, 220);
            nudMaxRenew.Name = "nudMaxRenew";
            nudMaxRenew.Size = new Size(185, 30);
            nudMaxRenew.TabIndex = 8;
            nudMaxRenew.ThousandsSeparator = true;
            nudMaxRenew.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // pnlDatabaseSettings
            // 
            pnlDatabaseSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlDatabaseSettings.BackColor = Color.FromArgb(255, 252, 250);
            pnlDatabaseSettings.Controls.Add(lblDatabase);
            pnlDatabaseSettings.Controls.Add(btnBackup);
            pnlDatabaseSettings.Controls.Add(btnRestore);
            pnlDatabaseSettings.Location = new Point(20, 415);
            pnlDatabaseSettings.Name = "pnlDatabaseSettings";
            pnlDatabaseSettings.Size = new Size(450, 172);
            pnlDatabaseSettings.TabIndex = 4;
            // 
            // lblDatabase
            // 
            lblDatabase.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDatabase.ForeColor = Color.FromArgb(73, 52, 45);
            lblDatabase.Location = new Point(15, 8);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(420, 40);
            lblDatabase.TabIndex = 0;
            lblDatabase.Text = "Cơ sở dữ liệu";
            lblDatabase.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBackup
            // 
            btnBackup.BackColor = Color.FromArgb(235, 96, 80);
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.FlatStyle = FlatStyle.Flat;
            btnBackup.ForeColor = Color.White;
            btnBackup.Location = new Point(15, 114);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(195, 40);
            btnBackup.TabIndex = 1;
            btnBackup.Text = "Sao lưu";
            btnBackup.UseVisualStyleBackColor = false;
            btnBackup.Click += btnBackup_Click;
            // 
            // btnRestore
            // 
            btnRestore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRestore.BackColor = Color.FromArgb(235, 96, 80);
            btnRestore.Enabled = false;
            btnRestore.FlatAppearance.BorderSize = 0;
            btnRestore.FlatStyle = FlatStyle.Flat;
            btnRestore.ForeColor = Color.White;
            btnRestore.Location = new Point(240, 114);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(195, 40);
            btnRestore.TabIndex = 2;
            btnRestore.Text = "Khôi phục";
            btnRestore.UseVisualStyleBackColor = false;
            btnRestore.Click += btnRestore_Click;
            // 
            // pnlSecuritySettings
            // 
            pnlSecuritySettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlSecuritySettings.BackColor = Color.FromArgb(255, 252, 250);
            pnlSecuritySettings.Controls.Add(txtConfirmPassword);
            pnlSecuritySettings.Controls.Add(label4);
            pnlSecuritySettings.Controls.Add(txtNewPassword);
            pnlSecuritySettings.Controls.Add(label3);
            pnlSecuritySettings.Controls.Add(txtOldPassword);
            pnlSecuritySettings.Controls.Add(label2);
            pnlSecuritySettings.Controls.Add(txtUsername);
            pnlSecuritySettings.Controls.Add(label1);
            pnlSecuritySettings.Controls.Add(lblSecurity);
            pnlSecuritySettings.Controls.Add(btnChangePassword);
            pnlSecuritySettings.Controls.Add(btnManageAccounts);
            pnlSecuritySettings.Location = new Point(485, 415);
            pnlSecuritySettings.Name = "pnlSecuritySettings";
            pnlSecuritySettings.Size = new Size(467, 235);
            pnlSecuritySettings.TabIndex = 5;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.ForeColor = Color.FromArgb(73, 52, 45);
            txtConfirmPassword.Location = new Point(139, 150);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(298, 30);
            txtConfirmPassword.TabIndex = 11;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(73, 52, 45);
            label4.Location = new Point(15, 150);
            label4.Name = "label4";
            label4.Size = new Size(118, 30);
            label4.TabIndex = 10;
            label4.Text = "Xác nhận mật khẩu";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.ForeColor = Color.FromArgb(73, 52, 45);
            txtNewPassword.Location = new Point(139, 114);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(298, 30);
            txtNewPassword.TabIndex = 9;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.Location = new Point(15, 112);
            label3.Name = "label3";
            label3.Size = new Size(118, 30);
            label3.TabIndex = 8;
            label3.Text = "Mật khẩu mới";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtOldPassword
            // 
            txtOldPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOldPassword.BorderStyle = BorderStyle.FixedSingle;
            txtOldPassword.ForeColor = Color.FromArgb(73, 52, 45);
            txtOldPassword.Location = new Point(139, 80);
            txtOldPassword.Name = "txtOldPassword";
            txtOldPassword.Size = new Size(298, 30);
            txtOldPassword.TabIndex = 7;
            txtOldPassword.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(73, 52, 45);
            label2.Location = new Point(15, 78);
            label2.Name = "label2";
            label2.Size = new Size(118, 30);
            label2.TabIndex = 6;
            label2.Text = "Mật khẩu cũ";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.ForeColor = Color.FromArgb(73, 52, 45);
            txtUsername.Location = new Point(139, 48);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(298, 30);
            txtUsername.TabIndex = 5;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(73, 52, 45);
            label1.Location = new Point(15, 48);
            label1.Name = "label1";
            label1.Size = new Size(128, 30);
            label1.TabIndex = 3;
            label1.Text = "Tên đăng nhập";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSecurity
            // 
            lblSecurity.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSecurity.ForeColor = Color.FromArgb(73, 52, 45);
            lblSecurity.Location = new Point(15, 8);
            lblSecurity.Name = "lblSecurity";
            lblSecurity.Size = new Size(435, 40);
            lblSecurity.TabIndex = 0;
            lblSecurity.Text = "Bảo mật tài khoản";
            lblSecurity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnChangePassword
            // 
            btnChangePassword.BackColor = Color.FromArgb(235, 96, 80);
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.Location = new Point(15, 192);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(200, 40);
            btnChangePassword.TabIndex = 1;
            btnChangePassword.Text = "Đổi mật khẩu";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // btnManageAccounts
            // 
            btnManageAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnManageAccounts.BackColor = Color.FromArgb(235, 96, 80);
            btnManageAccounts.FlatAppearance.BorderSize = 0;
            btnManageAccounts.FlatStyle = FlatStyle.Flat;
            btnManageAccounts.ForeColor = Color.White;
            btnManageAccounts.Location = new Point(230, 192);
            btnManageAccounts.Name = "btnManageAccounts";
            btnManageAccounts.Size = new Size(215, 40);
            btnManageAccounts.TabIndex = 2;
            btnManageAccounts.Text = "Quản lý tài khoản";
            btnManageAccounts.UseVisualStyleBackColor = false;
            btnManageAccounts.Click += btnManageAccounts_Click;
            // 
            // btnResetSettings
            // 
            btnResetSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetSettings.BackColor = Color.FromArgb(235, 96, 80);
            btnResetSettings.FlatAppearance.BorderSize = 0;
            btnResetSettings.FlatStyle = FlatStyle.Flat;
            btnResetSettings.ForeColor = Color.White;
            btnResetSettings.Location = new Point(35, 593);
            btnResetSettings.Name = "btnResetSettings";
            btnResetSettings.Size = new Size(170, 45);
            btnResetSettings.TabIndex = 6;
            btnResetSettings.Text = "Giá trị mặc định";
            btnResetSettings.UseVisualStyleBackColor = false;
            btnResetSettings.Click += btnResetSettings_Click;
            // 
            // btnSaveSettings
            // 
            btnSaveSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveSettings.BackColor = Color.FromArgb(235, 96, 80);
            btnSaveSettings.FlatAppearance.BorderSize = 0;
            btnSaveSettings.FlatStyle = FlatStyle.Flat;
            btnSaveSettings.ForeColor = Color.White;
            btnSaveSettings.Location = new Point(260, 593);
            btnSaveSettings.Name = "btnSaveSettings";
            btnSaveSettings.Size = new Size(182, 45);
            btnSaveSettings.TabIndex = 7;
            btnSaveSettings.Text = "Lưu cài đặt";
            btnSaveSettings.UseVisualStyleBackColor = false;
            btnSaveSettings.Click += btnSaveSettings_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label5.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(235, 96, 80);
            label5.Location = new Point(15, 20);
            label5.Name = "label5";
            label5.Size = new Size(920, 50);
            label5.TabIndex = 1;
            label5.Text = "Quản lý tài khoản";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.FromArgb(255, 252, 250);
            panel4.Controls.Add(cboRole);
            panel4.Controls.Add(txtAccountFullName);
            panel4.Controls.Add(txtAccountID);
            panel4.Controls.Add(txtAccountUsername);
            panel4.Controls.Add(label9);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label6);
            panel4.Location = new Point(23, 73);
            panel4.Name = "panel4";
            panel4.Size = new Size(930, 132);
            panel4.TabIndex = 4;
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "Admin", "", "Librarian", "", "Reader" });
            cboRole.Location = new Point(554, 70);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(209, 31);
            cboRole.TabIndex = 18;
            // 
            // txtAccountFullName
            // 
            txtAccountFullName.BackColor = Color.White;
            txtAccountFullName.BorderStyle = BorderStyle.FixedSingle;
            txtAccountFullName.ForeColor = Color.FromArgb(73, 52, 45);
            txtAccountFullName.Location = new Point(133, 71);
            txtAccountFullName.Name = "txtAccountFullName";
            txtAccountFullName.ReadOnly = true;
            txtAccountFullName.Size = new Size(273, 30);
            txtAccountFullName.TabIndex = 17;
            // 
            // txtAccountID
            // 
            txtAccountID.BackColor = Color.White;
            txtAccountID.BorderStyle = BorderStyle.FixedSingle;
            txtAccountID.ForeColor = Color.FromArgb(73, 52, 45);
            txtAccountID.Location = new Point(133, 15);
            txtAccountID.Name = "txtAccountID";
            txtAccountID.ReadOnly = true;
            txtAccountID.Size = new Size(273, 30);
            txtAccountID.TabIndex = 16;
            // 
            // txtAccountUsername
            // 
            txtAccountUsername.BackColor = Color.White;
            txtAccountUsername.BorderStyle = BorderStyle.FixedSingle;
            txtAccountUsername.ForeColor = Color.FromArgb(73, 52, 45);
            txtAccountUsername.Location = new Point(554, 15);
            txtAccountUsername.Name = "txtAccountUsername";
            txtAccountUsername.ReadOnly = true;
            txtAccountUsername.Size = new Size(273, 30);
            txtAccountUsername.TabIndex = 15;
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.FromArgb(73, 52, 45);
            label9.Location = new Point(433, 77);
            label9.Name = "label9";
            label9.Size = new Size(91, 24);
            label9.TabIndex = 14;
            label9.Text = "vai trò";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.FromArgb(73, 52, 45);
            label8.Location = new Point(425, 16);
            label8.Name = "label8";
            label8.Size = new Size(123, 24);
            label8.TabIndex = 13;
            label8.Text = "Tên đăng nhập";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.FromArgb(73, 52, 45);
            label7.Location = new Point(12, 77);
            label7.Name = "label7";
            label7.Size = new Size(98, 24);
            label7.TabIndex = 12;
            label7.Text = "Họ và tên";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.FromArgb(73, 52, 45);
            label6.Location = new Point(12, 16);
            label6.Name = "label6";
            label6.Size = new Size(119, 24);
            label6.TabIndex = 11;
            label6.Text = "Mã tài khoản";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            label6.Click += label6_Click;
            // 
            // pnlAccounts
            // 
            pnlAccounts.Controls.Add(btnCloseAccounts);
            pnlAccounts.Controls.Add(btnUpdateRole);
            pnlAccounts.Controls.Add(btnRefreshAccounts);
            pnlAccounts.Controls.Add(dgvAccounts);
            pnlAccounts.Controls.Add(panel4);
            pnlAccounts.Controls.Add(label5);
            pnlAccounts.Dock = DockStyle.Fill;
            pnlAccounts.Location = new Point(0, 0);
            pnlAccounts.Name = "pnlAccounts";
            pnlAccounts.Size = new Size(972, 653);
            pnlAccounts.TabIndex = 8;
            pnlAccounts.Paint += pnlAccounts_Paint;
            // 
            // btnCloseAccounts
            // 
            btnCloseAccounts.BackColor = Color.FromArgb(235, 96, 80);
            btnCloseAccounts.FlatAppearance.BorderSize = 0;
            btnCloseAccounts.FlatStyle = FlatStyle.Flat;
            btnCloseAccounts.ForeColor = Color.White;
            btnCloseAccounts.Location = new Point(862, 216);
            btnCloseAccounts.Name = "btnCloseAccounts";
            btnCloseAccounts.Size = new Size(90, 36);
            btnCloseAccounts.TabIndex = 31;
            btnCloseAccounts.Text = "Quay lại";
            btnCloseAccounts.UseVisualStyleBackColor = false;
            btnCloseAccounts.Click += btnCloseAccounts_Click;
            // 
            // btnUpdateRole
            // 
            btnUpdateRole.BackColor = Color.FromArgb(235, 96, 80);
            btnUpdateRole.FlatAppearance.BorderSize = 0;
            btnUpdateRole.FlatStyle = FlatStyle.Flat;
            btnUpdateRole.ForeColor = Color.White;
            btnUpdateRole.Location = new Point(741, 216);
            btnUpdateRole.Name = "btnUpdateRole";
            btnUpdateRole.Size = new Size(109, 36);
            btnUpdateRole.TabIndex = 30;
            btnUpdateRole.Text = "Đổi quyền";
            btnUpdateRole.UseVisualStyleBackColor = false;
            btnUpdateRole.Click += btnUpdateRole_Click;
            // 
            // btnRefreshAccounts
            // 
            btnRefreshAccounts.BackColor = Color.FromArgb(235, 96, 80);
            btnRefreshAccounts.FlatAppearance.BorderSize = 0;
            btnRefreshAccounts.FlatStyle = FlatStyle.Flat;
            btnRefreshAccounts.ForeColor = Color.White;
            btnRefreshAccounts.Location = new Point(645, 216);
            btnRefreshAccounts.Name = "btnRefreshAccounts";
            btnRefreshAccounts.Size = new Size(90, 36);
            btnRefreshAccounts.TabIndex = 29;
            btnRefreshAccounts.Text = "Làm mới";
            btnRefreshAccounts.UseVisualStyleBackColor = false;
            btnRefreshAccounts.Click += btnRefreshAccounts_Click;
            // 
            // dgvAccounts
            // 
            dgvAccounts.AllowUserToAddRows = false;
            dgvAccounts.AllowUserToDeleteRows = false;
            dgvAccounts.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(255, 245, 238);
            dgvAccounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccounts.BackgroundColor = Color.White;
            dgvAccounts.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(235, 96, 80);
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvAccounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvAccounts.ColumnHeadersHeight = 40;
            dgvAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Window;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle9.SelectionBackColor = Color.MistyRose;
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(73, 52, 45);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvAccounts.DefaultCellStyle = dataGridViewCellStyle9;
            dgvAccounts.EnableHeadersVisualStyles = false;
            dgvAccounts.GridColor = Color.FromArgb(234, 217, 204);
            dgvAccounts.Location = new Point(22, 276);
            dgvAccounts.MultiSelect = false;
            dgvAccounts.Name = "dgvAccounts";
            dgvAccounts.ReadOnly = true;
            dgvAccounts.RowHeadersVisible = false;
            dgvAccounts.RowHeadersWidth = 51;
            dgvAccounts.RowTemplate.Height = 38;
            dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccounts.Size = new Size(931, 350);
            dgvAccounts.TabIndex = 6;
            dgvAccounts.CellContentClick += dgvAccounts_CellContentClick;
            // 
            // UCAdminSettings
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(btnResetSettings);
            Controls.Add(btnSaveSettings);
            Controls.Add(pnlDatabaseSettings);
            Controls.Add(pnlAccounts);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlLibraryInfo);
            Controls.Add(pnlBorrowSettings);
            Controls.Add(pnlSecuritySettings);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCAdminSettings";
            Size = new Size(972, 653);
            pnlLibraryInfo.ResumeLayout(false);
            pnlLibraryInfo.PerformLayout();
            pnlBorrowSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudMaxBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBorrowDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFinePerDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxRenew).EndInit();
            pnlDatabaseSettings.ResumeLayout(false);
            pnlSecuritySettings.ResumeLayout(false);
            pnlSecuritySettings.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            pnlAccounts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private Label lblTitle;
        private Label lblDemo;
        private Panel pnlLibraryInfo;
        private Panel pnlBorrowSettings;
        private Label lblLibraryInfo;
        private Label lblInfo0;
        private TextBox txtLibraryName;
        private Label lblInfo1;
        private TextBox txtEmail;
        private Label lblInfo2;
        private TextBox txtPhone;
        private Label lblInfo3;
        private TextBox txtAddress;
        private Label lblBorrowSettings;
        private Label lblRule0;
        private NumericUpDown nudMaxBooks;
        private Label lblRule1;
        private NumericUpDown nudBorrowDays;
        private Label lblRule2;
        private NumericUpDown nudFinePerDay;
        private Label lblRule3;
        private NumericUpDown nudMaxRenew;
        private Panel pnlDatabaseSettings;
        private Label lblDatabase;
        private Button btnBackup;
        private Button btnRestore;
        private Panel pnlSecuritySettings;
        private Label lblSecurity;
        private Button btnChangePassword;
        private Button btnManageAccounts;
        private Button btnResetSettings;
        private Button btnSaveSettings;
        private TextBox txtUsername;
        private Label label1;
        private Label label2;
        private TextBox txtConfirmPassword;
        private Label label4;
        private TextBox txtNewPassword;
        private Label label3;
        private TextBox txtOldPassword;
        private Label label5;
        private Panel panel4;
        private ComboBox cboRole;
        private TextBox txtAccountFullName;
        private TextBox txtAccountID;
        private TextBox txtAccountUsername;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Panel pnlAccounts;
        private DataGridView dgvAccounts;
        private Button btnCloseAccounts;
        private Button btnUpdateRole;
        private Button btnRefreshAccounts;
    }
}

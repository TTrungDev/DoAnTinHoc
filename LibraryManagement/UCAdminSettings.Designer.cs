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
            lblSecurity = new Label();
            btnChangePassword = new Button();
            btnManageAccounts = new Button();
            btnResetSettings = new Button();
            btnSaveSettings = new Button();
            pnlLibraryInfo.SuspendLayout();
            pnlBorrowSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaxBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBorrowDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFinePerDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxRenew).BeginInit();
            pnlDatabaseSettings.SuspendLayout();
            pnlSecuritySettings.SuspendLayout();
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
            pnlDatabaseSettings.Size = new Size(450, 130);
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
            btnBackup.Enabled = false;
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.FlatStyle = FlatStyle.Flat;
            btnBackup.ForeColor = Color.White;
            btnBackup.Location = new Point(15, 60);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(195, 40);
            btnBackup.TabIndex = 1;
            btnBackup.Text = "Sao lưu";
            btnBackup.UseVisualStyleBackColor = false;
            // 
            // btnRestore
            // 
            btnRestore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRestore.BackColor = Color.FromArgb(235, 96, 80);
            btnRestore.Enabled = false;
            btnRestore.FlatAppearance.BorderSize = 0;
            btnRestore.FlatStyle = FlatStyle.Flat;
            btnRestore.ForeColor = Color.White;
            btnRestore.Location = new Point(225, 60);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(195, 40);
            btnRestore.TabIndex = 2;
            btnRestore.Text = "Khôi phục";
            btnRestore.UseVisualStyleBackColor = false;
            // 
            // pnlSecuritySettings
            // 
            pnlSecuritySettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlSecuritySettings.BackColor = Color.FromArgb(255, 252, 250);
            pnlSecuritySettings.Controls.Add(lblSecurity);
            pnlSecuritySettings.Controls.Add(btnChangePassword);
            pnlSecuritySettings.Controls.Add(btnManageAccounts);
            pnlSecuritySettings.Location = new Point(485, 415);
            pnlSecuritySettings.Name = "pnlSecuritySettings";
            pnlSecuritySettings.Size = new Size(467, 130);
            pnlSecuritySettings.TabIndex = 5;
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
            btnChangePassword.Enabled = false;
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.Location = new Point(15, 60);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(200, 40);
            btnChangePassword.TabIndex = 1;
            btnChangePassword.Text = "Đổi mật khẩu";
            btnChangePassword.UseVisualStyleBackColor = false;
            // 
            // btnManageAccounts
            // 
            btnManageAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnManageAccounts.BackColor = Color.FromArgb(235, 96, 80);
            btnManageAccounts.Enabled = false;
            btnManageAccounts.FlatAppearance.BorderSize = 0;
            btnManageAccounts.FlatStyle = FlatStyle.Flat;
            btnManageAccounts.ForeColor = Color.White;
            btnManageAccounts.Location = new Point(230, 60);
            btnManageAccounts.Name = "btnManageAccounts";
            btnManageAccounts.Size = new Size(215, 40);
            btnManageAccounts.TabIndex = 2;
            btnManageAccounts.Text = "Quản lý tài khoản";
            btnManageAccounts.UseVisualStyleBackColor = false;
            // 
            // btnResetSettings
            // 
            btnResetSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetSettings.BackColor = Color.FromArgb(235, 96, 80);
            btnResetSettings.FlatAppearance.BorderSize = 0;
            btnResetSettings.FlatStyle = FlatStyle.Flat;
            btnResetSettings.ForeColor = Color.White;
            btnResetSettings.Location = new Point(585, 565);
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
            btnSaveSettings.Enabled = false;
            btnSaveSettings.FlatAppearance.BorderSize = 0;
            btnSaveSettings.FlatStyle = FlatStyle.Flat;
            btnSaveSettings.ForeColor = Color.White;
            btnSaveSettings.Location = new Point(770, 565);
            btnSaveSettings.Name = "btnSaveSettings";
            btnSaveSettings.Size = new Size(182, 45);
            btnSaveSettings.TabIndex = 7;
            btnSaveSettings.Text = "Lưu cài đặt";
            btnSaveSettings.UseVisualStyleBackColor = false;
            // 
            // UCAdminSettings
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlLibraryInfo);
            Controls.Add(pnlBorrowSettings);
            Controls.Add(pnlDatabaseSettings);
            Controls.Add(pnlSecuritySettings);
            Controls.Add(btnResetSettings);
            Controls.Add(btnSaveSettings);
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
    }
}

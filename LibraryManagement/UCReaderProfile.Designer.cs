using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    partial class UCReaderProfile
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
            lblTitle = new Label();
            lblDemo = new Label();
            pnlProfileCard = new Panel();
            lblProfileName = new Label();
            lblProfileStatus = new Label();
            tlpProfile = new TableLayoutPanel();
            pnlDeposit = new Panel();
            btnChangePassword = new Button();
            lblDepositTitle = new Label();
            lblDepositAmount = new Label();
            txtDepositAmount = new TextBox();
            btnDeposit = new Button();
            pnlBalance = new Panel();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            pnlPersonalInfo = new Panel();
            dateTimePicker1 = new DateTimePicker();
            btnRefresh = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            lblPersonalTitle = new Label();
            txtReaderIDLabel = new Label();
            txtReaderID = new TextBox();
            txtFullNameLabel = new Label();
            txtFullName = new TextBox();
            txtPhoneLabel = new Label();
            txtPhone = new TextBox();
            txtEmailLabel = new Label();
            txtEmail = new TextBox();
            txtAddressLabel = new Label();
            txtAddress = new TextBox();
            pnlChangePassword = new Panel();
            btnCancelPassword = new Button();
            txtConfirmPassword = new TextBox();
            label6 = new Label();
            txtNewPassword = new TextBox();
            label5 = new Label();
            label4 = new Label();
            btnSavePassword = new Button();
            label3 = new Label();
            txtOldPassword = new TextBox();
            pnlProfileCard.SuspendLayout();
            tlpProfile.SuspendLayout();
            pnlDeposit.SuspendLayout();
            pnlBalance.SuspendLayout();
            pnlPersonalInfo.SuspendLayout();
            pnlChangePassword.SuspendLayout();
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
            lblTitle.Text = "Thông tin cá nhân";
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
            lblDemo.Text = "Thông tin độc giả và quỹ thư viện";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlProfileCard
            // 
            pnlProfileCard.BackColor = Color.FromArgb(255, 252, 250);
            pnlProfileCard.Controls.Add(lblProfileName);
            pnlProfileCard.Controls.Add(lblProfileStatus);
            pnlProfileCard.Location = new Point(20, 110);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Size = new Size(930, 76);
            pnlProfileCard.TabIndex = 3;
            // 
            // lblProfileName
            // 
            lblProfileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProfileName.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblProfileName.ForeColor = Color.FromArgb(235, 96, 80);
            lblProfileName.Location = new Point(20, 10);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.Size = new Size(366, 38);
            lblProfileName.TabIndex = 4;
            lblProfileName.Text = "Nguyễn Văn An (mẫu)";
            lblProfileName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblProfileStatus
            // 
            lblProfileStatus.Font = new Font("Segoe UI", 10F);
            lblProfileStatus.ForeColor = Color.FromArgb(111, 100, 95);
            lblProfileStatus.Location = new Point(20, 49);
            lblProfileStatus.Name = "lblProfileStatus";
            lblProfileStatus.Size = new Size(900, 27);
            lblProfileStatus.TabIndex = 5;
            lblProfileStatus.Text = "Mã độc giả: DG001  |  Trạng thái: Hoạt động";
            lblProfileStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpProfile
            // 
            tlpProfile.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpProfile.ColumnCount = 2;
            tlpProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpProfile.Controls.Add(pnlDeposit, 1, 1);
            tlpProfile.Controls.Add(pnlBalance, 1, 0);
            tlpProfile.Controls.Add(pnlPersonalInfo, 0, 0);
            tlpProfile.Location = new Point(15, 192);
            tlpProfile.Name = "tlpProfile";
            tlpProfile.RowCount = 1;
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpProfile.Size = new Size(935, 458);
            tlpProfile.TabIndex = 23;
            tlpProfile.Paint += tableLayoutPanel1_Paint;
            // 
            // pnlDeposit
            // 
            pnlDeposit.BackColor = Color.FromArgb(255, 252, 250);
            pnlDeposit.Controls.Add(btnChangePassword);
            pnlDeposit.Controls.Add(lblDepositTitle);
            pnlDeposit.Controls.Add(lblDepositAmount);
            pnlDeposit.Controls.Add(txtDepositAmount);
            pnlDeposit.Controls.Add(btnDeposit);
            pnlDeposit.Dock = DockStyle.Fill;
            pnlDeposit.Location = new Point(517, 167);
            pnlDeposit.Name = "pnlDeposit";
            pnlDeposit.Size = new Size(415, 288);
            pnlDeposit.TabIndex = 23;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnChangePassword.BackColor = Color.FromArgb(235, 96, 80);
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.Location = new Point(18, 188);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(348, 42);
            btnChangePassword.TabIndex = 28;
            btnChangePassword.Text = "Đổi mật khẩu";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // lblDepositTitle
            // 
            lblDepositTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDepositTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblDepositTitle.Location = new Point(18, 12);
            lblDepositTitle.Margin = new Padding(5);
            lblDepositTitle.Name = "lblDepositTitle";
            lblDepositTitle.Size = new Size(360, 38);
            lblDepositTitle.TabIndex = 23;
            lblDepositTitle.Text = "Nạp quỹ";
            lblDepositTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDepositAmount
            // 
            lblDepositAmount.Font = new Font("Segoe UI", 10F);
            lblDepositAmount.ForeColor = Color.FromArgb(73, 52, 45);
            lblDepositAmount.Location = new Point(18, 55);
            lblDepositAmount.Name = "lblDepositAmount";
            lblDepositAmount.Size = new Size(360, 25);
            lblDepositAmount.TabIndex = 24;
            lblDepositAmount.Text = "Số tiền (VND)";
            lblDepositAmount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDepositAmount
            // 
            txtDepositAmount.BackColor = Color.White;
            txtDepositAmount.BorderStyle = BorderStyle.FixedSingle;
            txtDepositAmount.Font = new Font("Segoe UI", 11F);
            txtDepositAmount.ForeColor = Color.FromArgb(73, 52, 45);
            txtDepositAmount.Location = new Point(18, 85);
            txtDepositAmount.Name = "txtDepositAmount";
            txtDepositAmount.Size = new Size(362, 32);
            txtDepositAmount.TabIndex = 25;
            // 
            // btnDeposit
            // 
            btnDeposit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDeposit.BackColor = Color.FromArgb(235, 96, 80);
            btnDeposit.FlatAppearance.BorderSize = 0;
            btnDeposit.FlatStyle = FlatStyle.Flat;
            btnDeposit.ForeColor = Color.White;
            btnDeposit.Location = new Point(18, 131);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(362, 42);
            btnDeposit.TabIndex = 26;
            btnDeposit.Text = "Nạp quỹ";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // pnlBalance
            // 
            pnlBalance.BackColor = Color.FromArgb(255, 252, 250);
            pnlBalance.Controls.Add(lblBalanceTitle);
            pnlBalance.Controls.Add(lblBalance);
            pnlBalance.Dock = DockStyle.Fill;
            pnlBalance.Location = new Point(517, 3);
            pnlBalance.Name = "pnlBalance";
            pnlBalance.Padding = new Padding(5);
            pnlBalance.Size = new Size(415, 158);
            pnlBalance.TabIndex = 19;
            // 
            // lblBalanceTitle
            // 
            lblBalanceTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBalanceTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblBalanceTitle.Location = new Point(18, 8);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(360, 32);
            lblBalanceTitle.TabIndex = 19;
            lblBalanceTitle.Text = "Số dư quỹ thư viện";
            lblBalanceTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBalance
            // 
            lblBalance.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblBalance.ForeColor = Color.FromArgb(45, 120, 75);
            lblBalance.Location = new Point(18, 42);
            lblBalance.Margin = new Padding(5);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(360, 60);
            lblBalance.TabIndex = 20;
            lblBalance.Text = "50.000 đ";
            lblBalance.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPersonalInfo
            // 
            pnlPersonalInfo.BackColor = Color.FromArgb(255, 252, 250);
            pnlPersonalInfo.Controls.Add(dateTimePicker1);
            pnlPersonalInfo.Controls.Add(btnRefresh);
            pnlPersonalInfo.Controls.Add(label2);
            pnlPersonalInfo.Controls.Add(textBox1);
            pnlPersonalInfo.Controls.Add(label1);
            pnlPersonalInfo.Controls.Add(lblPersonalTitle);
            pnlPersonalInfo.Controls.Add(txtReaderIDLabel);
            pnlPersonalInfo.Controls.Add(txtReaderID);
            pnlPersonalInfo.Controls.Add(txtFullNameLabel);
            pnlPersonalInfo.Controls.Add(txtFullName);
            pnlPersonalInfo.Controls.Add(txtPhoneLabel);
            pnlPersonalInfo.Controls.Add(txtPhone);
            pnlPersonalInfo.Controls.Add(txtEmailLabel);
            pnlPersonalInfo.Controls.Add(txtEmail);
            pnlPersonalInfo.Controls.Add(txtAddressLabel);
            pnlPersonalInfo.Controls.Add(txtAddress);
            pnlPersonalInfo.Dock = DockStyle.Fill;
            pnlPersonalInfo.Location = new Point(5, 5);
            pnlPersonalInfo.Margin = new Padding(5);
            pnlPersonalInfo.Name = "pnlPersonalInfo";
            tlpProfile.SetRowSpan(pnlPersonalInfo, 2);
            pnlPersonalInfo.Size = new Size(504, 448);
            pnlPersonalInfo.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(256, 135);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(230, 30);
            dateTimePicker1.TabIndex = 30;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(235, 96, 80);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(3, 295);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(483, 41);
            btnRefresh.TabIndex = 29;
            btnRefresh.Text = "Lưu thông tin";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(73, 52, 45);
            label2.Location = new Point(261, 106);
            label2.Name = "label2";
            label2.Size = new Size(98, 24);
            label2.TabIndex = 20;
            label2.Text = "Ngày sinh";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.FromArgb(73, 52, 45);
            textBox1.Location = new Point(261, 71);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(240, 32);
            textBox1.TabIndex = 19;
            textBox1.Text = "Chưa cập nhật";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(73, 52, 45);
            label1.Location = new Point(261, 44);
            label1.Name = "label1";
            label1.Size = new Size(81, 24);
            label1.TabIndex = 18;
            label1.Text = "Giới tính";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPersonalTitle
            // 
            lblPersonalTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPersonalTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblPersonalTitle.Location = new Point(3, 6);
            lblPersonalTitle.Name = "lblPersonalTitle";
            lblPersonalTitle.Size = new Size(405, 38);
            lblPersonalTitle.TabIndex = 8;
            lblPersonalTitle.Text = "Thông tin độc giả";
            lblPersonalTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtReaderIDLabel
            // 
            txtReaderIDLabel.Font = new Font("Segoe UI", 10F);
            txtReaderIDLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtReaderIDLabel.Location = new Point(3, 44);
            txtReaderIDLabel.Name = "txtReaderIDLabel";
            txtReaderIDLabel.Size = new Size(111, 24);
            txtReaderIDLabel.TabIndex = 8;
            txtReaderIDLabel.Text = "Mã độc giả";
            txtReaderIDLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtReaderID
            // 
            txtReaderID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtReaderID.BackColor = Color.White;
            txtReaderID.BorderStyle = BorderStyle.FixedSingle;
            txtReaderID.Font = new Font("Segoe UI", 11F);
            txtReaderID.ForeColor = Color.FromArgb(73, 52, 45);
            txtReaderID.Location = new Point(3, 71);
            txtReaderID.Name = "txtReaderID";
            txtReaderID.ReadOnly = true;
            txtReaderID.Size = new Size(252, 32);
            txtReaderID.TabIndex = 9;
            txtReaderID.Text = "DG001";
            // 
            // txtFullNameLabel
            // 
            txtFullNameLabel.Font = new Font("Segoe UI", 10F);
            txtFullNameLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtFullNameLabel.Location = new Point(3, 106);
            txtFullNameLabel.Name = "txtFullNameLabel";
            txtFullNameLabel.Size = new Size(475, 24);
            txtFullNameLabel.TabIndex = 10;
            txtFullNameLabel.Text = "Họ và tên";
            txtFullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFullName
            // 
            txtFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFullName.BackColor = Color.White;
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 11F);
            txtFullName.ForeColor = Color.FromArgb(73, 52, 45);
            txtFullName.Location = new Point(2, 133);
            txtFullName.Name = "txtFullName";
            txtFullName.ReadOnly = true;
            txtFullName.Size = new Size(253, 32);
            txtFullName.TabIndex = 11;
            txtFullName.Text = "Nguyễn Văn An";
            // 
            // txtPhoneLabel
            // 
            txtPhoneLabel.Font = new Font("Segoe UI", 10F);
            txtPhoneLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtPhoneLabel.Location = new Point(3, 168);
            txtPhoneLabel.Name = "txtPhoneLabel";
            txtPhoneLabel.Size = new Size(239, 24);
            txtPhoneLabel.TabIndex = 12;
            txtPhoneLabel.Text = "Số điện thoại";
            txtPhoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.BackColor = Color.White;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 11F);
            txtPhone.ForeColor = Color.FromArgb(73, 52, 45);
            txtPhone.Location = new Point(2, 195);
            txtPhone.Name = "txtPhone";
            txtPhone.ReadOnly = true;
            txtPhone.Size = new Size(253, 32);
            txtPhone.TabIndex = 13;
            txtPhone.Text = "Chưa cập nhật";
            // 
            // txtEmailLabel
            // 
            txtEmailLabel.Font = new Font("Segoe UI", 10F);
            txtEmailLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmailLabel.Location = new Point(261, 168);
            txtEmailLabel.Name = "txtEmailLabel";
            txtEmailLabel.Size = new Size(81, 24);
            txtEmailLabel.TabIndex = 14;
            txtEmailLabel.Text = "Email";
            txtEmailLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmail.Location = new Point(256, 195);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(230, 32);
            txtEmail.TabIndex = 15;
            txtEmail.Text = "Chưa cập nhật";
            // 
            // txtAddressLabel
            // 
            txtAddressLabel.Font = new Font("Segoe UI", 10F);
            txtAddressLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddressLabel.Location = new Point(11, 230);
            txtAddressLabel.Name = "txtAddressLabel";
            txtAddressLabel.Size = new Size(475, 24);
            txtAddressLabel.TabIndex = 16;
            txtAddressLabel.Text = "Địa chỉ";
            txtAddressLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.BackColor = Color.White;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 11F);
            txtAddress.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddress.Location = new Point(3, 257);
            txtAddress.Name = "txtAddress";
            txtAddress.ReadOnly = true;
            txtAddress.Size = new Size(483, 32);
            txtAddress.TabIndex = 17;
            txtAddress.Text = "Chưa cập nhật";
            // 
            // pnlChangePassword
            // 
            pnlChangePassword.Controls.Add(btnCancelPassword);
            pnlChangePassword.Controls.Add(txtConfirmPassword);
            pnlChangePassword.Controls.Add(label6);
            pnlChangePassword.Controls.Add(txtNewPassword);
            pnlChangePassword.Controls.Add(label5);
            pnlChangePassword.Controls.Add(label4);
            pnlChangePassword.Controls.Add(btnSavePassword);
            pnlChangePassword.Controls.Add(label3);
            pnlChangePassword.Controls.Add(txtOldPassword);
            pnlChangePassword.Dock = DockStyle.Fill;
            pnlChangePassword.Location = new Point(0, 0);
            pnlChangePassword.Name = "pnlChangePassword";
            pnlChangePassword.Size = new Size(972, 653);
            pnlChangePassword.TabIndex = 24;
            // 
            // btnCancelPassword
            // 
            btnCancelPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCancelPassword.BackColor = Color.FromArgb(235, 96, 80);
            btnCancelPassword.FlatAppearance.BorderSize = 0;
            btnCancelPassword.FlatStyle = FlatStyle.Flat;
            btnCancelPassword.ForeColor = Color.White;
            btnCancelPassword.Location = new Point(412, 347);
            btnCancelPassword.Name = "btnCancelPassword";
            btnCancelPassword.Size = new Size(388, 42);
            btnCancelPassword.TabIndex = 35;
            btnCancelPassword.Text = "Quay lại";
            btnCancelPassword.UseVisualStyleBackColor = false;
            btnCancelPassword.Click += btnCancelPassword_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmPassword.BackColor = Color.White;
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 11F);
            txtConfirmPassword.ForeColor = Color.FromArgb(73, 52, 45);
            txtConfirmPassword.Location = new Point(31, 244);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(769, 32);
            txtConfirmPassword.TabIndex = 34;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.FromArgb(73, 52, 45);
            label6.Location = new Point(31, 217);
            label6.Name = "label6";
            label6.Size = new Size(163, 24);
            label6.TabIndex = 33;
            label6.Text = "Xác nhận mật khẩu";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNewPassword.BackColor = Color.White;
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Font = new Font("Segoe UI", 11F);
            txtNewPassword.ForeColor = Color.FromArgb(73, 52, 45);
            txtNewPassword.Location = new Point(31, 174);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(769, 32);
            txtNewPassword.TabIndex = 32;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(73, 52, 45);
            label5.Location = new Point(31, 147);
            label5.Name = "label5";
            label5.Size = new Size(146, 24);
            label5.TabIndex = 31;
            label5.Text = "Mật khẩu mới";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(235, 96, 80);
            label4.Location = new Point(14, 18);
            label4.Name = "label4";
            label4.Size = new Size(896, 38);
            label4.TabIndex = 30;
            label4.Text = "Đổi mật khẩu";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSavePassword
            // 
            btnSavePassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSavePassword.BackColor = Color.FromArgb(235, 96, 80);
            btnSavePassword.FlatAppearance.BorderSize = 0;
            btnSavePassword.FlatStyle = FlatStyle.Flat;
            btnSavePassword.ForeColor = Color.White;
            btnSavePassword.Location = new Point(20, 347);
            btnSavePassword.Name = "btnSavePassword";
            btnSavePassword.Size = new Size(386, 42);
            btnSavePassword.TabIndex = 29;
            btnSavePassword.Text = "Lưu mật khẩu";
            btnSavePassword.UseVisualStyleBackColor = false;
            btnSavePassword.Click += btnSavePassword_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(73, 52, 45);
            label3.Location = new Point(23, 73);
            label3.Name = "label3";
            label3.Size = new Size(146, 24);
            label3.TabIndex = 11;
            label3.Text = "Mật khẩu hiện tại";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtOldPassword
            // 
            txtOldPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOldPassword.BackColor = Color.White;
            txtOldPassword.BorderStyle = BorderStyle.FixedSingle;
            txtOldPassword.Font = new Font("Segoe UI", 11F);
            txtOldPassword.ForeColor = Color.FromArgb(73, 52, 45);
            txtOldPassword.Location = new Point(31, 103);
            txtOldPassword.Name = "txtOldPassword";
            txtOldPassword.Size = new Size(769, 32);
            txtOldPassword.TabIndex = 10;
            // 
            // UCReaderProfile
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            BackColor = Color.FromArgb(255, 245, 238);
            Controls.Add(pnlChangePassword);
            Controls.Add(tlpProfile);
            Controls.Add(lblTitle);
            Controls.Add(lblDemo);
            Controls.Add(pnlProfileCard);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(73, 52, 45);
            Name = "UCReaderProfile";
            Size = new Size(972, 653);
            pnlProfileCard.ResumeLayout(false);
            tlpProfile.ResumeLayout(false);
            pnlDeposit.ResumeLayout(false);
            pnlDeposit.PerformLayout();
            pnlBalance.ResumeLayout(false);
            pnlPersonalInfo.ResumeLayout(false);
            pnlPersonalInfo.PerformLayout();
            pnlChangePassword.ResumeLayout(false);
            pnlChangePassword.PerformLayout();
            ResumeLayout(false);
        }
        #endregion

        private Label lblTitle = null!;
        private Label lblDemo = null!;
        private Panel pnlProfileCard = null!;
        private Label lblProfileName = null!;
        private Label lblProfileStatus = null!;
        private TableLayoutPanel tlpProfile;
        private Panel pnlPersonalInfo;
        private Label lblPersonalTitle;
        private Label txtReaderIDLabel;
        private TextBox txtReaderID;
        private Label txtFullNameLabel;
        private TextBox txtFullName;
        private Label txtPhoneLabel;
        private TextBox txtPhone;
        private Label txtEmailLabel;
        private TextBox txtEmail;
        private Label txtAddressLabel;
        private TextBox txtAddress;
        private Panel pnlDeposit;
        private Label lblDepositTitle;
        private Label lblDepositAmount;
        private TextBox txtDepositAmount;
        private Button btnDeposit;
        private Panel pnlBalance;
        private Label lblBalanceTitle;
        private Label lblBalance;
        private TextBox textBox1;
        private Label label1;
        private Button button2;
        private Button btnRefresh;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private Button btnChangePassword;
        private Panel pnlChangePassword;
        private Label label4;
        private Button button1;
        private Label label3;
        private TextBox textBox2;
        private Button button3;
        private TextBox textBox4;
        private Label label6;
        private TextBox txtNewPassword;
        private Label label5;
        private Button btnCancelPassword;
        private TextBox txtConfirmPassword;
        private Button btnSavePassword;
        private TextBox txtOldPassword;
    }
}

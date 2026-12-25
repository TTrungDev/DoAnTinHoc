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
            pnlPersonalInfo = new Panel();
            tlpPersonal = new TableLayoutPanel();
            lblPersonalTitle = new Label();
            txtReaderIDLabel = new Label();
            txtReaderID = new TextBox();
            txtGenderLabel = new Label();
            txtGender = new TextBox();
            txtFullNameLabel = new Label();
            txtFullName = new TextBox();
            txtBirthDateLabel = new Label();
            txtBirthDate = new TextBox();
            txtPhoneLabel = new Label();
            txtPhone = new TextBox();
            txtEmailLabel = new Label();
            txtEmail = new TextBox();
            txtAddressLabel = new Label();
            txtAddress = new TextBox();
            tlpPersonalActions = new TableLayoutPanel();
            btnChangePassword = new Button();
            btnSaveProfile = new Button();
            pnlBalance = new Panel();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            pnlDeposit = new Panel();
            tlpDeposit = new TableLayoutPanel();
            lblDepositTitle = new Label();
            lblDepositAmount = new Label();
            txtDepositAmount = new TextBox();
            btnDeposit = new Button();
            pnlProfileCard.SuspendLayout();
            tlpProfile.SuspendLayout();
            pnlPersonalInfo.SuspendLayout();
            tlpPersonal.SuspendLayout();
            tlpPersonalActions.SuspendLayout();
            pnlBalance.SuspendLayout();
            pnlDeposit.SuspendLayout();
            tlpDeposit.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(228, 96, 90);
            lblTitle.Location = new Point(14, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(944, 48);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Thông tin cá nhân";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDemo
            // 
            lblDemo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.Location = new Point(16, 60);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(942, 28);
            lblDemo.TabIndex = 2;
            lblDemo.Text = "Thông tin độc giả và quỹ thư viện";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlProfileCard
            // 
            pnlProfileCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlProfileCard.BackColor = Color.FromArgb(255, 252, 250);
            pnlProfileCard.Controls.Add(lblProfileName);
            pnlProfileCard.Controls.Add(lblProfileStatus);
            pnlProfileCard.Location = new Point(14, 96);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Size = new Size(944, 94);
            pnlProfileCard.TabIndex = 1;
            // 
            // lblProfileName
            // 
            lblProfileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProfileName.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblProfileName.ForeColor = Color.FromArgb(228, 96, 90);
            lblProfileName.Location = new Point(12, 8);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.Size = new Size(920, 42);
            lblProfileName.TabIndex = 0;
            lblProfileName.Text = "Nguyễn Văn An (mẫu)";
            lblProfileName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblProfileStatus
            // 
            lblProfileStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProfileStatus.Font = new Font("Segoe UI", 10F);
            lblProfileStatus.ForeColor = Color.FromArgb(111, 100, 95);
            lblProfileStatus.Location = new Point(12, 55);
            lblProfileStatus.Name = "lblProfileStatus";
            lblProfileStatus.Size = new Size(920, 30);
            lblProfileStatus.TabIndex = 1;
            lblProfileStatus.Text = "Mã độc giả: DG001 | Trạng thái: Hoạt động";
            lblProfileStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpProfile
            // 
            tlpProfile.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpProfile.ColumnCount = 2;
            tlpProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpProfile.Controls.Add(pnlPersonalInfo, 0, 0);
            tlpProfile.Controls.Add(pnlBalance, 1, 0);
            tlpProfile.Controls.Add(pnlDeposit, 1, 1);
            tlpProfile.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpProfile.Location = new Point(10, 196);
            tlpProfile.Margin = new Padding(0);
            tlpProfile.Name = "tlpProfile";
            tlpProfile.RowCount = 2;
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            tlpProfile.Size = new Size(952, 447);
            tlpProfile.TabIndex = 0;
            // 
            // pnlPersonalInfo
            // 
            pnlPersonalInfo.BackColor = Color.FromArgb(255, 252, 250);
            pnlPersonalInfo.Controls.Add(tlpPersonal);
            pnlPersonalInfo.Dock = DockStyle.Fill;
            pnlPersonalInfo.Location = new Point(4, 4);
            pnlPersonalInfo.Margin = new Padding(4);
            pnlPersonalInfo.Name = "pnlPersonalInfo";
            pnlPersonalInfo.Padding = new Padding(12);
            tlpProfile.SetRowSpan(pnlPersonalInfo, 2);
            pnlPersonalInfo.Size = new Size(515, 439);
            pnlPersonalInfo.TabIndex = 0;
            // 
            // tlpPersonal
            // 
            tlpPersonal.ColumnCount = 2;
            tlpPersonal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpPersonal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpPersonal.Controls.Add(lblPersonalTitle, 0, 0);
            tlpPersonal.Controls.Add(txtReaderIDLabel, 0, 1);
            tlpPersonal.Controls.Add(txtReaderID, 0, 2);
            tlpPersonal.Controls.Add(txtGenderLabel, 1, 1);
            tlpPersonal.Controls.Add(txtGender, 1, 2);
            tlpPersonal.Controls.Add(txtFullNameLabel, 0, 3);
            tlpPersonal.Controls.Add(txtFullName, 0, 4);
            tlpPersonal.Controls.Add(txtBirthDateLabel, 1, 3);
            tlpPersonal.Controls.Add(txtBirthDate, 1, 4);
            tlpPersonal.Controls.Add(txtPhoneLabel, 0, 5);
            tlpPersonal.Controls.Add(txtPhone, 0, 6);
            tlpPersonal.Controls.Add(txtEmailLabel, 1, 5);
            tlpPersonal.Controls.Add(txtEmail, 1, 6);
            tlpPersonal.Controls.Add(txtAddressLabel, 0, 7);
            tlpPersonal.Controls.Add(txtAddress, 0, 8);
            tlpPersonal.Controls.Add(tlpPersonalActions, 0, 9);
            tlpPersonal.Dock = DockStyle.Fill;
            tlpPersonal.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpPersonal.Location = new Point(12, 12);
            tlpPersonal.Margin = new Padding(0);
            tlpPersonal.Name = "tlpPersonal";
            tlpPersonal.RowCount = 11;
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpPersonal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPersonal.Size = new Size(491, 415);
            tlpPersonal.TabIndex = 0;
            // 
            // lblPersonalTitle
            // 
            tlpPersonal.SetColumnSpan(lblPersonalTitle, 2);
            lblPersonalTitle.Dock = DockStyle.Fill;
            lblPersonalTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPersonalTitle.ForeColor = Color.FromArgb(58, 46, 43);
            lblPersonalTitle.Location = new Point(3, 0);
            lblPersonalTitle.Margin = new Padding(3, 0, 3, 5);
            lblPersonalTitle.Name = "lblPersonalTitle";
            lblPersonalTitle.Size = new Size(485, 37);
            lblPersonalTitle.TabIndex = 0;
            lblPersonalTitle.Text = "Thông tin độc giả";
            lblPersonalTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtReaderIDLabel
            // 
            txtReaderIDLabel.Dock = DockStyle.Fill;
            txtReaderIDLabel.Font = new Font("Segoe UI", 10F);
            txtReaderIDLabel.ForeColor = Color.FromArgb(58, 46, 43);
            txtReaderIDLabel.Location = new Point(3, 42);
            txtReaderIDLabel.Name = "txtReaderIDLabel";
            txtReaderIDLabel.Size = new Size(239, 26);
            txtReaderIDLabel.TabIndex = 1;
            txtReaderIDLabel.Text = "Mã độc giả";
            txtReaderIDLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtReaderID
            // 
            txtReaderID.BackColor = Color.White;
            txtReaderID.BorderStyle = BorderStyle.FixedSingle;
            txtReaderID.Dock = DockStyle.Fill;
            txtReaderID.Font = new Font("Segoe UI", 10F);
            txtReaderID.ForeColor = Color.FromArgb(58, 46, 43);
            txtReaderID.Location = new Point(3, 68);
            txtReaderID.Margin = new Padding(3, 0, 3, 3);
            txtReaderID.MaxLength = 10;
            txtReaderID.Name = "txtReaderID";
            txtReaderID.ReadOnly = true;
            txtReaderID.Size = new Size(239, 30);
            txtReaderID.TabIndex = 2;
            txtReaderID.Text = "DG001";
            // 
            // txtGenderLabel
            // 
            txtGenderLabel.Dock = DockStyle.Fill;
            txtGenderLabel.Font = new Font("Segoe UI", 10F);
            txtGenderLabel.ForeColor = Color.FromArgb(58, 46, 43);
            txtGenderLabel.Location = new Point(248, 42);
            txtGenderLabel.Name = "txtGenderLabel";
            txtGenderLabel.Size = new Size(240, 26);
            txtGenderLabel.TabIndex = 3;
            txtGenderLabel.Text = "Giới tính";
            txtGenderLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtGender
            // 
            txtGender.BackColor = Color.White;
            txtGender.BorderStyle = BorderStyle.FixedSingle;
            txtGender.Dock = DockStyle.Fill;
            txtGender.Font = new Font("Segoe UI", 10F);
            txtGender.ForeColor = Color.FromArgb(58, 46, 43);
            txtGender.Location = new Point(248, 68);
            txtGender.Margin = new Padding(3, 0, 3, 3);
            txtGender.MaxLength = 10;
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(240, 30);
            txtGender.TabIndex = 4;
            txtGender.Text = "Chưa cập nhật";
            txtGender.TextChanged += Profile_TextChanged;
            // 
            // txtFullNameLabel
            // 
            txtFullNameLabel.Dock = DockStyle.Fill;
            txtFullNameLabel.Font = new Font("Segoe UI", 10F);
            txtFullNameLabel.ForeColor = Color.FromArgb(58, 46, 43);
            txtFullNameLabel.Location = new Point(3, 104);
            txtFullNameLabel.Name = "txtFullNameLabel";
            txtFullNameLabel.Size = new Size(239, 26);
            txtFullNameLabel.TabIndex = 5;
            txtFullNameLabel.Text = "Họ và tên";
            txtFullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.White;
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.ForeColor = Color.FromArgb(58, 46, 43);
            txtFullName.Location = new Point(3, 130);
            txtFullName.Margin = new Padding(3, 0, 3, 3);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(239, 30);
            txtFullName.TabIndex = 6;
            txtFullName.Text = "Nguyễn Văn An";
            txtFullName.TextChanged += Profile_TextChanged;
            // 
            // txtBirthDateLabel
            // 
            txtBirthDateLabel.Dock = DockStyle.Fill;
            txtBirthDateLabel.Font = new Font("Segoe UI", 10F);
            txtBirthDateLabel.ForeColor = Color.FromArgb(58, 46, 43);
            txtBirthDateLabel.Location = new Point(248, 104);
            txtBirthDateLabel.Name = "txtBirthDateLabel";
            txtBirthDateLabel.Size = new Size(240, 26);
            txtBirthDateLabel.TabIndex = 7;
            txtBirthDateLabel.Text = "Ngày sinh";
            txtBirthDateLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtBirthDate
            // 
            txtBirthDate.BackColor = Color.White;
            txtBirthDate.BorderStyle = BorderStyle.FixedSingle;
            txtBirthDate.Dock = DockStyle.Fill;
            txtBirthDate.Font = new Font("Segoe UI", 10F);
            txtBirthDate.ForeColor = Color.FromArgb(58, 46, 43);
            txtBirthDate.Location = new Point(248, 130);
            txtBirthDate.Margin = new Padding(3, 0, 3, 3);
            txtBirthDate.MaxLength = 10;
            txtBirthDate.Name = "txtBirthDate";
            txtBirthDate.Size = new Size(240, 30);
            txtBirthDate.TabIndex = 8;
            txtBirthDate.Text = "15/12/2026";
            txtBirthDate.TextChanged += Profile_TextChanged;
            // 
            // txtPhoneLabel
            // 
            txtPhoneLabel.Dock = DockStyle.Fill;
            txtPhoneLabel.Font = new Font("Segoe UI", 10F);
            txtPhoneLabel.ForeColor = Color.FromArgb(58, 46, 43);
            txtPhoneLabel.Location = new Point(3, 166);
            txtPhoneLabel.Name = "txtPhoneLabel";
            txtPhoneLabel.Size = new Size(239, 26);
            txtPhoneLabel.TabIndex = 9;
            txtPhoneLabel.Text = "Số điện thoại";
            txtPhoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.White;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.ForeColor = Color.FromArgb(58, 46, 43);
            txtPhone.Location = new Point(3, 192);
            txtPhone.Margin = new Padding(3, 0, 3, 3);
            txtPhone.MaxLength = 15;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(239, 30);
            txtPhone.TabIndex = 10;
            txtPhone.Text = "Chưa cập nhật";
            txtPhone.TextChanged += Profile_TextChanged;
            // 
            // txtEmailLabel
            // 
            txtEmailLabel.Dock = DockStyle.Fill;
            txtEmailLabel.Font = new Font("Segoe UI", 10F);
            txtEmailLabel.ForeColor = Color.FromArgb(58, 46, 43);
            txtEmailLabel.Location = new Point(248, 166);
            txtEmailLabel.Name = "txtEmailLabel";
            txtEmailLabel.Size = new Size(240, 26);
            txtEmailLabel.TabIndex = 11;
            txtEmailLabel.Text = "Email";
            txtEmailLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.ForeColor = Color.FromArgb(58, 46, 43);
            txtEmail.Location = new Point(248, 192);
            txtEmail.Margin = new Padding(3, 0, 3, 3);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(240, 30);
            txtEmail.TabIndex = 12;
            txtEmail.Text = "Chưa cập nhật";
            txtEmail.TextChanged += Profile_TextChanged;
            // 
            // txtAddressLabel
            // 
            tlpPersonal.SetColumnSpan(txtAddressLabel, 2);
            txtAddressLabel.Dock = DockStyle.Fill;
            txtAddressLabel.Font = new Font("Segoe UI", 10F);
            txtAddressLabel.ForeColor = Color.FromArgb(58, 46, 43);
            txtAddressLabel.Location = new Point(3, 228);
            txtAddressLabel.Name = "txtAddressLabel";
            txtAddressLabel.Size = new Size(485, 26);
            txtAddressLabel.TabIndex = 13;
            txtAddressLabel.Text = "Địa chỉ";
            txtAddressLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.White;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            tlpPersonal.SetColumnSpan(txtAddress, 2);
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.ForeColor = Color.FromArgb(58, 46, 43);
            txtAddress.Location = new Point(3, 254);
            txtAddress.Margin = new Padding(3, 0, 3, 3);
            txtAddress.MaxLength = 200;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(485, 30);
            txtAddress.TabIndex = 14;
            txtAddress.Text = "Chưa cập nhật";
            txtAddress.TextChanged += Profile_TextChanged;
            // 
            // tlpPersonalActions
            // 
            tlpPersonalActions.ColumnCount = 2;
            tlpPersonal.SetColumnSpan(tlpPersonalActions, 2);
            tlpPersonalActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPersonalActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0F));
            tlpPersonalActions.Controls.Add(btnChangePassword, 0, 0);
            tlpPersonalActions.Controls.Add(btnSaveProfile, 1, 0);
            tlpPersonalActions.Dock = DockStyle.Fill;
            tlpPersonalActions.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpPersonalActions.Location = new Point(0, 290);
            tlpPersonalActions.Margin = new Padding(0);
            tlpPersonalActions.Name = "tlpPersonalActions";
            tlpPersonalActions.RowCount = 1;
            tlpPersonalActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPersonalActions.Size = new Size(491, 48);
            tlpPersonalActions.TabIndex = 15;
            // 
            // btnChangePassword
            // 
            btnChangePassword.BackColor = Color.FromArgb(228, 96, 90);
            btnChangePassword.Cursor = Cursors.Hand;
            btnChangePassword.Dock = DockStyle.Fill;
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.Location = new Point(3, 3);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(485, 42);
            btnChangePassword.TabIndex = 0;
            btnChangePassword.Text = "Đổi mật khẩu";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.FromArgb(228, 96, 90);
            btnSaveProfile.Cursor = Cursors.Hand;
            btnSaveProfile.Dock = DockStyle.Fill;
            btnSaveProfile.FlatAppearance.BorderSize = 0;
            btnSaveProfile.FlatStyle = FlatStyle.Flat;
            btnSaveProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveProfile.ForeColor = Color.White;
            btnSaveProfile.Location = new Point(494, 3);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(1, 42);
            btnSaveProfile.TabIndex = 1;
            btnSaveProfile.Text = "Lưu thông tin";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Visible = false;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // pnlBalance
            // 
            pnlBalance.BackColor = Color.FromArgb(255, 252, 250);
            pnlBalance.Controls.Add(lblBalanceTitle);
            pnlBalance.Controls.Add(lblBalance);
            pnlBalance.Dock = DockStyle.Fill;
            pnlBalance.Location = new Point(527, 4);
            pnlBalance.Margin = new Padding(4);
            pnlBalance.Name = "pnlBalance";
            pnlBalance.Padding = new Padding(12);
            pnlBalance.Size = new Size(421, 148);
            pnlBalance.TabIndex = 1;
            // 
            // lblBalanceTitle
            // 
            lblBalanceTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBalanceTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBalanceTitle.ForeColor = Color.FromArgb(58, 46, 43);
            lblBalanceTitle.Location = new Point(12, 10);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(380, 35);
            lblBalanceTitle.TabIndex = 0;
            lblBalanceTitle.Text = "Số dư quỹ thư viện";
            lblBalanceTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBalance
            // 
            lblBalance.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBalance.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblBalance.ForeColor = Color.FromArgb(45, 120, 75);
            lblBalance.Location = new Point(12, 53);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(380, 65);
            lblBalance.TabIndex = 1;
            lblBalance.Text = "50.000 đ";
            lblBalance.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlDeposit
            // 
            pnlDeposit.BackColor = Color.FromArgb(255, 252, 250);
            pnlDeposit.Controls.Add(tlpDeposit);
            pnlDeposit.Dock = DockStyle.Fill;
            pnlDeposit.Location = new Point(527, 160);
            pnlDeposit.Margin = new Padding(4);
            pnlDeposit.Name = "pnlDeposit";
            pnlDeposit.Padding = new Padding(12);
            pnlDeposit.Size = new Size(421, 283);
            pnlDeposit.TabIndex = 2;
            // 
            // tlpDeposit
            // 
            tlpDeposit.ColumnCount = 2;
            tlpDeposit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.6221657F));
            tlpDeposit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.3778343F));
            tlpDeposit.Controls.Add(lblDepositTitle, 0, 0);
            tlpDeposit.Controls.Add(lblDepositAmount, 0, 1);
            tlpDeposit.Controls.Add(txtDepositAmount, 0, 2);
            tlpDeposit.Controls.Add(btnDeposit, 0, 3);
            tlpDeposit.Dock = DockStyle.Fill;
            tlpDeposit.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpDeposit.Location = new Point(12, 12);
            tlpDeposit.Margin = new Padding(0);
            tlpDeposit.Name = "tlpDeposit";
            tlpDeposit.RowCount = 5;
            tlpDeposit.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDeposit.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpDeposit.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDeposit.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpDeposit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDeposit.Size = new Size(397, 259);
            tlpDeposit.TabIndex = 0;
            // 
            // lblDepositTitle
            // 
            tlpDeposit.SetColumnSpan(lblDepositTitle, 2);
            lblDepositTitle.Dock = DockStyle.Fill;
            lblDepositTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDepositTitle.ForeColor = Color.FromArgb(58, 46, 43);
            lblDepositTitle.Location = new Point(3, 0);
            lblDepositTitle.Name = "lblDepositTitle";
            lblDepositTitle.Size = new Size(391, 38);
            lblDepositTitle.TabIndex = 0;
            lblDepositTitle.Text = "Nạp quỹ";
            lblDepositTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDepositAmount
            // 
            tlpDeposit.SetColumnSpan(lblDepositAmount, 2);
            lblDepositAmount.Dock = DockStyle.Fill;
            lblDepositAmount.Font = new Font("Segoe UI", 10F);
            lblDepositAmount.ForeColor = Color.FromArgb(58, 46, 43);
            lblDepositAmount.Location = new Point(3, 38);
            lblDepositAmount.Name = "lblDepositAmount";
            lblDepositAmount.Size = new Size(391, 26);
            lblDepositAmount.TabIndex = 1;
            lblDepositAmount.Text = "Số tiền (VND)";
            lblDepositAmount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDepositAmount
            // 
            txtDepositAmount.BackColor = Color.White;
            txtDepositAmount.BorderStyle = BorderStyle.FixedSingle;
            tlpDeposit.SetColumnSpan(txtDepositAmount, 2);
            txtDepositAmount.Dock = DockStyle.Fill;
            txtDepositAmount.Font = new Font("Segoe UI", 10F);
            txtDepositAmount.ForeColor = Color.FromArgb(58, 46, 43);
            txtDepositAmount.Location = new Point(3, 64);
            txtDepositAmount.Margin = new Padding(3, 0, 3, 3);
            txtDepositAmount.MaxLength = 12;
            txtDepositAmount.Name = "txtDepositAmount";
            txtDepositAmount.Size = new Size(391, 30);
            txtDepositAmount.TabIndex = 2;
            txtDepositAmount.KeyPress += txtDepositAmount_KeyPress;
            // 
            // btnDeposit
            // 
            btnDeposit.AutoSize = true;
            btnDeposit.BackColor = Color.FromArgb(228, 96, 90);
            tlpDeposit.SetColumnSpan(btnDeposit, 2);
            btnDeposit.Cursor = Cursors.Hand;
            btnDeposit.Dock = DockStyle.Fill;
            btnDeposit.FlatAppearance.BorderSize = 0;
            btnDeposit.FlatStyle = FlatStyle.Flat;
            btnDeposit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeposit.ForeColor = Color.White;
            btnDeposit.Location = new Point(3, 105);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(391, 42);
            btnDeposit.TabIndex = 3;
            btnDeposit.Text = "Nạp quỹ";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // UCReaderProfile
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            BackColor = Color.FromArgb(255, 248, 241);
            Controls.Add(tlpProfile);
            Controls.Add(pnlProfileCard);
            Controls.Add(lblDemo);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(58, 46, 43);
            Name = "UCReaderProfile";
            Size = new Size(972, 653);
            pnlProfileCard.ResumeLayout(false);
            tlpProfile.ResumeLayout(false);
            pnlPersonalInfo.ResumeLayout(false);
            tlpPersonal.ResumeLayout(false);
            tlpPersonal.PerformLayout();
            tlpPersonalActions.ResumeLayout(false);
            pnlBalance.ResumeLayout(false);
            pnlDeposit.ResumeLayout(false);
            tlpDeposit.ResumeLayout(false);
            tlpDeposit.PerformLayout();
            ResumeLayout(false);
        }
        #endregion

        private Label lblTitle = null!;
        private Label lblDemo = null!;
        private Panel pnlProfileCard = null!;
        private Label lblProfileName = null!;
        private Label lblProfileStatus = null!;
        private TableLayoutPanel tlpProfile = null!;
        private Panel pnlPersonalInfo = null!;
        private Panel pnlBalance = null!;
        private Panel pnlDeposit = null!;
        private TableLayoutPanel tlpPersonal = null!;
        private Label lblPersonalTitle = null!;
        private Label txtReaderIDLabel = null!;
        private TextBox txtReaderID = null!;
        private Label txtGenderLabel = null!;
        private TextBox txtGender = null!;
        private Label txtFullNameLabel = null!;
        private TextBox txtFullName = null!;
        private Label txtBirthDateLabel = null!;
        private TextBox txtBirthDate = null!;
        private Label txtPhoneLabel = null!;
        private TextBox txtPhone = null!;
        private Label txtEmailLabel = null!;
        private TextBox txtEmail = null!;
        private Label txtAddressLabel = null!;
        private TextBox txtAddress = null!;
        private TableLayoutPanel tlpPersonalActions = null!;
        private Button btnChangePassword = null!;
        private Button btnSaveProfile = null!;
        private Label lblBalanceTitle = null!;
        private Label lblBalance = null!;
        private TableLayoutPanel tlpDeposit;
        private Label lblDepositTitle;
        private Label lblDepositAmount;
        private TextBox txtDepositAmount;
        private Button btnDeposit;
    }
}

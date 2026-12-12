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
            lblDepositTitle = new Label();
            lblDepositAmount = new Label();
            txtDepositAmount = new TextBox();
            btnDeposit = new Button();
            pnlBalance = new Panel();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            pnlPersonalInfo = new Panel();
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
            pnlProfileCard.SuspendLayout();
            tlpProfile.SuspendLayout();
            pnlDeposit.SuspendLayout();
            pnlBalance.SuspendLayout();
            pnlPersonalInfo.SuspendLayout();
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
            lblDemo.Text = "Thông tin độc giả và quỹ thư viện • Dữ liệu minh họa";
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlProfileCard
            // 
            pnlProfileCard.BackColor = Color.FromArgb(255, 252, 250);
            pnlProfileCard.Controls.Add(lblProfileName);
            pnlProfileCard.Controls.Add(lblProfileStatus);
            pnlProfileCard.Location = new Point(20, 110);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Size = new Size(930, 88);
            pnlProfileCard.TabIndex = 3;
            // 
            // lblProfileName
            // 
            lblProfileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProfileName.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblProfileName.ForeColor = Color.FromArgb(235, 96, 80);
            lblProfileName.Location = new Point(20, 10);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.Size = new Size(880, 38);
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
            lblProfileStatus.Size = new Size(880, 30);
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
            tlpProfile.Location = new Point(15, 205);
            tlpProfile.Name = "tlpProfile";
            tlpProfile.RowCount = 2;
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            tlpProfile.Size = new Size(935, 445);
            tlpProfile.TabIndex = 23;
            tlpProfile.Paint += tableLayoutPanel1_Paint;
            // 
            // pnlDeposit
            // 
            pnlDeposit.BackColor = Color.FromArgb(255, 252, 250);
            pnlDeposit.Controls.Add(lblDepositTitle);
            pnlDeposit.Controls.Add(lblDepositAmount);
            pnlDeposit.Controls.Add(txtDepositAmount);
            pnlDeposit.Controls.Add(btnDeposit);
            pnlDeposit.Dock = DockStyle.Fill;
            pnlDeposit.Location = new Point(517, 163);
            pnlDeposit.Name = "pnlDeposit";
            pnlDeposit.Size = new Size(415, 279);
            pnlDeposit.TabIndex = 23;
            // 
            // lblDepositTitle
            // 
            lblDepositTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDepositTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblDepositTitle.Location = new Point(18, 8);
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
            btnDeposit.Size = new Size(348, 42);
            btnDeposit.TabIndex = 26;
            btnDeposit.Text = "Kiểm tra số tiền";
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
            pnlBalance.Size = new Size(415, 154);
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
            pnlPersonalInfo.Size = new Size(504, 435);
            pnlPersonalInfo.TabIndex = 7;
            // 
            // lblPersonalTitle
            // 
            lblPersonalTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPersonalTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblPersonalTitle.Location = new Point(13, 15);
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
            txtReaderIDLabel.Location = new Point(18, 53);
            txtReaderIDLabel.Name = "txtReaderIDLabel";
            txtReaderIDLabel.Size = new Size(475, 24);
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
            txtReaderID.Location = new Point(18, 80);
            txtReaderID.Name = "txtReaderID";
            txtReaderID.ReadOnly = true;
            txtReaderID.Size = new Size(483, 32);
            txtReaderID.TabIndex = 9;
            txtReaderID.Text = "DG001";
            // 
            // txtFullNameLabel
            // 
            txtFullNameLabel.Font = new Font("Segoe UI", 10F);
            txtFullNameLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtFullNameLabel.Location = new Point(18, 121);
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
            txtFullName.Location = new Point(18, 148);
            txtFullName.Name = "txtFullName";
            txtFullName.ReadOnly = true;
            txtFullName.Size = new Size(483, 32);
            txtFullName.TabIndex = 11;
            txtFullName.Text = "Nguyễn Văn An";
            // 
            // txtPhoneLabel
            // 
            txtPhoneLabel.Font = new Font("Segoe UI", 10F);
            txtPhoneLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtPhoneLabel.Location = new Point(18, 189);
            txtPhoneLabel.Name = "txtPhoneLabel";
            txtPhoneLabel.Size = new Size(475, 24);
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
            txtPhone.Location = new Point(18, 216);
            txtPhone.Name = "txtPhone";
            txtPhone.ReadOnly = true;
            txtPhone.Size = new Size(483, 32);
            txtPhone.TabIndex = 13;
            txtPhone.Text = "Chưa cập nhật";
            // 
            // txtEmailLabel
            // 
            txtEmailLabel.Font = new Font("Segoe UI", 10F);
            txtEmailLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmailLabel.Location = new Point(18, 257);
            txtEmailLabel.Name = "txtEmailLabel";
            txtEmailLabel.Size = new Size(475, 24);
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
            txtEmail.Location = new Point(18, 284);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(483, 32);
            txtEmail.TabIndex = 15;
            txtEmail.Text = "Chưa cập nhật";
            // 
            // txtAddressLabel
            // 
            txtAddressLabel.Font = new Font("Segoe UI", 10F);
            txtAddressLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddressLabel.Location = new Point(18, 325);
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
            txtAddress.Location = new Point(18, 352);
            txtAddress.Name = "txtAddress";
            txtAddress.ReadOnly = true;
            txtAddress.Size = new Size(483, 32);
            txtAddress.TabIndex = 17;
            txtAddress.Text = "Chưa cập nhật";
            // 
            // UCReaderProfile
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            BackColor = Color.FromArgb(255, 245, 238);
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
    }
}

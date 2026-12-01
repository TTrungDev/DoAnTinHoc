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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblDemo = new Label();
            pnlProfileCard = new Panel();
            lblProfileName = new Label();
            lblProfileStatus = new Label();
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
            pnlBalance = new Panel();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            lblBalanceDemo = new Label();
            pnlDeposit = new Panel();
            lblDepositTitle = new Label();
            lblDepositAmount = new Label();
            txtDepositAmount = new TextBox();
            btnDeposit = new Button();
            lblDepositNote = new Label();
            SuspendLayout();
            pnlProfileCard.SuspendLayout();
            pnlPersonalInfo.SuspendLayout();
            pnlBalance.SuspendLayout();
            pnlDeposit.SuspendLayout();
            // lblTitle
            lblTitle.Location = new Point(20, 18);
            lblTitle.Size = new Size(920, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Thông tin cá nhân";
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 96, 80);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblDemo
            lblDemo.Location = new Point(22, 70);
            lblDemo.Size = new Size(920, 30);
            lblDemo.Name = "lblDemo";
            lblDemo.TabIndex = 2;
            lblDemo.Text = "Thông tin độc giả và quỹ thư viện • Dữ liệu minh họa";
            lblDemo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            // pnlProfileCard
            pnlProfileCard.Location = new Point(20, 110);
            pnlProfileCard.Size = new Size(930, 88);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.TabIndex = 3;
            pnlProfileCard.BackColor = Color.FromArgb(255, 252, 250);
            // lblProfileName
            lblProfileName.Location = new Point(20, 10);
            lblProfileName.Size = new Size(880, 38);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.TabIndex = 4;
            lblProfileName.Text = "Nguyễn Văn An (mẫu)";
            lblProfileName.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblProfileName.ForeColor = Color.FromArgb(235, 96, 80);
            lblProfileName.TextAlign = ContentAlignment.MiddleLeft;
            // lblProfileStatus
            lblProfileStatus.Location = new Point(20, 49);
            lblProfileStatus.Size = new Size(880, 30);
            lblProfileStatus.Name = "lblProfileStatus";
            lblProfileStatus.TabIndex = 5;
            lblProfileStatus.Text = "Mã độc giả: DG001  |  Trạng thái: Hoạt động";
            lblProfileStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblProfileStatus.ForeColor = Color.FromArgb(111, 100, 95);
            lblProfileStatus.TextAlign = ContentAlignment.MiddleLeft;
            // pnlPersonalInfo
            pnlPersonalInfo.Location = new Point(20, 215);
            pnlPersonalInfo.Size = new Size(515, 408);
            pnlPersonalInfo.Name = "pnlPersonalInfo";
            pnlPersonalInfo.TabIndex = 6;
            pnlPersonalInfo.BackColor = Color.FromArgb(255, 252, 250);
            // lblPersonalTitle
            lblPersonalTitle.Location = new Point(18, 10);
            lblPersonalTitle.Size = new Size(480, 38);
            lblPersonalTitle.Name = "lblPersonalTitle";
            lblPersonalTitle.TabIndex = 7;
            lblPersonalTitle.Text = "Thông tin độc giả";
            lblPersonalTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPersonalTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblPersonalTitle.TextAlign = ContentAlignment.MiddleLeft;
            // txtReaderIDLabel
            txtReaderIDLabel.Location = new Point(18, 53);
            txtReaderIDLabel.Size = new Size(475, 24);
            txtReaderIDLabel.Name = "txtReaderIDLabel";
            txtReaderIDLabel.TabIndex = 8;
            txtReaderIDLabel.Text = "Mã độc giả";
            txtReaderIDLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtReaderIDLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtReaderIDLabel.TextAlign = ContentAlignment.MiddleLeft;
            // txtReaderID
            txtReaderID.Location = new Point(18, 80);
            txtReaderID.Size = new Size(475, 29);
            txtReaderID.Name = "txtReaderID";
            txtReaderID.TabIndex = 9;
            txtReaderID.Text = "DG001";
            txtReaderID.ReadOnly = true;
            txtReaderID.BackColor = Color.White;
            txtReaderID.ForeColor = Color.FromArgb(73, 52, 45);
            txtReaderID.BorderStyle = BorderStyle.FixedSingle;
            txtReaderID.Font = new Font("Segoe UI", 11F);
            // txtFullNameLabel
            txtFullNameLabel.Location = new Point(18, 121);
            txtFullNameLabel.Size = new Size(475, 24);
            txtFullNameLabel.Name = "txtFullNameLabel";
            txtFullNameLabel.TabIndex = 10;
            txtFullNameLabel.Text = "Họ và tên";
            txtFullNameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtFullNameLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtFullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // txtFullName
            txtFullName.Location = new Point(18, 148);
            txtFullName.Size = new Size(475, 29);
            txtFullName.Name = "txtFullName";
            txtFullName.TabIndex = 11;
            txtFullName.Text = "Nguyễn Văn An";
            txtFullName.ReadOnly = true;
            txtFullName.BackColor = Color.White;
            txtFullName.ForeColor = Color.FromArgb(73, 52, 45);
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 11F);
            // txtPhoneLabel
            txtPhoneLabel.Location = new Point(18, 189);
            txtPhoneLabel.Size = new Size(475, 24);
            txtPhoneLabel.Name = "txtPhoneLabel";
            txtPhoneLabel.TabIndex = 12;
            txtPhoneLabel.Text = "Số điện thoại";
            txtPhoneLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtPhoneLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtPhoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // txtPhone
            txtPhone.Location = new Point(18, 216);
            txtPhone.Size = new Size(475, 29);
            txtPhone.Name = "txtPhone";
            txtPhone.TabIndex = 13;
            txtPhone.Text = "Chưa cập nhật";
            txtPhone.ReadOnly = true;
            txtPhone.BackColor = Color.White;
            txtPhone.ForeColor = Color.FromArgb(73, 52, 45);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 11F);
            // txtEmailLabel
            txtEmailLabel.Location = new Point(18, 257);
            txtEmailLabel.Size = new Size(475, 24);
            txtEmailLabel.Name = "txtEmailLabel";
            txtEmailLabel.TabIndex = 14;
            txtEmailLabel.Text = "Email";
            txtEmailLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtEmailLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmailLabel.TextAlign = ContentAlignment.MiddleLeft;
            // txtEmail
            txtEmail.Location = new Point(18, 284);
            txtEmail.Size = new Size(475, 29);
            txtEmail.Name = "txtEmail";
            txtEmail.TabIndex = 15;
            txtEmail.Text = "Chưa cập nhật";
            txtEmail.ReadOnly = true;
            txtEmail.BackColor = Color.White;
            txtEmail.ForeColor = Color.FromArgb(73, 52, 45);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            // txtAddressLabel
            txtAddressLabel.Location = new Point(18, 325);
            txtAddressLabel.Size = new Size(475, 24);
            txtAddressLabel.Name = "txtAddressLabel";
            txtAddressLabel.TabIndex = 16;
            txtAddressLabel.Text = "Địa chỉ";
            txtAddressLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtAddressLabel.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddressLabel.TextAlign = ContentAlignment.MiddleLeft;
            // txtAddress
            txtAddress.Location = new Point(18, 352);
            txtAddress.Size = new Size(475, 29);
            txtAddress.Name = "txtAddress";
            txtAddress.TabIndex = 17;
            txtAddress.Text = "Chưa cập nhật";
            txtAddress.ReadOnly = true;
            txtAddress.BackColor = Color.White;
            txtAddress.ForeColor = Color.FromArgb(73, 52, 45);
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 11F);
            // pnlBalance
            pnlBalance.Location = new Point(550, 215);
            pnlBalance.Size = new Size(400, 145);
            pnlBalance.Name = "pnlBalance";
            pnlBalance.TabIndex = 18;
            pnlBalance.BackColor = Color.FromArgb(255, 252, 250);
            // lblBalanceTitle
            lblBalanceTitle.Location = new Point(18, 8);
            lblBalanceTitle.Size = new Size(360, 32);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.TabIndex = 19;
            lblBalanceTitle.Text = "Số dư quỹ thư viện";
            lblBalanceTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBalanceTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblBalanceTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblBalance
            lblBalance.Location = new Point(18, 42);
            lblBalance.Size = new Size(360, 60);
            lblBalance.Name = "lblBalance";
            lblBalance.TabIndex = 20;
            lblBalance.Text = "50.000 đ";
            lblBalance.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblBalance.ForeColor = Color.FromArgb(45, 120, 75);
            lblBalance.TextAlign = ContentAlignment.MiddleLeft;
            // lblBalanceDemo
            lblBalanceDemo.Location = new Point(18, 105);
            lblBalanceDemo.Size = new Size(360, 28);
            lblBalanceDemo.Name = "lblBalanceDemo";
            lblBalanceDemo.TabIndex = 21;
            lblBalanceDemo.Text = "Số dư minh họa, không phải tiền thật";
            lblBalanceDemo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblBalanceDemo.ForeColor = Color.FromArgb(111, 100, 95);
            lblBalanceDemo.TextAlign = ContentAlignment.MiddleLeft;
            // pnlDeposit
            pnlDeposit.Location = new Point(550, 375);
            pnlDeposit.Size = new Size(400, 248);
            pnlDeposit.Name = "pnlDeposit";
            pnlDeposit.TabIndex = 22;
            pnlDeposit.BackColor = Color.FromArgb(255, 252, 250);
            // lblDepositTitle
            lblDepositTitle.Location = new Point(18, 8);
            lblDepositTitle.Size = new Size(360, 38);
            lblDepositTitle.Name = "lblDepositTitle";
            lblDepositTitle.TabIndex = 23;
            lblDepositTitle.Text = "Nạp quỹ";
            lblDepositTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDepositTitle.ForeColor = Color.FromArgb(73, 52, 45);
            lblDepositTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblDepositAmount
            lblDepositAmount.Location = new Point(18, 55);
            lblDepositAmount.Size = new Size(360, 25);
            lblDepositAmount.Name = "lblDepositAmount";
            lblDepositAmount.TabIndex = 24;
            lblDepositAmount.Text = "Số tiền (VND)";
            lblDepositAmount.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDepositAmount.ForeColor = Color.FromArgb(73, 52, 45);
            lblDepositAmount.TextAlign = ContentAlignment.MiddleLeft;
            // txtDepositAmount
            txtDepositAmount.Location = new Point(18, 85);
            txtDepositAmount.Size = new Size(362, 33);
            txtDepositAmount.Name = "txtDepositAmount";
            txtDepositAmount.TabIndex = 25;
            txtDepositAmount.Text = "";
            txtDepositAmount.ReadOnly = false;
            txtDepositAmount.BackColor = Color.White;
            txtDepositAmount.ForeColor = Color.FromArgb(73, 52, 45);
            txtDepositAmount.BorderStyle = BorderStyle.FixedSingle;
            txtDepositAmount.Font = new Font("Segoe UI", 11F);
            // btnDeposit
            btnDeposit.Location = new Point(18, 130);
            btnDeposit.Size = new Size(362, 43);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.TabIndex = 26;
            btnDeposit.Text = "Kiểm tra số tiền";
            btnDeposit.BackColor = Color.FromArgb(235, 96, 80);
            btnDeposit.ForeColor = Color.White;
            btnDeposit.FlatStyle = FlatStyle.Flat;
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.FlatAppearance.BorderSize = 0;
            // lblDepositNote
            lblDepositNote.Location = new Point(18, 183);
            lblDepositNote.Size = new Size(362, 52);
            lblDepositNote.Name = "lblDepositNote";
            lblDepositNote.TabIndex = 27;
            lblDepositNote.Text = "Chế độ mẫu: chưa kết nối dịch vụ thanh toán hoặc SQL.";
            lblDepositNote.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDepositNote.ForeColor = Color.FromArgb(111, 100, 95);
            lblDepositNote.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDemo);
            this.Controls.Add(pnlProfileCard);
            this.Controls.Add(pnlPersonalInfo);
            this.Controls.Add(pnlBalance);
            this.Controls.Add(pnlDeposit);
            pnlProfileCard.Controls.Add(lblProfileName);
            pnlProfileCard.Controls.Add(lblProfileStatus);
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
            pnlBalance.Controls.Add(lblBalanceTitle);
            pnlBalance.Controls.Add(lblBalance);
            pnlBalance.Controls.Add(lblBalanceDemo);
            pnlDeposit.Controls.Add(lblDepositTitle);
            pnlDeposit.Controls.Add(lblDepositAmount);
            pnlDeposit.Controls.Add(txtDepositAmount);
            pnlDeposit.Controls.Add(btnDeposit);
            pnlDeposit.Controls.Add(lblDepositNote);
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 245, 238);
            ForeColor = Color.FromArgb(73, 52, 45);
            Font = new Font("Segoe UI", 10F);
            Name = "UCReaderProfile";
            Size = new Size(972, 653);
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 630);
            txtDepositAmount.KeyPress += txtDepositAmount_KeyPress;
            btnDeposit.Click += btnDeposit_Click;
            pnlDeposit.ResumeLayout(false);
            pnlBalance.ResumeLayout(false);
            pnlPersonalInfo.ResumeLayout(false);
            pnlProfileCard.ResumeLayout(false);
            pnlProfileCard.PerformLayout();
            pnlPersonalInfo.PerformLayout();
            pnlBalance.PerformLayout();
            pnlDeposit.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblTitle = null!;
        private Label lblDemo = null!;
        private Panel pnlProfileCard = null!;
        private Label lblProfileName = null!;
        private Label lblProfileStatus = null!;
        private Panel pnlPersonalInfo = null!;
        private Label lblPersonalTitle = null!;
        private Label txtReaderIDLabel = null!;
        private TextBox txtReaderID = null!;
        private Label txtFullNameLabel = null!;
        private TextBox txtFullName = null!;
        private Label txtPhoneLabel = null!;
        private TextBox txtPhone = null!;
        private Label txtEmailLabel = null!;
        private TextBox txtEmail = null!;
        private Label txtAddressLabel = null!;
        private TextBox txtAddress = null!;
        private Panel pnlBalance = null!;
        private Label lblBalanceTitle = null!;
        private Label lblBalance = null!;
        private Label lblBalanceDemo = null!;
        private Panel pnlDeposit = null!;
        private Label lblDepositTitle = null!;
        private Label lblDepositAmount = null!;
        private TextBox txtDepositAmount = null!;
        private Button btnDeposit = null!;
        private Label lblDepositNote = null!;
    }
}

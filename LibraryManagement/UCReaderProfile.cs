using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LibraryManagement.DAO;
using LibraryManagement.DTO;

namespace LibraryManagement
{
    public partial class UCReaderProfile : UserControl
    {
        private bool loadingProfile;
        private bool profileLoaded;
        private TableLayoutPanel? passwordPanel;
        private TextBox? oldPassword;
        private TextBox? newPassword;
        private TextBox? confirmPassword;
        private static readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");

        public UCReaderProfile()
        {
            InitializeComponent();
            LoadProfile();
        }

        public void LoadProfile()
        {
            Session? account = UserSession.CurrentAccount;
            if (account == null || account.Role != "Reader")
                return;

            try
            {
                Reader? reader = ReaderDAO.Instance.GetReaderById(account.UserID);
                if (reader != null)
                    LoadReaderProfile(reader);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được thông tin độc giả: " + ex.Message);
            }
        }

        public void LoadReaderProfile(Reader reader)
        {
            loadingProfile = true;
            try
            {
                txtReaderID.Text = reader.ID.ToString();
                txtFullName.Text = reader.FullName;
                txtGender.Text = reader.Gender;
                txtBirthDate.Text = reader.BirthDate?.ToString("dd/MM/yyyy") ?? "";
                txtPhone.Text = reader.PhoneNumber;
                txtEmail.Text = reader.Email;
                txtAddress.Text = reader.Address;
                lblProfileName.Text = reader.FullName;
                lblProfileStatus.Text = "Mã độc giả: " + reader.ID + " | Trạng thái: Hoạt động";
                lblBalance.Text = reader.Balance.ToString("N0", vi) + " đ";
                profileLoaded = true;
                ShowSaveButton(false);
            }
            finally
            {
                loadingProfile = false;
            }
        }

        // Nút lưu chỉ hiện khi chỉnh sửa thông tin cá nhân.
        private void Profile_TextChanged(object? sender, EventArgs e)
        {
            if (profileLoaded && !loadingProfile)
                ShowSaveButton(true);
        }

        private void ShowSaveButton(bool visible)
        {
            tlpPersonalActions.ColumnStyles[0].Width = visible ? 50F : 100F;
            tlpPersonalActions.ColumnStyles[1].Width = visible ? 50F : 0F;
            btnSaveProfile.Visible = visible;
        }

        private void btnSaveProfile_Click(object? sender, EventArgs e)
        {
            Session? account = UserSession.CurrentAccount;
            if (account == null || account.Role != "Reader" || !profileLoaded)
                return;

            string fullName = txtFullName.Text.Trim();
            string gender = txtGender.Text.Trim();
            string birthDate = txtBirthDate.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (fullName == "" || email == "" || !email.Contains("@"))
            {
                MessageBox.Show("Vui lòng nhập họ tên và email hợp lệ!");
                return;
            }

            if (gender != "" && gender != "Nam" && gender != "Nữ")
            {
                MessageBox.Show("Giới tính nhập Nam hoặc Nữ, hoặc để trống.");
                return;
            }

            DateTime date;
            if (birthDate != "" &&
                (!DateTime.TryParseExact(birthDate, "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                    || date > DateTime.Today))
            {
                MessageBox.Show("Ngày sinh không hợp lệ! Nhập theo dd/MM/yyyy.");
                return;
            }

            try
            {
                string query = "EXEC USP_UpdateOwnReaderProfile @accountId , @fullName , @gender , @birthDate , @phoneNumber , @email , @address";
                int result = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
                    query, new object[] { account.ID, fullName, gender, birthDate,
                        txtPhone.Text.Trim(), email, txtAddress.Text.Trim() }));

                if (result > 0)
                {
                    LoadProfile();
                    MessageBox.Show("Lưu thông tin thành công!");
                }
                else
                    MessageBox.Show("Không lưu được thông tin!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được thông tin: " + ex.Message);
            }
        }

        private void txtDepositAmount_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                (e.KeyChar < '0' || e.KeyChar > '9'))
                e.Handled = true;
        }

        private bool GetAmount(out decimal amount)
        {
            if (!decimal.TryParse(txtDepositAmount.Text.Trim(),
                NumberStyles.None, CultureInfo.InvariantCulture, out amount)
                || amount <= 0 || amount > 999999999999m)
            {
                MessageBox.Show("Vui lòng nhập số tiền nguyên dương hợp lệ!");
                txtDepositAmount.Focus();
                return false;
            }
            return true;
        }

        // Kiểm tra tiền, không cộng vào số dư.
        private void btnCheckAmount_Click(object? sender, EventArgs e)
        {
            if (GetAmount(out decimal amount))
                MessageBox.Show("Số tiền hợp lệ: " + amount.ToString("N0", vi) + " đ");
        }

        // Nạp quỹ mô phỏng trong database của đồ án.
        private void btnDeposit_Click(object? sender, EventArgs e)
        {
            Session? account = UserSession.CurrentAccount;
            if (account == null || account.Role != "Reader" || !profileLoaded)
                return;

            if (!GetAmount(out decimal amount))
                return;

            DialogResult result = MessageBox.Show(
                "Bạn có muốn nạp " + amount.ToString("N0", vi) + " đ không?",
                "Xác nhận nạp quỹ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                string query = "EXEC USP_DepositDemo @accountId , @amount";
                decimal balance = Convert.ToDecimal(DataProvider.Instance.ExecuteScalar(
                    query, new object[] { account.ID, amount }));

                lblBalance.Text = balance.ToString("N0", vi) + " đ";
                txtDepositAmount.Clear();
                MessageBox.Show("Nạp quỹ thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không nạp được quỹ: " + ex.Message);
            }
        }

        // Đổi mật khẩu trong cùng UserControl, không mở Form mới.
        private void btnChangePassword_Click(object? sender, EventArgs e)
        {
            Session? account = UserSession.CurrentAccount;
            if (account == null || account.Role != "Reader" || !profileLoaded)
                return;

            if (passwordPanel == null)
                BuildPasswordPanel();

            tlpPersonal.Visible = false;
            passwordPanel!.Visible = true;
            passwordPanel.BringToFront();
            oldPassword!.Focus();
        }

        private void BuildPasswordPanel()
        {
            passwordPanel = new TableLayoutPanel();
            passwordPanel.Name = "tlpPassword";
            passwordPanel.Dock = DockStyle.Fill;
            passwordPanel.ColumnCount = 2;
            passwordPanel.RowCount = 9;
            passwordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            passwordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            float[] heights = { 42, 26, 37, 26, 37, 26, 37, 48 };
            foreach (float height in heights)
                passwordPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            passwordPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label title = new Label();
            title.Text = "Đổi mật khẩu";
            title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            title.Dock = DockStyle.Fill;
            passwordPanel.Controls.Add(title, 0, 0);
            passwordPanel.SetColumnSpan(title, 2);

            oldPassword = AddPasswordField("Mật khẩu cũ", 1);
            newPassword = AddPasswordField("Mật khẩu mới", 3);
            confirmPassword = AddPasswordField("Xác nhận mật khẩu", 5);

            Button save = new Button();
            save.Text = "Lưu mật khẩu";
            StylePasswordButton(save);
            save.Click += btnSavePassword_Click;
            passwordPanel.Controls.Add(save, 0, 7);

            Button cancel = new Button();
            cancel.Text = "Hủy";
            StylePasswordButton(cancel);
            cancel.BackColor = Color.FromArgb(111, 100, 95);
            cancel.Click += btnCancelPassword_Click;
            passwordPanel.Controls.Add(cancel, 1, 7);

            passwordPanel.Visible = false;
            pnlPersonalInfo.Controls.Add(passwordPanel);
        }

        private TextBox AddPasswordField(string name, int row)
        {
            Label label = new Label();
            label.Text = name;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            passwordPanel!.Controls.Add(label, 0, row);
            passwordPanel.SetColumnSpan(label, 2);

            TextBox box = new TextBox();
            box.UseSystemPasswordChar = true;
            box.MaxLength = 64;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Dock = DockStyle.Fill;
            passwordPanel.Controls.Add(box, 0, row + 1);
            passwordPanel.SetColumnSpan(box, 2);
            return box;
        }

        private void StylePasswordButton(Button button)
        {
            button.Dock = DockStyle.Fill;
            button.BackColor = Color.FromArgb(228, 96, 90);
            button.ForeColor = Color.White;
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
        }

        private void btnSavePassword_Click(object? sender, EventArgs e)
        {
            Session? account = UserSession.CurrentAccount;
            if (account == null || account.Role != "Reader")
                return;

            string oldPass = oldPassword!.Text;
            string newPass = newPassword!.Text;
            string confirmPass = confirmPassword!.Text;

            if (oldPass == "" || newPass == "" || confirmPass == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu!");
                return;
            }

            if (newPass.Length < 8 || newPass.Length > 64)
            {
                MessageBox.Show("Mật khẩu mới phải từ 8 đến 64 ký tự!");
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            try
            {
                Account? acc = AccountDAO.Instance.Login(account.Username, oldPass);
                if (acc == null || acc.ID != account.ID)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!");
                    return;
                }

                string query = "SELECT CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CONVERT(VARCHAR(64), @pass )), 2)";
                string hash = Convert.ToString(DataProvider.Instance.ExecuteScalar(
                    query, new object[] { newPass })) ?? "";

                if (hash.Length == 64 &&
                    AccountDAO.Instance.ChangePassword(account.ID, hash))
                {
                    ClosePasswordPanel();
                    MessageBox.Show("Đổi mật khẩu thành công!");
                }
                else
                    MessageBox.Show("Đổi mật khẩu thất bại!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đổi được mật khẩu: " + ex.Message);
            }
        }

        private void btnCancelPassword_Click(object? sender, EventArgs e)
        {
            ClosePasswordPanel();
        }

        private void ClosePasswordPanel()
        {
            oldPassword?.Clear();
            newPassword?.Clear();
            confirmPassword?.Clear();
            if (passwordPanel != null)
                passwordPanel.Visible = false;
            tlpPersonal.Visible = true;
            tlpPersonal.BringToFront();
        }
    }
}

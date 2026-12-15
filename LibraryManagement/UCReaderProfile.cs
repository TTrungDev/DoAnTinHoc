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
        public UCReaderProfile()
        {
            InitializeComponent();
            pnlChangePassword.Visible = false;
            Session? account = UserSession.CurrentAccount;

            if (account != null)
            {
                string query = "SELECT UserID FROM Accounts WHERE AccountID = @id";

                int id = Convert.ToInt32(
                    DataProvider.Instance.ExecuteScalar(
                        query, new object[] { account.ID }));

                Reader? reader = ReaderDAO.Instance.GetReaderById(id);

                if (reader != null)
                {
                    LoadReaderProfile(reader);

                }
            }
        }

        private void txtDepositAmount_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
                e.Handled = true;
        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void LoadReaderProfile(Reader reader)
        {
            txtReaderID.Text = reader.ID.ToString();
            txtFullName.Text = reader.FullName;
            txtAddress.Text = reader.Address;
            txtPhone.Text = reader.PhoneNumber;
            txtEmail.Text = reader.Email;
            lblProfileName.Text = reader.FullName;
            lblProfileStatus.Text = "Mã độc giả: " + reader.ID;
            lblBalance.Text = reader.Balance.ToString("N0") + " đ";
            lblDemo.Text = "Thông tin độc giả và quỹ thư viện";
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtDepositAmount.Text, out amount)
                || amount <= 0 || amount != decimal.Truncate(amount))
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                return;
            }

            Session? account = UserSession.CurrentAccount;

            if (account == null || account.Role != "Reader")
                return;

            if (MessageBox.Show(
                "Bạn có muốn nạp " + amount.ToString("N0") + " đ không?",
                "Xác nhận nạp quỹ",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "UPDATE Users SET Balance = Balance + @amount " +
                               "FROM Users JOIN Accounts " +
                               "ON Users.UserID = Accounts.UserID " +
                               "WHERE Accounts.AccountID = @id " +
                               "AND Accounts.Role = 'Reader'";

                int result = DataProvider.Instance.ExecuteNoQuery(
                    query, new object[] { amount, account.ID });

                if (result > 0)
                {
                    MessageBox.Show("Nạp quỹ thành công!");
                    txtDepositAmount.Clear();
                    int id = Convert.ToInt32(txtReaderID.Text);

                    Reader? reader = ReaderDAO.Instance.GetReaderById(id);

                    if (reader != null)
                    {
                        LoadReaderProfile(reader);
                    }
                }
                else
                {
                    MessageBox.Show("Nạp quỹ thất bại!");
                }

            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            pnlChangePassword.Visible = true;
            pnlChangePassword.BringToFront();
        }
        private void btnSavePassword_Click(object sender, EventArgs e)
        {
            Session? account = UserSession.CurrentAccount;

            if (account == null || account.Role != "Reader")
                return;

            string oldPass = txtOldPassword.Text;
            string newPass = txtNewPassword.Text;
            string confirmPass = txtConfirmPassword.Text;

            if (oldPass == "" || newPass == "" || confirmPass == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            if (newPass.Length < 8 || newPass.Length > 64)
            {
                MessageBox.Show("Mật khẩu phải từ 8 đến 64 ký tự!");
                return;
            }
            if (newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }
            try
            {
                Account? acc = AccountDAO.Instance.Login(
                    account.Username, oldPass);

                if (acc == null || acc.ID != account.ID)
                {
                    MessageBox.Show("Mật khẩu cũ không chính xác!");
                    return;
                }

                string query = "SELECT CONVERT(VARCHAR(64), " +
                    "HASHBYTES('SHA2_256', CONVERT(VARCHAR(64), @pass )), 2)";

                string hash = Convert.ToString(
                    DataProvider.Instance.ExecuteScalar(
                        query, new object[] { newPass })) ?? "";

                if (hash.Length == 64 &&
                    AccountDAO.Instance.ChangePassword(account.ID, hash))
                {
                    MessageBox.Show("Đổi mật khẩu thành công!");

                    txtOldPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();

                    pnlChangePassword.Visible = false;
                }
                else
                {
                    MessageBox.Show("Đổi mật khẩu thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnCancelPassword_Click(object sender, EventArgs e)
        {
            txtOldPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
            pnlChangePassword.Visible = false;
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Session? account = UserSession.CurrentAccount;

            if (account == null)
                return;
            string query = "SELECT UserID FROM Accounts WHERE AccountID = @id";
            int id = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(query, new object[] { account.ID }));
            Reader? reader = ReaderDAO.Instance.GetReaderById(id);
            if (reader != null)
            {
                LoadReaderProfile(reader);
                txtDepositAmount.Clear();
                MessageBox.Show("Làm mới thông tin thành công!");
            }
        }
    }
}

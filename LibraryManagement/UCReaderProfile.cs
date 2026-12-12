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
                || amount <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                return;
            }

            if (MessageBox.Show(
                "Bạn có muốn nạp " + amount.ToString("N0") + " đ không?",
                "Xác nhận nạp quỹ",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                MessageBox.Show("Đã xác nhận số tiền muốn nạp!");
                txtDepositAmount.Clear();
            }
        }
    }
}

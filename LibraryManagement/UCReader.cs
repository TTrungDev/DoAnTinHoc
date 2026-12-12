using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Transactions;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCReader : UserControl
    {
        private readonly string[][] sampleRows = new string[][]
        {
         };
        public UCReader()
        {
            InitializeComponent();
            LoadReaders();
            cboGender.SelectedIndex = 0;
        }
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {

        }
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();

                if (keyword == "")
                {
                    LoadReaders();
                    return;
                }

                dgvReaders.DataSource =
                    ReaderDAO.Instance.SearchReaders(keyword);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadReaders()
        {
            dgvReaders.DataSource = ReaderDAO.Instance.LoadReaderList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            LoadReaders();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtFullName.Text.Trim() == "" ||
                    txtPhone.Text.Trim() == "" ||
                    txtEmail.Text.Trim() == "" ||
                    txtAddress.Text.Trim() == "" ||
                    txtUsername.Text.Trim() == "" ||
                    txtPassword.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }
                string query = "EXEC USP_AddAccount @fullName , @birthDate , @gender , @phoneNumber , @email , @address , @username , @passwordHash , @role";
                using (TransactionScope scope = new TransactionScope())
                {
                    int result = DataProvider.Instance.ExecuteNoQuery(
                        query, new object[]
                        {
                            txtFullName.Text.Trim(),
                            dtpBirthDate.Value.Date,
                            cboGender.Text,
                            txtPhone.Text.Trim(),
                            txtEmail.Text.Trim(),
                            txtAddress.Text.Trim(),
                            txtUsername.Text.Trim(),
                            txtPassword.Text,
                            "Reader"

                        });

                    if (result <= 0)
                    {
                        MessageBox.Show("Thêm độc giả thất bại!");
                        return;
                    }

                    scope.Complete();
                }
                MessageBox.Show("Thêm độc giả thành công!");
                LoadReaders();
                txtFullName.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                txtAddress.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReaders.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn độc giả cần sửa!");
                    return;
                }
               int id = Convert.ToInt32(
                    dgvReaders.CurrentRow.Cells["ID"].Value);

                string query = "UPDATE Users SET FullName = @fullname , " +
                               "PhoneNumber = @phone , Email = @email , " +
                               "Address = @address WHERE UserID = @id";
                int result = DataProvider.Instance.ExecuteNoQuery(
                    query, new object[]
                    {
                txtFullName.Text.Trim(),
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim(),
                txtAddress.Text.Trim(),
                id
                    });
                if (result > 0)
                {
                    MessageBox.Show("Sửa độc giả thành công!");
                    LoadReaders();
                }
                else
                {
                    MessageBox.Show("Sửa độc giả thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvReaders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Reader reader = dgvReaders.Rows[e.RowIndex].DataBoundItem as Reader;

                if (reader == null)
                    return;
                txtFullName.Text = reader.FullName;
                txtPhone.Text = reader.PhoneNumber;
                txtEmail.Text = reader.Email;
                txtAddress.Text = reader.Address;
                if (reader.BirthDate != null)
                    dtpBirthDate.Value = reader.BirthDate.Value;

                cboGender.Text = reader.Gender;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReaders.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn độc giả!");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvReaders.CurrentRow.Cells["ID"].Value);

                // Kiểm tra lịch sử mượn sách
                string query1 = "SELECT * FROM BorrowRecords WHERE UserID = @id";

                DataTable data1 = DataProvider.Instance.ExecuteQuery(
                    query1, new object[] { id });

                if (data1.Rows.Count > 0)
                {
                    MessageBox.Show("Độc giả đã có phiếu mượn sách, không thể xóa!");
                    return;
                }

                // Kiểm tra lịch sử giao dịch
                string query2 = "SELECT * FROM WalletTransactions WHERE UserID = @id";

                DataTable data2 = DataProvider.Instance.ExecuteQuery(
                    query2, new object[] { id });

                if (data2.Rows.Count > 0)
                {
                    MessageBox.Show("Độc giả đã có lịch sử giao dịch, không thể xóa!");
                    return;
                }

                // Xác nhận xóa
                if (MessageBox.Show("Bạn có muốn xóa độc giả này?",
                    "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                // Xóa tài khoản và thông tin độc giả
                string query = "SET XACT_ABORT ON; " +
                               "BEGIN TRANSACTION; " +
                               "IF NOT EXISTS (SELECT 1 FROM Accounts WITH (UPDLOCK, HOLDLOCK) " +
                               "WHERE UserID = @id1 AND Role = 'Reader') " +
                               "THROW 50001, N'Độc giả không hợp lệ!', 1; " +
                               "DELETE FROM Accounts WHERE UserID = @id2 ; " +
                               "DELETE FROM Users WHERE UserID = @id3 ; " +
                               "COMMIT TRANSACTION;";

                DataProvider.Instance.ExecuteNoQuery(
                    query, new object[] { id, id, id });

                MessageBox.Show("Xóa độc giả thành công!");

                LoadReaders();

                txtFullName.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                txtAddress.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

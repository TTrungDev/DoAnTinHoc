using LibraryManagement.DAO;
using LibraryManagement.DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCAdminSettings : UserControl
    {
        public UCAdminSettings()
        {
            InitializeComponent();
            pnlAccounts.Visible = false;
            LoadSettings();
        }
        private void btnResetSettings_Click(object? sender, EventArgs e)
        {
                nudMaxBooks.Value = 5;
            nudBorrowDays.Value = 14;
            nudFinePerDay.Value = 5000;
            nudMaxRenew.Value = 2;
        }
        public void LoadSettings()
        {
            txtLibraryName.Text = SettingDAO.Instance.GetValue("LibraryName");
            txtEmail.Text = SettingDAO.Instance.GetValue("LibraryEmail");
            txtPhone.Text = SettingDAO.Instance.GetValue("LibraryPhone");
            txtAddress.Text = SettingDAO.Instance.GetValue("LibraryAddress");
            nudMaxBooks.Value = SettingDAO.Instance.GetMaxBooksPerReader();
            nudBorrowDays.Value = SettingDAO.Instance.GetMaxBorrowDays();
            nudFinePerDay.Value = SettingDAO.Instance.GetFinePerDay();
            string maxRenew = SettingDAO.Instance.GetValue("MaxRenew");
            if (decimal.TryParse(maxRenew, out decimal value))
                nudMaxRenew.Value = value;
            else
                nudMaxRenew.Value = 2;
            lblDemo.Text = "Thông tin và cài đặt hệ thống";
            if (UserSession.CurrentAccount != null)
            {
                txtUsername.Text = UserSession.CurrentAccount.Username;
            }
        }
        public void LoadAccountInfo()
        {
            dgvAccounts.AutoGenerateColumns = true;
            dgvAccounts.DataSource = AccountDAO.Instance.LoadAccountList();
            dgvAccounts.Columns["PasswordHash"].Visible = false;
        }
        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            try
            {
                bool a = SettingDAO.Instance.UpdateSetting("LibraryName", txtLibraryName.Text);
                bool b = SettingDAO.Instance.UpdateSetting("LibraryEmail", txtEmail.Text);
                bool c = SettingDAO.Instance.UpdateSetting("LibraryPhone", txtPhone.Text);
                bool d = SettingDAO.Instance.UpdateSetting("LibraryAddress", txtAddress.Text);
                bool f = SettingDAO.Instance.UpdateSetting("MaxBooksPerReader", nudMaxBooks.Value.ToString());
                bool g = SettingDAO.Instance.UpdateSetting("MaxBorrowDays", nudBorrowDays.Value.ToString());
                bool h = SettingDAO.Instance.UpdateSetting("FinePerDay", nudFinePerDay.Value.ToString());
                bool k = SettingDAO.Instance.UpdateSetting("MaxRenew", nudMaxRenew.Value.ToString());
                if (a && b && c && d && f && g && h && k)
                {
                    MessageBox.Show("Lưu cài đặt thành công!");
                    LoadSettings();
                }
                else
                {
                    MessageBox.Show("Lưu cài đặt chưa hoàn tất!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Backup Database (*.bak)|*.bak";
            ofd.Title = "Chọn file khôi phục dữ liệu";
            if (ofd.ShowDialog() != DialogResult.OK)
                return;
            if (MessageBox.Show(
                "Dữ liệu hiện tại sẽ được thay thế. Bạn có muốn tiếp tục?",
                "Xác nhận khôi phục",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes
            )
                return;
                string connectionString =
                @"Data Source=(localdb)\MSSQLLocalDB;
                Initial Catalog=master;
                Integrated Security=True;
                TrustServerCertificate=True";

            try
            {
                SqlConnection.ClearAllPools();

                using SqlConnection conn =
                    new SqlConnection(connectionString);

                conn.Open();

                using SqlCommand cmd = conn.CreateCommand();

                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@path", ofd.FileName);

                // Kiểm tra file sao lưu
                cmd.CommandText = "RESTORE HEADERONLY FROM DISK = @path";

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read() ||
                        reader["DatabaseName"].ToString() != "LibraryManagement" ||
                        Convert.ToInt32(reader["BackupType"]) != 1)
                    {
                        throw new Exception("File sao lưu không phù hợp.");
                    }
                }
                cmd.CommandText = "RESTORE VERIFYONLY FROM DISK = @path";
                cmd.ExecuteNonQuery();
               // Sao lưu dữ liệu hiện tại để dự phòng
                string safetyPath = Path.Combine(Path.GetDirectoryName(ofd.FileName)!,
                    $"LibraryManagement_BeforeRestore_{Guid.NewGuid():N}.bak");
                     cmd.Parameters.AddWithValue("@safetyPath", safetyPath);
                     cmd.CommandText = @"
                    BACKUP DATABASE [LibraryManagement]
                    TO DISK = @safetyPath
                    WITH COPY_ONLY, CHECKSUM";
                     cmd.ExecuteNonQuery();
                // Chuyển database sang chế độ một người dùng
                    cmd.CommandText = @"
                    ALTER DATABASE [LibraryManagement]
                    SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
                cmd.ExecuteNonQuery();
                try
                {
                    // Khôi phục database
                    cmd.CommandText = @"
                RESTORE DATABASE [LibraryManagement]
                FROM DISK = @path
                WITH REPLACE, RECOVERY";

                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    // Cho phép nhiều người dùng truy cập lại
                    cmd.CommandText = @"
                ALTER DATABASE [LibraryManagement]
                SET MULTI_USER";

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Khôi phục dữ liệu thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khôi phục: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                Session? account = UserSession.CurrentAccount;

                if (account == null)
                {
                    MessageBox.Show("Bạn chưa đăng nhập!");
                    return;
                }

                if (account.Role != "Admin")
                {
                    MessageBox.Show("Bạn không có quyền Admin!");
                    return;
                }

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

                // Kiểm tra mật khẩu cũ
                Account? acc = AccountDAO.Instance.Login(
                    account.Username, oldPass);

                if (acc == null || acc.ID != account.ID)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!");
                    return;
                }

                // Băm mật khẩu mới
                string query = "SELECT CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CONVERT(VARCHAR(64), @pass )), 2)";

                string hash = Convert.ToString(
                    DataProvider.Instance.ExecuteScalar(
                        query, new object[] { newPass })) ?? "";

                if (hash.Length != 64)
                {
                    MessageBox.Show("Lỗi băm mật khẩu!");
                    return;
                }

                // Cập nhật mật khẩu
                bool result = AccountDAO.Instance.ChangePassword(
                    account.ID, hash);

                if (result == true)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!");

                    txtOldPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();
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

        private void btnManageAccounts_Click(object sender, EventArgs e)
        {
            LoadAccountInfo();
            pnlAccounts.Visible = true;
            pnlAccounts.BringToFront();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnCloseAccounts_Click(object sender, EventArgs e)
        {
            pnlAccounts.Visible = false;
        }

        private void dgvAccounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Account acc = (Account)dgvAccounts.Rows[e.RowIndex].DataBoundItem;
                txtAccountID.Text = acc.ID.ToString();
                txtAccountUsername.Text = acc.Username;
                txtAccountFullName.Text = acc.FullName;
                cboRole.Text = acc.Role;
            }
        }

        private void btnUpdateRole_Click(object sender, EventArgs e)
        {
            Session? account = UserSession.CurrentAccount;
            if (account == null || account.Role != "Admin")
                return;

            if (txtAccountID.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản!");
                return;
            }

            int id = Convert.ToInt32(txtAccountID.Text);
            string role = cboRole.Text;
            Account? acc = dgvAccounts.CurrentRow?.DataBoundItem as Account;
            if (acc == null || acc.ID != id)
                return;

            if (acc.Role == "Admin" || role == "Admin" || id == account.ID)
            {
                MessageBox.Show("Không thể thay đổi quyền Admin!");
                return;
            }

            if (role != "Reader" && role != "Librarian")
            {
                MessageBox.Show("Vui lòng chọn vai trò!");
                return;
            }

            if (AccountDAO.Instance.UpdateRole(id, role))
            {
                MessageBox.Show("Đổi quyền thành công!");
                LoadAccountInfo();
            }
            else
            {
                MessageBox.Show("Đổi quyền thất bại!");
            }
        }

        private void btnRefreshAccounts_Click(object sender, EventArgs e)
        {
            LoadAccountInfo();
            txtAccountID.Clear();
            txtAccountUsername.Clear();
            txtAccountFullName.Clear();
            cboRole.SelectedIndex = -1;
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                Session? account = UserSession.CurrentAccount;

                if (account == null || account.Role != "Admin")
                    return;

                SaveFileDialog save = new SaveFileDialog();

                save.Filter = "Backup SQL (*.bak)|*.bak";
                save.FileName = "LibraryManagement_" +
                                DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    string path = save.FileName;

                    if (System.IO.File.Exists(path))
                    {
                        MessageBox.Show("File đã tồn tại, vui lòng chọn tên khác!");
                        return;
                    }

                    string query = "BACKUP DATABASE LibraryManagement " +
                                   "TO DISK = @path WITH COPY_ONLY, CHECKSUM";

                    DataProvider.Instance.ExecuteNoQuery(
                        query, new object[] { path });

                    MessageBox.Show("Sao lưu thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void pnlAccounts_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}

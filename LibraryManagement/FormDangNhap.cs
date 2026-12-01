using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();

        }

        // 2. Hàm kiểm tra dữ liệu đầu vào (Validation)
        private bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(txtusername.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtusername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtpassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtpassword.Focus();
                return false;
            }

            return true;
        }

        // 3. Hàm xử lý sự kiện nút "Sign In"
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text;
            if(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin đăng nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(AccountDAO.Instance.Login(username,password))
            {
                this.Hide();
                FormAdmin f = new FormAdmin();
                f.ShowDialog();
                txtpassword.Clear();
                this.Show();
            }
            else
            {
                // Đăng nhập thất bại
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtpassword.Focus();
            };
        }
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormDangKy f = new FormDangKy();
            f.Show();
        }

        private void checkMK_CheckedChanged(object sender, EventArgs e)
        {
            if(checkMK.Checked)
            {
                txtpassword.UseSystemPasswordChar = false; // Hiển thị mật khẩu
            }
            else
            {
                txtpassword.UseSystemPasswordChar = true; // Ẩn mật khẩu
            }
        }
    }
}

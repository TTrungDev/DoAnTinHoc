using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormDangKy : Form
    {
        public FormDangKy()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string fullName = txtFullName.Text;
            string phoneNumber = txtPhoneNumber.Text;
            DateTime birthDate = dtpBirthDate.Value;
            string address = txtAddress.Text;
            string gender = rbtnMale.Checked ? "Nam" : "Nữ";
            Reader reader = new Reader(fullName, birthDate, gender, phoneNumber, email, address, 0, DateTime.Now);

            if (AccountDAO.Instance.IsUsernameExists(userName))
            {
                MessageBox.Show("Tên đăng nhập đã có người sử dụng, vui lòng sử dụng tên đăng nhập khác!");
            }
            else
            {
                if (AccountDAO.Instance.Register(reader, userName, password))
                {
                    MessageBox.Show("Đăng ký thành công!");
                }
                else
                {
                    MessageBox.Show("Đăng ký thất bại!");
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

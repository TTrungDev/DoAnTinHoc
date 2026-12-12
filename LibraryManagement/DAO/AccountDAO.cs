using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DAO
{
    //Tài khoản, đăng nhập, đăng ký
    internal class AccountDAO
    {
        private static AccountDAO? instance;

        public static AccountDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new AccountDAO();
                return instance;
            }
            private set { instance = value; }
        }

        private AccountDAO() { }

        //Đăng nhập: trả về tài khoản (kèm FullName) hoặc null nếu sai tên/mật khẩu
        public Account Login(string username, string passwordHash)
        {
            string query = "EXEC USP_Login @username , @passwordHash";
            DataTable resutl = DataProvider.Instance.ExecuteQuery(query, new object[] { username, passwordHash });
            if (resutl.Rows.Count > 0)
            {
                return new Account(resutl.Rows[0]);
            }
            return null;
        }


        //Đăng ký độc giả mới: tạo Users + Accounts (Role = Reader) trong 1 transaction
        public bool Register(Reader reader, string username, string passwordHash)
        {
            string query = "EXEC USP_Register @username , @passwordHash , @fullname , @email , @PhoneNumber , @Adress";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { username, passwordHash, reader.FullName, reader.Email, reader.PhoneNumber, reader.Address,  reader.Gender });
            return result > 0;

        }

        //Lấy toàn bộ tài khoản (JOIN Users để có FullName)
        public List<Account> LoadAccountList()
        {
            List<Account> accounts = new List<Account>();
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetAccounts");
            foreach (DataRow item in data.Rows)
            {
                Account account = new Account(item);
                accounts.Add(account);
            }
            return accounts;    
        }

        //Tạo tài khoản cho 1 User đã có (account.UserID)
        public bool AddAccount(Account account)
        {
            string query = "EXEC USP_AddAccount @userId , @username , @passwordHash , @role";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { account.UserID, account.Username, account.PasswordHash, account.Role });
            return result > 0;

        }

        //Đổi vai trò (Admin, Librarian, Reader)
        public bool UpdateRole(int accountId, string role)
        {
            string query = "EXEC USP_UpdateAccountRole @accountId , @role";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { accountId, role });
            return result > 0;
        }

        //Đổi mật khẩu (nhận vào hash, không nhận mật khẩu gốc)
        public bool ChangePassword(int accountId, string newPasswordHash)
        {
            string query = "EXEC USP_ChangePassword @accountId , @newPasswordHash";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { accountId, newPasswordHash });
            return result > 0;
        }

        //Xóa tài khoản
        public bool DeleteAccount(int accountId)
        {
            string query = "EXEC USP_DeleteAccount @accountId";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { accountId });
            return result > 0;
        }

        //Kiểm tra tên đăng nhập đã tồn tại chưa
        public bool IsUsernameExists(string username)
        {
            string query = "EXEC USP_IsUsernameExists @username";
            DataTable result = DataProvider.Instance.ExecuteQuery(query, new object[] { username });
            return result.Rows.Count > 0;
        }

        public Account GetAccountByUsername(string username)
        {
            string query = "EXEC USP_GetAccountByUsername @username";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { username });
            if (data.Rows.Count > 0)
            {
                return new Account(data.Rows[0]);
            }
            return null;
        }
    }
}

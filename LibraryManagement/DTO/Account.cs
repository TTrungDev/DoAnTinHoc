using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Tài khoản đăng nhập (bảng Accounts). Role: Admin, Librarian, Reader. FullName lấy từ Users khi JOIN</summary>
    public class Account
    {
        private int iD;
        private int userID;
        private string username;
        private string passwordHash;
        private string role;
        private string fullName;

        public int ID
        {
            get { return iD; }
            set { iD = value; }
        }
        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }
        public string Username
        {
            get { return username; }
            set { username = value; }
        }
        public string PasswordHash
        {
            get { return passwordHash; }
            set { passwordHash = value; }
        }
        public string Role
        {
            get { return role; }
            set { role = value; }
        }
        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }



        public Account(int iD, int userID, string username, string passwordHash, string role, string fullName)
        {
            this.ID = iD;
            this.UserID = userID;
            this.Username = username;
            this.PasswordHash = passwordHash;
            this.Role = role;
            this.FullName = fullName;
        }
        public Account() { }

        public Account(DataRow row)
        {
            this.ID = (int)row["AccountID"];
            this.UserID = (int)row["UserID"];
            this.Username = row["Username"].ToString();
            this.PasswordHash = row["PasswordHash"].ToString();
            this.Role = row["Role"].ToString();
            if (row.Table.Columns.Contains("FullName"))
            {
                this.FullName = row["FullName"].ToString();
            }
        }
    }
}

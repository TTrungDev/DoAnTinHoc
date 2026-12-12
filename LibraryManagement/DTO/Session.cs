using System;
using System.Data;

namespace LibraryManagement.DTO
{
    public class Session
    {
        public int ID { get; }
        public int UserID { get; }
        public string Username { get; }
        public string Role { get; }
        public string FullName { get; }

        public Session(int id, int userId, string username, string role, string fullName)
        {
            ID = id;
            UserID = userId;
            Username = username;
            Role = role;
            FullName = fullName;
        }

        public Session(Account account)
            : this(account.ID, account.UserID, account.Username, account.Role, account.FullName)
        {
        }

        //public Session(DataRow row)
        //    : this(
        //        Convert.ToInt32(row["AccountID"]),
        //        Convert.ToInt32(row["UserID"]),
        //        row["Username"]?.ToString() ?? string.Empty,
        //        row["Role"]?.ToString() ?? string.Empty,
        //        row.Table.Columns.Contains("FullName")
        //            ? row["FullName"]?.ToString() ?? string.Empty
        //            : string.Empty)
        //{
        //}
    }

    public static class UserSession
    {
        public static Session? CurrentAccount { get; private set; }

        public static void Start(Account account)
        {
            CurrentAccount = new Session(account);
        }
        public static void End()
        {
            CurrentAccount = null;
        }
    }
}

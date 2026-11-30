using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Giao dịch quỹ (bảng WalletTransactions). Amount dương = nạp, âm = trừ phạt; TransType: Deposit, Fine</summary>
    public class WalletTransaction
    {
        private int id;
        private int userID;
        private decimal amount;
        private string transType;
        private string note;
        private int? createdBy;

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public decimal Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        public string TransType
        {
            get { return transType; }
            set { transType = value; }
        }

        public string Note
        {
            get { return note; }
            set { note = value; }
        }

        public int? CreatedBy
        {
            get { return createdBy; }
            set { createdBy = value; }
        }
        public DateTime CreatedAt { get; set; }

        public WalletTransaction() { }
        public WalletTransaction(int id, int userID, decimal amount, string transType, string note, int? createdBy, DateTime createdAt)
        {
            this.ID = id;
            this.UserID = userID;
            this.Amount = amount;
            this.TransType = transType;
            this.Note = note;
            this.CreatedBy = createdBy;
            this.CreatedAt = createdAt;
        }
        public WalletTransaction(DataRow row)
        {
            ID = (int)row["TransactionID"];
            UserID = (int)row["UserID"];
            Amount = (decimal)row["Amount"];
            TransType = row["TransType"].ToString() ?? "";
            Note = row["Note"].ToString() ?? "";
            CreatedBy = row["CreatedBy"] == DBNull.Value ? (int?)null : (int)row["CreatedBy"];
            CreatedAt = (DateTime)row["CreatedAt"];
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Chi tiết phiếu mượn (bảng BorrowDetails). ReturnDate = null là chưa trả. BookTitle/BorrowDate/DueDate chỉ có khi query JOIN</summary>
    public class BorrowDetail
    {
        private int iD;
        private int borrowID;
        private int bookID;
        private int quantity;
        private DateTime? returnDate;
        private decimal fineAmount;
        private string bookTitle;
        private DateTime? borrowDate;
        private DateTime? dueDate;

        public int ID
        {
            get { return iD; }
            set { iD = value; }
        }
        public int BorrowID
        {
            get { return borrowID; }
            set { borrowID = value; }
        }
        public int BookID
        {
            get { return bookID; }
            set { bookID = value; }
        }
        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }
        public DateTime? ReturnDate
        {
            get { return returnDate; }
            set { returnDate = value; }
        }
        public decimal FineAmount
        {
            get { return fineAmount; }
            set { fineAmount = value; }
        }
        public string BookTitle
        {
            get { return bookTitle; }
            set { bookTitle = value; }
        }
        public DateTime? BorrowDate
        {
            get { return borrowDate; }
            set { borrowDate = value; }
        }
        public DateTime? DueDate
        {
            get { return dueDate; }
            set { dueDate = value; }
        }
        /// <summary>Số ngày trễ: (ngày trả, hoặc hôm nay nếu chưa trả) trừ hạn trả; không trễ thì bằng 0</summary>
        public int DaysLate
        {
            get
            {
                if (DueDate == null) return 0;
                DateTime end = ReturnDate ?? DateTime.Today;
                int days = (end.Date - DueDate.Value.Date).Days;
                return days > 0 ? days : 0;
            }
        }

        public BorrowDetail(int id,int borrowID, int bookID, int quantity, DateTime? returnDate, decimal fineAmount, string bookTitle, DateTime? borrowDate, DateTime? dueDate)
        {
            this.ID = id;
            this.BorrowID = borrowID;
            this.BookID = bookID;
            this.Quantity = quantity;
            this.ReturnDate = returnDate;
            this.FineAmount = fineAmount;
            this.BookTitle = bookTitle;
            this.BorrowDate = borrowDate;
            this.DueDate = dueDate;
        }
        public BorrowDetail() { }

        public BorrowDetail(DataRow row)
        {
            ID = (int)row["DetailID"];
            BorrowID = (int)row["BorrowID"];
            BookID = (int)row["BookID"];
            Quantity = (int)row["Quantity"];
            ReturnDate = row["ReturnDate"] == DBNull.Value ? (DateTime?)null : (DateTime?)row["ReturnDate"];
            FineAmount = (decimal)row["FineAmount"];
            BookTitle = row.Table.Columns.Contains("BookTitle") ? (row["BookTitle"].ToString() ?? "") : "";
            BorrowDate = row.Table.Columns.Contains("BorrowDate") && row["BorrowDate"] != DBNull.Value ? (DateTime?)row["BorrowDate"] : (DateTime?)null;
            DueDate = row.Table.Columns.Contains("DueDate") && row["DueDate"] != DBNull.Value ? (DateTime?)row["DueDate"] : (DateTime?)null;
        }
    }
}

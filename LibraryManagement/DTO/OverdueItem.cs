using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Một dòng sách quá hạn chưa trả (kết quả query, không phải bảng). FineAmount là phạt tạm tính đến hôm nay</summary>
    public class OverdueItem
    {
        private int borrowID;
        private int readerID;
        private string readerName;
        private string issuedByName;
        private string phoneNumber;
        private string bookTitle;
        private DateTime dueDate;
        private int daysLate;
        private decimal fineAmount;

        public int BorrowID { get => borrowID; set => borrowID = value; }
        public int ReaderID { get => readerID; set => readerID = value; }
        public string ReaderName { get => readerName; set => readerName = value; }
        public string IssuedByName { get => issuedByName; set => issuedByName = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public string BookTitle { get => bookTitle; set => bookTitle = value; }
        public DateTime DueDate { get => dueDate; set => dueDate = value; }
        public int DaysLate { get => daysLate; set => daysLate = value; }
        public decimal FineAmount { get => fineAmount; set => fineAmount = value; }

        public OverdueItem(int readerID, string readerName, string phoneNumber, string bookTitle)
        {
            this.ReaderID = readerID;
            this.ReaderName = readerName;
            this.PhoneNumber = phoneNumber;
            this.BookTitle = bookTitle;
        }
        public OverdueItem() { }

        public OverdueItem(DataRow row)
        {
            BorrowID = (int)row["BorrowID"];
            ReaderID = (int)row["UserID"];
            ReaderName = row["ReaderName"].ToString() ?? "";
            IssuedByName = row["IssuedByName"].ToString() ?? "";
            //BookTitle = row["Title"].ToString() ?? "";
            DueDate = (DateTime)row["DueDate"];
            DaysLate = (int)row["DaysLate"];
            //FineAmount = (decimal)row["FineAmount"];
        }
    }
}

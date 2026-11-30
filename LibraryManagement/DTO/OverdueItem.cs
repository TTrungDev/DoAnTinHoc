using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Một dòng sách quá hạn chưa trả (kết quả query, không phải bảng). FineAmount là phạt tạm tính đến hôm nay</summary>
    public class OverdueItem
    {
        private int readerID;
        private string readerName;
        private string phoneNumber;
        private string bookTitle;

        public int ReaderID
        {
            get { return readerID; }
            set { readerID = value; }
        }

        public string ReaderName
        {
            get { return readerName; }
            set { readerName = value; }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        public string BookTitle
        {
            get { return bookTitle; }
            set { bookTitle = value; }
        }
        public DateTime DueDate { get; set; }
        public int DaysLate { get; set; }
        public decimal FineAmount { get; set; }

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
            ReaderID = (int)row["UserID"];
            ReaderName = row["FullName"].ToString() ?? "";
            PhoneNumber = row["PhoneNumber"].ToString() ?? "";
            BookTitle = row["Title"].ToString() ?? "";
            DueDate = (DateTime)row["DueDate"];
            DaysLate = (int)row["DaysLate"];
            FineAmount = (decimal)row["FineAmount"];
        }
    }
}

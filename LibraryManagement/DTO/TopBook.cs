using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Sách được mượn nhiều (kết quả query)</summary>
    public class TopBook
    {
        private int bookID;
        private string title;
        private int borrowCount;

        public int BookID
        {
            get { return bookID; }
            set { bookID = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public int BorrowCount
        {
            get { return borrowCount; }
            set { borrowCount = value; }
        }

        public TopBook() { }
        public TopBook(int bookID, string title, int borrowCount)
        {
            this.BookID = bookID;
            this.Title = title;
            this.BorrowCount = borrowCount;
        }
        public TopBook(DataRow row)
        {
            BookID = (int)row["BookID"];
            Title = row["Title"].ToString() ?? "";
            BorrowCount = (int)row["BorrowCount"];
        }
    }
}

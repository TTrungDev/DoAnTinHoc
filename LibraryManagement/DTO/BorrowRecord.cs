using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Phiếu mượn (bảng BorrowRecords). Details chứa các cuốn trong phiếu, dùng khi lập phiếu mới</summary>
    public class BorrowRecord
    {
        private int iD;
        private int readerID;
        private int issuedBy;
        private DateTime borrowDate;
        private DateTime dueDate;
        private string readerName;
        private string issuedByName ;
        public List<BorrowDetail> Details { get; set; } = new List<BorrowDetail>();
        
        public int ID
        {
            get { return iD; }
            set { iD = value; }
        }
        public int ReaderID
        {
            get { return readerID; }
            set { readerID = value; }
        }
        public int IssuedBy
        {
            get { return issuedBy; }
            set { issuedBy = value; }
        }
        public DateTime BorrowDate
        {
            get { return borrowDate; }
            set { borrowDate = value; }
        }
        public DateTime DueDate
        {
            get { return dueDate; }
            set { dueDate = value; }
        }
        public string ReaderName
        {
            get { return readerName; }
            set { readerName = value; }
        }
        public string IssuedByName
        {
            get { return issuedByName; }
            set { issuedByName = value; }
        }

        public BorrowRecord(int id,int readerID, int issuedBy, DateTime borrowDate, DateTime dueDate, string readerName, string issuedByName)
        {
            this.ID = id;
            this.ReaderID = readerID;
            this.IssuedBy = issuedBy;
            this.BorrowDate = borrowDate;
            this.DueDate = dueDate;
            this.ReaderName = readerName;
            this.IssuedByName = issuedByName;
        }
        public BorrowRecord() { }

        public BorrowRecord(DataRow row)
        {
            ID =(int)row["BorrowID"];
            ReaderID = (int)row["UserID"];
            IssuedBy = (int)row["IssuedBy"];
            BorrowDate = (DateTime)row["BorrowDate"];
            DueDate = (DateTime)row["DueDate"];
            ReaderName = row.Table.Columns.Contains("ReaderName") ? (row["ReaderName"].ToString() ?? "") : "";
            IssuedByName = row.Table.Columns.Contains("IssuedByName") ? (row["IssuedByName"].ToString() ?? "") : "";
        }
    }
}

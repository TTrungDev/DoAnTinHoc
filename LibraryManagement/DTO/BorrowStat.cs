using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Thống kê mượn/trả theo ngày (kết quả query)</summary>
    public class BorrowStat
    {
        private DateTime date;
        private int borrowCount;
        private int returnCount;
        private decimal fineTotal;

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public int BorrowCount
        {
            get { return borrowCount; }
            set { borrowCount = value; }
        }

        public int ReturnCount
        {
            get { return returnCount; }
            set { returnCount = value; }
        }

        public decimal FineTotal
        {
            get { return fineTotal; }
            set { fineTotal = value; }
        }

        public BorrowStat(DateTime date, int borrowCount, int returnCount, decimal fineTotal)
        {
            this.Date = date;
            this.BorrowCount = borrowCount;
            this.ReturnCount = returnCount;
            this.FineTotal = fineTotal;
        }
        public BorrowStat() { }

        public BorrowStat(DataRow row)
        {
            Date = (DateTime)row["StatDate"];
            BorrowCount = (int)row["BorrowCount"];
            ReturnCount = (int)row["ReturnCount"];
            FineTotal = (decimal)row["FineTotal"];
        }
    }
}

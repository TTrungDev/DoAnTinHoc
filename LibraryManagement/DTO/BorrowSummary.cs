using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DTO
{
    /// <summary>Tổng hợp mượn/trả trong một khoảng ngày (kết quả query)</summary>
    public class BorrowSummary
    {
        private int totalBorrowed;
        private int returned;
        private int notReturned;
        private decimal totalFine;

        public int TotalBorrowed
        {
            get { return totalBorrowed; }
            set { totalBorrowed = value; }
        }

        public int Returned
        {
            get { return returned; }
            set { returned = value; }
        }

        public int NotReturned
        {
            get { return notReturned; }
            set { notReturned = value; }
        }

        public decimal TotalFine
        {
            get { return totalFine; }
            set { totalFine = value; }
        }

        public BorrowSummary() { }

        public BorrowSummary(DataRow row)
        {
            TotalBorrowed = (int)row["TotalBorrowed"];
            Returned = (int)row["Returned"];
            NotReturned = (int)row["NotReturned"];
            TotalFine = (decimal)row["TotalFine"];
        }
    }
}

using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DAO
{
    //Sách quá hạn
    internal class OverdueDAO
    {
        private static OverdueDAO? instance;

        public static OverdueDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new OverdueDAO();
                return instance;
            }
            private set { instance = value; }
        }

        private OverdueDAO() { }

        //Sách quá hạn chưa trả: DaysLate = hôm nay - DueDate, FineAmount = DaysLate x FinePerDay. Tính bằng query, không lưu cứng
        public List<OverdueItem> LoadOverdueList()
        {
            List<OverdueItem> overdueItems = new List<OverdueItem>();
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetOverdueList");
            foreach (DataRow item in data.Rows)
            {
                OverdueItem overdueItem = new OverdueItem(item);
                overdueItems.Add(overdueItem);
            }
            return overdueItems;
        }

        //Tìm trong danh sách quá hạn theo tên độc giả hoặc tên sách
        public List<OverdueItem> SearchOverdue(string ReaderName, string BookTitle)
        {
            List<OverdueItem> overdueItems = new List<OverdueItem>();
            string query = "EXEC USP_SearchOverdue @ReaderName , @BookTitle";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { ReaderName, BookTitle });
            foreach (DataRow item in data.Rows)
            {
                OverdueItem overdueItem = new OverdueItem(item);
                overdueItems.Add(overdueItem);
            }
            return overdueItems;
        }
    }
}

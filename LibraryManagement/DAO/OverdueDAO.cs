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
        public List<OverdueItem> SearchOverdueByReader(string keyword)
        {
            List<OverdueItem> overdueItems = new List<OverdueItem>();
            string query = "EXEC USP_SearchOverdueByReader @keyword";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { keyword });
            foreach (DataRow item in data.Rows)
            {
                OverdueItem overdueItem = new OverdueItem(item);
                overdueItems.Add(overdueItem);
            }
            return overdueItems;
        }
        // Cập nhật tiền phạt cho một phiếu mượn quá hạn
        public void UpdateFineAmount()
        {
            string query = "EXEC USP_UpdateFineForOverdue";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] {});
        }
    }
}

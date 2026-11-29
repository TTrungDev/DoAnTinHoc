using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DAO
{
    //Cấu hình hệ thống do Admin chỉnh
    internal class SettingDAO
    {
        private static SettingDAO? instance;

        public static SettingDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new SettingDAO();
                return instance;
            }
            private set { instance = value; }
        }

        private SettingDAO() { }

        //Lấy toàn bộ cấu hình
        public List<Setting> LoadSettingList()
        {
            List<Setting> settings = new List<Setting>();
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetSettings");
            foreach (DataRow item in data.Rows)
            {
                Setting setting = new Setting(item);
                settings.Add(setting);
            }
            return settings;
        }

        //Giá trị của 1 cấu hình, không có thì trả chuỗi rỗng
        public string GetValue(string key)
        {
            string query = "EXEC USP_GetSettingValue @key";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { key });
            if (data.Rows.Count > 0)
            {
                return data.Rows[0]["Value"].ToString() ?? string.Empty;
            }
            return string.Empty;
        }

        //Cập nhật giá trị cấu hình
        public bool UpdateSetting(string key, string value)
        {
            string query = "EXEC USP_UpdateSetting @key , @value";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { key, value });
            return result > 0;
        }

        //Tiền phạt mỗi ngày trễ (khóa FinePerDay)
        public decimal GetFinePerDay()
        {
            string finePerDayStr = GetValue("FinePerDay");
            return decimal.TryParse(finePerDayStr, out decimal finePerDay) ? finePerDay : 0;
        }

        //Số ngày mượn tối đa (khóa MaxBorrowDays)
        public int GetMaxBorrowDays()
        {
            string maxBorrowDaysStr = GetValue("MaxBorrowDays");
            return int.TryParse(maxBorrowDaysStr, out int maxBorrowDays) ? maxBorrowDays : 0;
        }

        //Số sách tối đa mỗi độc giả mượn cùng lúc (khóa MaxBooksPerReader)
        public int GetMaxBooksPerReader()
        {
            string maxBooksPerReaderStr = GetValue("MaxBooksPerReader");
            return int.TryParse(maxBooksPerReaderStr, out int maxBooksPerReader) ? maxBooksPerReader : 0;
        }
    }
}

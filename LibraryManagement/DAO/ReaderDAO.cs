using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace LibraryManagement.DAO
{
    internal class ReaderDAO
    {
        private static ReaderDAO instance;

        public static ReaderDAO Instance
        {
            get 
            {
                if (instance == null)
                    instance = new ReaderDAO();
                return instance; 
            }
            set { instance = value; }
        }

        public List<Reader> LoadReaderList(object[] find=null)
        {
            List<Reader> readers = new List<Reader>();
            DataTable data = DataProvider.Instance.ExecuteQuery("USP_GetReaders");
            foreach (DataRow item in data.Rows)
            {
                Reader reader = new Reader(item);
                readers.Add(reader);
            }
            return readers;
        }

        //Lấy 1 độc giả, không có thì null
        public Reader? GetReaderById(int readerId)
        {
            string query = "EXEC USP_GetReaderById @readerId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { readerId });
            if (data.Rows.Count > 0)
            {
                Reader reader = new Reader(data.Rows[0]);
                return reader;
            }
            return null;
        }

        //Tìm theo ID hoặc tên theo keyword (LIKE)
        public List<Reader> SearchReaders(string keyword)
        {
            string query = "EXEC USP_SearchReaders @keyword";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { keyword });
            List<Reader> readers = new List<Reader>();
            foreach (DataRow item in data.Rows)
            {
                Reader reader = new Reader(item);
                readers.Add(reader);
            }
            return readers;
        }

        //Thêm độc giả (Users)
        public bool AddReader(Reader reader)
        {
            string query = "EXEC USP_AddReader @fullname , @email , @phoneNumber , @address";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { reader.FullName, reader.Email, reader.PhoneNumber, reader.Address });
            return result > 0;
        }

        //Sửa độc giả theo reader.ID (không sửa Balance)
        public bool UpdateReader(Reader reader)
        {
            string query = "EXEC USP_UpdateReader @readerId , @fullname , @email , @phoneNumber , @address";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { reader.ID, reader.FullName, reader.Email, reader.PhoneNumber, reader.Address });
            return result > 0;
        }
        //Lịch sử nạp quỹ và phạt của độc giả, mới nhất trước
        public List<WalletTransaction> LoadWalletHistory(int readerId)
        {
            List<WalletTransaction> transactions = new List<WalletTransaction>();
            DataTable data = DataProvider.Instance.ExecuteQuery("EXEC USP_GetWalletHistory @readerId", new object[] { readerId });
            foreach (DataRow item in data.Rows)
            {
                WalletTransaction transaction = new WalletTransaction(item);
                transactions.Add(transaction);
            }
            return transactions;
        }
        //Xóa độc giả; trả false nếu còn sách chưa trả hoặc đã có phiếu mượn
        public bool DeleteReader(int readerId)
        {
            string query = "EXEC USP_DeleteReader @readerId";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { readerId });
            return result > 0;
        }

        //Kiểm tra trùng email (bỏ qua chính độc giả đang sửa)
                        public bool IsEmailExists(string email, int? excludeReaderId = null)
        {
           string query = "EXEC USP_IsEmailExists @email , @excludeReaderId";
            DataTable result = DataProvider.Instance.ExecuteQuery(query, new object[] { email, excludeReaderId });
            return result.Rows.Count > 0;
        }

        //Số dư quỹ hiện tại
        public decimal GetBalance(int readerId)
        {
            string query = "EXEC USP_GetBalance @readerId";
            DataTable result = DataProvider.Instance.ExecuteQuery(query, new object[] { readerId });
            if (result.Rows.Count > 0)
            {
                return Convert.ToDecimal(result.Rows[0]["Balance"]);
            }
            return 0;
        }
        
        //Lịch sử nạp quỹ và phạt của độc giả, mới nhất trước
        public List<WalletTransaction> LoadGetWalletHistory(int readerId)
        {
            string query = "EXEC USP_GetWalletHistory @readerId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { readerId });
            List<WalletTransaction> transactions = new List<WalletTransaction>();
            foreach (DataRow item in data.Rows)
            {
                WalletTransaction transaction = new WalletTransaction(item);
                transactions.Add(transaction);
            }
            return transactions;
        }
    }
}

using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;

namespace LibraryManagement.DAO
{
    //Phiếu mượn sách
    internal class BorrowRecordDAO
    {
        private static BorrowRecordDAO instance;

        public static BorrowRecordDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new BorrowRecordDAO();
                return instance;
            }
            private set { instance = value; }
        }

        private BorrowRecordDAO() { }

        //Lập phiếu mượn: thêm BorrowRecords + BorrowDetails (record.Details) và trừ Books.Available trong 1 transaction. Trả BorrowID mới, thất bại trả 0

        public int CreateBorrowRecord(BorrowRecord record)
        {
            // Chuyển danh sách chi tiết mượn sang JSON để truyền vào stored procedure
            string details = JsonSerializer.Serialize(record.Details.Select(d => new { d.BookID, d.Quantity }));
            string query = "EXEC USP_CreateBorrowRecord @readerId , @issuedBy , @borrowDate , @dueDate , @details";

            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { record.ReaderID, record.IssuedBy, record.BorrowDate, record.DueDate, details });

            // Nếu tạo phiếu mượn thành công, result là BorrowID mới, tiếp tục thêm BorrowDetails và trừ Books.Available
            return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
        }

        //Danh sách phiếu mượn (có ReaderName, IssuedByName), mới nhất trước
        public List<BorrowRecord> LoadBorrowRecordList()
        {
            List<BorrowRecord> records = new List<BorrowRecord>();
            DataTable data = DataProvider.Instance.ExecuteQuery("EXEC USP_GetBorrowRecords");
            foreach (DataRow item in data.Rows)
            {
                BorrowRecord record = new BorrowRecord(item);
                records.Add(record);
            }
            return records;
        }

        //Phiếu mượn của 1 độc giả (dùng cho lịch sử của độc giả)
        public List<BorrowRecord> LoadBorrowRecordsByReader(int readerId)
        {
            List<BorrowRecord> records = new List<BorrowRecord>();
            DataTable data = DataProvider.Instance.ExecuteQuery("EXEC USP_GetBorrowRecordsByReader @readerId", new object[] { readerId });
            foreach (DataRow item in data.Rows)
            {
                BorrowRecord record = new BorrowRecord(item);
                records.Add(record);
            }
            return records;
        }

        //Các cuốn trong 1 phiếu (có BookTitle)
        public List<BorrowDetail> LoadBorrowDetails(int borrowId)
        {
            List<BorrowDetail> details = new List<BorrowDetail>();
            DataTable data = DataProvider.Instance.ExecuteQuery("EXEC USP_GetBorrowDetails @borrowId", new object[] { borrowId });
            foreach (DataRow item in data.Rows)
            {
                BorrowDetail detail = new BorrowDetail(item);
                details.Add(detail);
            }
            return details;
        }

        //Tổng số cuốn độc giả đang mượn chưa trả (kiểm tra MaxBooksPerReader)
        public int CountBooksBorrowing(int readerId)
        {
            string query = "EXEC USP_CountBooksBorrowing @readerId";
            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { readerId });
            return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
        }

        //Độc giả có sách quá hạn chưa trả không (nếu có thì không cho mượn)
        public bool HasOverdue(int readerId)
        {
            string query = "EXEC USP_HasOverdue @readerId";
            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { readerId });
            return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) > 0 : false;
        }

        //Số cuốn còn trong kho của 1 sách
        public int GetAvailable(int bookId)
        {
            string query = "EXEC USP_GetAvailable @bookId";
            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { bookId });
            return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
        }

        internal object? GetTopBorrowedBooks(int year)
        {
            string query = "EXEC USP_ThongKeSachMuonNhieu @Nam";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { year });
            return data.Rows.Cast<DataRow>().Select(row => new
            {
                Title = row["Title"].ToString() ?? "khac",
                BorrowCount = Convert.ToInt32(row["BorrowCount"])
            }).ToList();
        }
    }
}

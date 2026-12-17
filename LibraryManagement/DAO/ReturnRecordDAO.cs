using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LibraryManagement.DAO
{
    //Trả sách và tính phạt
    internal class ReturnRecordDAO
    {
        private static ReturnRecordDAO? instance;

        public static ReturnRecordDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new ReturnRecordDAO();
                return instance;
            }
            private set { instance = value; }
        }

        private ReturnRecordDAO() { }

        //Các cuốn độc giả đang mượn chưa trả (có BookTitle, BorrowDate, DueDate)
        public List<BorrowDetail> LoadUnreturnedDetails(int readerId)
        {
            List<BorrowDetail> unreturnedDetails = new List<BorrowDetail>();
            string query = "EXEC USP_GetUnreturnedDetails @readerId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { readerId });
            foreach (DataRow item in data.Rows)
            {
                BorrowDetail detail = new BorrowDetail(item);
                unreturnedDetails.Add(detail);
            }
            return unreturnedDetails;
        }

        //Các cuốn chưa trả của 1 phiếu (tìm theo mã phiếu)
        public List<BorrowDetail> LoadUnreturnedDetailsByBorrowId(int borrowId)
        {
            List<BorrowDetail> unreturnedDetails = new List<BorrowDetail>();
            string query = "EXEC USP_GetUnreturnedDetailsByBorrowId @borrowId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { borrowId });
            foreach (DataRow item in data.Rows)
            {
                BorrowDetail detail = new BorrowDetail(item);
                unreturnedDetails.Add(detail);
            }
            return unreturnedDetails;
        }

        //Lấy các phiếu mượn chưa trả 
        public List<BorrowRecord> GetUnreturnedRecords()
        {
            List<BorrowRecord> BorrowRecords = new List<BorrowRecord>();
            string query = "EXEC USP_GetUnreturnedRecords";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] {});
            foreach (DataRow item in data.Rows)
            {
                BorrowRecord record = new BorrowRecord(item);
                BorrowRecords.Add(record);
            }
            return BorrowRecords;
        }

        //Tìm phiếu mượn theo tên độc giả (có ReaderName, IssuedByName), mới nhất trước
        public List<BorrowRecord> SearchUnreturnedRecordsByReader(string keyword)
        {
            List<BorrowRecord> BorrowRecords = new List<BorrowRecord>();
            string query = "EXEC USP_SearchUnreturnedRecordsByReader @keyword";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { keyword });
            foreach (DataRow item in data.Rows)
            {
                BorrowRecord record = new BorrowRecord(item);
                BorrowRecords.Add(record);
            }
            return BorrowRecords;
        }

        // Cập nhật trạng thái trả sách trong cơ sở dữ liệu
        public bool UpdateReturnStatus(int borrowId)
        {
            string query = "EXEC USP_UpdateReturnStatus @borrowId";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { borrowId });
            return result > 0;
        }

        //Tiền phạt = số ngày trễ x FinePerDay (lấy từ Settings). Không trễ trả 0
        public decimal CalculateFine(DateTime dueDate, DateTime returnDate)
        {
            string query = "EXEC USP_GetFinePerDay";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            if (data.Rows.Count > 0)
            {
                decimal finePerDay = Convert.ToDecimal(data.Rows[0]["FinePerDay"]);
                int daysLate = (returnDate - dueDate).Days;
                if (daysLate > 0)
                {
                    return daysLate * finePerDay;
                }
            }
            return 0;
        }

        //Trả các cuốn đã chọn trong 1 transaction: ghi ReturnDate và FineAmount, cộng lại Available, trừ phạt vào Balance, ghi WalletTransactions (Fine). Thất bại thì message nêu lý do
        public bool ReturnBooks(List<int> detailIds, DateTime returnDate, int staffId, out string message)
        {
            message = string.Empty;
            if (detailIds == null || detailIds.Count == 0)
            {
                message = "Không có cuốn sách nào được chọn để trả.";
                return false;
            }
            string query = "EXEC USP_ReturnBooks @detailIds , @returnDate , @staffId";
            int result = DataProvider.Instance.ExecuteNoQuery(query, new object[] { string.Join(",", detailIds), returnDate, staffId });
            if (result > 0)
            {
                return true;
            }
            else
            {
                message = "Trả sách thất bại. Vui lòng kiểm tra lại.";
                return false;
            }
        }
    }
}

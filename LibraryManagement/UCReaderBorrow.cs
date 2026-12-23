using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCReaderBorrow : UserControl
    {
        private List<BorrowRecord> borrowRecords = new List<BorrowRecord>();
        private bool showingDetails;

        public UCReaderBorrow()
        {
            InitializeComponent();
            LoadBorrowRecords();
        }

        private void LoadBorrowRecords()
        {
            Session? session = UserSession.CurrentAccount;

            borrowRecords = BorrowRecordDAO.Instance.LoadBorrowRecordsByReader(session.UserID);
            foreach (BorrowRecord record in borrowRecords)
                record.Details = BorrowRecordDAO.Instance.LoadBorrowDetails(record.ID);

            UpdateSummary();
            ShowBorrowRecords();
        }

        private void UpdateSummary()
        {
            int borrowing = 0;
            int returned = 0;
            int overdue = 0;

            foreach (BorrowRecord record in borrowRecords)
            {
                foreach (BorrowDetail detail in record.Details)
                {
                    if (detail.ReturnDate.HasValue)
                        returned += detail.Quantity;
                    else
                    {
                        borrowing += detail.Quantity;
                        if (detail.DueDate.HasValue && detail.DueDate.Value.Date < DateTime.Today)
                            overdue += detail.Quantity;
                    }
                }
            }
        }

        private void ShowBorrowRecords()
        {
            showingDetails = false;
            dgvBorrow.DataSource = null;
            dgvBorrow.Rows.Clear();
            dgvBorrow.Columns.Clear();
            dgvBorrow.Columns.Add("BorrowID", "Mã phiếu");
            dgvBorrow.Columns.Add("BorrowDate", "Ngày mượn");
            dgvBorrow.Columns.Add("DueDate", "Hạn trả");
            dgvBorrow.Columns.Add("Status", "Trạng thái");
            dgvBorrow.Columns.Add("Quantity", "Số lượng");

            foreach (DataGridViewColumn column in dgvBorrow.Columns)
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            foreach (BorrowRecord record in borrowRecords)
            {
                string status = GetStatus(record);
                if (rdoBorrowing.Checked && status == "Đã trả")
                    continue;
                if (rdoReturned.Checked && status != "Đã trả")
                    continue;
                if (rdoOverdue.Checked && status != "Quá hạn")
                    continue;

                int quantity = 0;
                foreach (BorrowDetail detail in record.Details)
                    quantity += detail.Quantity;

                dgvBorrow.Rows.Add(
                    record.ID,
                    record.BorrowDate.ToString("dd/MM/yyyy"),
                    record.DueDate.ToString("dd/MM/yyyy"),
                    status,
                    quantity);
            }

            btnDetail.Text = "Chi tiết";
            btnDetail.Enabled = dgvBorrow.Rows.Count > 0;
        }

        private string GetStatus(BorrowRecord record)
        {
            bool allReturned = record.Details.Count > 0;
            bool overdue = false;

            foreach (BorrowDetail detail in record.Details)
            {
                if (!detail.ReturnDate.HasValue)
                {
                    allReturned = false;
                    if (detail.DueDate.HasValue && detail.DueDate.Value.Date < DateTime.Today)
                        overdue = true;
                }
            }

            if (allReturned)
                return "Đã trả";
            if (overdue)
                return "Quá hạn";

            return "Đang mượn";
        }

        private void ShowBorrowDetails(BorrowRecord record)
        {
            showingDetails = true;
            dgvBorrow.DataSource = null;
            dgvBorrow.Rows.Clear();
            dgvBorrow.Columns.Clear();
            dgvBorrow.Columns.Add("BookID", "Mã sách");
            dgvBorrow.Columns.Add("BookTitle", "Tên sách");
            dgvBorrow.Columns.Add("Quantity", "Số lượng");
            dgvBorrow.Columns.Add("BorrowDate", "Ngày mượn");
            dgvBorrow.Columns.Add("DueDate", "Hạn trả");
            dgvBorrow.Columns.Add("DaysLate", "Số ngày trễ");
            dgvBorrow.Columns.Add("FineAmount", "Tiền phạt");

            foreach (DataGridViewColumn column in dgvBorrow.Columns)
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            foreach (BorrowDetail detail in record.Details)
            {
                string borrowDate = "";
                if (detail.BorrowDate.HasValue)
                    borrowDate = detail.BorrowDate.Value.ToString("dd/MM/yyyy");

                string dueDate = "";
                if (detail.DueDate.HasValue)
                    dueDate = detail.DueDate.Value.ToString("dd/MM/yyyy");

                dgvBorrow.Rows.Add(
                    detail.BookID,
                    detail.BookTitle,
                    detail.Quantity,
                    borrowDate,
                    dueDate,
                    detail.DaysLate,
                    detail.FineAmount.ToString("N0"));
            }

            btnDetail.Text = "Quay lại";
            btnDetail.Enabled = true;
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            rdoAll.Checked = true;
            LoadBorrowRecords();
        }

        private void btnDetail_Click(object? sender, EventArgs e)
        {
            if (showingDetails)
            {
                ShowBorrowRecords();
                return;
            }

            int rowIndex = dgvBorrow.CurrentCell == null ? -1 : dgvBorrow.CurrentCell.RowIndex;
            if (rowIndex < 0 || rowIndex >= dgvBorrow.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một phiếu mượn.", "Thông báo");
                return;
            }

            int borrowId = Convert.ToInt32(dgvBorrow.Rows[rowIndex].Cells["BorrowID"].Value);
            foreach (BorrowRecord record in borrowRecords)
            {
                if (record.ID == borrowId)
                {
                    ShowBorrowDetails(record);
                    return;
                }
            }
        }

        private void BorrowFilter_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton radio && radio.Checked)
                ShowBorrowRecords();
        }

        private void dgvBorrow_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (showingDetails || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvBorrow.Columns[e.ColumnIndex].Name != "Status")
                return;

            string status = e.Value == null ? "" : e.Value.ToString() ?? "";
            if (status == "Đã trả")
                e.CellStyle.ForeColor = Color.FromArgb(45, 120, 75);
            else if (status == "Quá hạn")
                e.CellStyle.ForeColor = Color.FromArgb(201, 74, 68);
            else
                e.CellStyle.ForeColor = Color.FromArgb(235, 96, 80);
        }
    }
}

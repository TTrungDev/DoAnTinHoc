using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCReturnRecord : UserControl
    {
        private List<BorrowRecord> borrowRecords = new List<BorrowRecord>();

        public UCReturnRecord()
        {
            InitializeComponent();
            ResetUC();
        }
        private void ResetUC()
        {
            //borrowRecords = null;
            borrowRecords = ReturnRecordDAO.Instance.GetUnreturnedRecords();

            btnConfirmReturn.Enabled = true;
            btnDetail.Enabled = true;

            ShowReturnRecords();
        }
        private void FormatShowReturnRecordsGrid()
        {
            dgvBorrowRecord.Columns["ID"]?.Visible = true;
            //dgvBorrowRecord.Columns["UserID"]?.Visible = false;
            //dgvBorrowRecord.Columns["IssuedBy"]?.Visible = false;
            dgvBorrowRecord.Columns["BorrowDate"]?.HeaderText = "Ngày mượn";
            dgvBorrowRecord.Columns["DueDate"]?.HeaderText = "Ngày đến hạn";
            dgvBorrowRecord.Columns["ReaderName"]?.HeaderText = "Tên độc giả";
            dgvBorrowRecord.Columns["Librarian"]?.HeaderText = "Người lập phiếu";

        }
        private void ShowReturnRecords()
        {
            dgvBorrowRecord.DataSource = null;
            dgvBorrowRecord.DataSource = borrowRecords;
            FormatShowReturnRecordsGrid();
        }
        private void ShowReturnDetails(List<BorrowDetail> details)
        {
            btnDetail.Enabled = false;
            btnConfirmReturn.Enabled = false;
            dgvBorrowRecord.DataSource = null;
            dgvBorrowRecord.DataSource = details;
            //FormatShowReturnDetailsGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ResetUC();
        }

        private void btnFindReader_Click(object sender, EventArgs e)
        {
            string keyword = txtFindReader.Text.Trim();
            if (string.IsNullOrEmpty(keyword)) return;

            borrowRecords = ReturnRecordDAO.Instance.SearchUnreturnedRecordsByReader(keyword);
            ShowReturnRecords();
        }

        private void btnConfirmReturn_Click(object sender, EventArgs e)
        {
            int selectedRowIndex = dgvBorrowRecord.CurrentCell?.RowIndex ?? -1;
            if (selectedRowIndex < 0 || selectedRowIndex >= borrowRecords.Count)
            {
                MessageBox.Show("Vui lòng chọn một phiếu mượn để xác nhận trả sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                // Lấy phiếu mượn được chọn

                BorrowRecord selectedRecord = borrowRecords[selectedRowIndex];

                // Yes/No confirmation dialog
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn xác nhận trả sách cho phiếu mượn ID: {selectedRecord.ID}?",
                    "Xác nhận trả sách",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (ReturnRecordDAO.Instance.UpdateReturnStatus(selectedRecord.ID))
                    {
                        MessageBox.Show("Xác nhận trả sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetUC(); // Làm mới danh sách phiếu mượn chưa trả
                    }
                    else
                    {
                        MessageBox.Show("Xác nhận trả sách thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            int selectedRowIndex = dgvBorrowRecord.CurrentCell?.RowIndex ?? -1;
            if (selectedRowIndex < 0 || selectedRowIndex >= borrowRecords.Count)
            {
                MessageBox.Show("Vui lòng chọn một phiếu mượn để xác nhận trả sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                // Lấy phiếu mượn được chọn
                BorrowRecord selectedRecord = borrowRecords[selectedRowIndex];
                List<BorrowDetail> details  = new List<BorrowDetail>();
                details = ReturnRecordDAO.Instance.LoadUnreturnedDetailsByBorrowId(selectedRecord.ID);
                
                ShowReturnDetails(details);

            }
        }
    }
}
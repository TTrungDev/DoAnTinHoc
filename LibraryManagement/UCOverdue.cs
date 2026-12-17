using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCOverdue : UserControl
    {
        private List<OverdueItem> overdueItems = new List<OverdueItem>();

        public UCOverdue()
        {
            InitializeComponent();
            ResetUC();
        }

        private void ResetUC()
        {
            // Cập nhật tiền phạt cho các phiếu mượn quá hạn trước khi tải danh sách
            OverdueDAO.Instance.UpdateFineAmount();
            overdueItems = OverdueDAO.Instance.LoadOverdueList();
            btnDetail.Enabled = true;
            ShowOverdueItems();
        }

        private void ShowOverdueItems()
        {
            dgvOverdue.DataSource = null;
            dgvOverdue.DataSource = overdueItems;

            dgvOverdue.Columns["PhoneNumber"].Visible = false;
            dgvOverdue.Columns["BookTitle"].Visible = false;
            dgvOverdue.Columns["FineAmount"].Visible = false;

            dgvOverdue.Columns["BorrowID"].HeaderText = "Mã phiếu";
            dgvOverdue.Columns["ReaderID"].HeaderText = "Mã độc giả";
            dgvOverdue.Columns["ReaderName"].HeaderText = "Tên độc giả";
            dgvOverdue.Columns["DueDate"].HeaderText = "Hạn trả";
            dgvOverdue.Columns["DaysLate"].HeaderText = "Số ngày trễ";

            lblListTitle.Text = "Danh sách quá hạn";
        }

        private void ShowOverdueDetails(List<BorrowDetail> details)
        {
            btnDetail.Enabled = false;

            dgvOverdue.DataSource = null;
            dgvOverdue.DataSource = details;

            dgvOverdue.Columns["ID"].Visible = false;
            dgvOverdue.Columns["ReturnDate"].Visible= false;

            dgvOverdue.Columns["BorrowID"].HeaderText = "Mã phiếu";
            dgvOverdue.Columns["BookID"].HeaderText = "Mã sách";
            dgvOverdue.Columns["Quantity"].HeaderText = "Số lượng";
            dgvOverdue.Columns["BookTitle"].HeaderText = "Tên sách";
            dgvOverdue.Columns["DueDate"].HeaderText = "Hạn trả";
            dgvOverdue.Columns["DaysLate"].HeaderText = "Số ngày trễ";
            dgvOverdue.Columns["FineAmount"].HeaderText = "Phạt tạm tính";

            lblListTitle.Text = "Chi tiết phiếu quá hạn";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtFindReader.Clear();
            ResetUC();
        }

        private void btnFindReader_Click(object sender, EventArgs e)
        {
            string keyword = txtFindReader.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                ResetUC();
                return;
            }
            
            overdueItems = OverdueDAO.Instance.SearchOverdueByReader(keyword);

            ShowOverdueItems();
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            int rowIndex = dgvOverdue.CurrentCell?.RowIndex ?? -1;

            if (rowIndex < 0 || rowIndex >= overdueItems.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng quá hạn.", "Thông báo");
                return;
            }
            else
            {
                OverdueItem selectedItem = overdueItems[rowIndex];

                List<BorrowDetail> details = new List<BorrowDetail>();
                details = ReturnRecordDAO.Instance.LoadUnreturnedDetailsByBorrowId(selectedItem.BorrowID);

                ShowOverdueDetails(details);
            }
        }

    }
}
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCReaderBorrow : UserControl
    {
        public UCReaderBorrow()
        {
            InitializeComponent();
            LoadBorrow();
        }

        private void LoadBorrow()
        {
            
        }
        private void AddBorrow(string id, string book, DateTime from, DateTime due, string status)
        {
            dgvBorrow.Rows.Add(id, book, from.ToString("dd/MM/yyyy"), due.ToString("dd/MM/yyyy"), status);
        }
        private void UpdateCounts()
        {
            int borrowing = 0, returned = 0, overdue = 0;
            foreach (DataGridViewRow row in dgvBorrow.Rows)
            {
                switch (Convert.ToString(row.Cells[colBorrowStatus.Index].Value))
                {
                    case "Đang mượn": borrowing++; break;
                    case "Đã trả": returned++; break;
                    case "Quá hạn": overdue++; break;
                }
            }
            lblBorrowingCount.Text = borrowing.ToString();
            lblReturnedCount.Text = returned.ToString();
            lblOverdueCount.Text = overdue.ToString();
        }
        private void FilterBorrow()
        {
            
        }
        private void BorrowFilter_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked) FilterBorrow();
        }
        private void dgvBorrow_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            
        }
    }
}

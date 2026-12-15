using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCSearchBooks : UserControl
    {
        public UCSearchBooks()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            
        }

        private void FilterBooks()
        {
            if (dgvBooks == null || txtBookSearch == null)
                return;
            string keyword = txtBookSearch.Text.Trim();
            List<Book> books = BookDAO.Instance.LoadBookList();
            DataTable data = new DataTable();
            data.Columns.Add("ID", typeof(int));
            data.Columns.Add("Title");
            data.Columns.Add("AuthorName");
            data.Columns.Add("CategoryName");
            data.Columns.Add("Available", typeof(int));
            data.Columns.Add("Status");
            foreach (Book book in books)
            {
                string value = book.Title;
                if (rdoSearchAuthor.Checked)
                    value = book.AuthorName;
                else if (rdoSearchCategory.Checked)
                    value = book.CategoryName;
                if (value.IndexOf(keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    data.Rows.Add(
                        book.ID,
                        book.Title,
                        book.AuthorName,
                        book.CategoryName,
                        book.Available,
                        book.Available > 0 ? "Còn sách" : "Hết sách"
                    );
                }
            }
            dgvBooks.AutoGenerateColumns = false;
            colBookID.DataPropertyName = "ID";
            colBookName.DataPropertyName = "Title";
            colAuthor.DataPropertyName = "AuthorName";
            colCategory.DataPropertyName = "CategoryName";
            colQuantity.DataPropertyName = "Available";
            colStatus.DataPropertyName = "Status";
            dgvBooks.DataSource = data;
            lblBookCount.Text = "Tổng số đầu sách: " + data.Rows.Count;
        }

        private void btnSearchBook_Click(object? sender, EventArgs e)
        {
            FilterBooks();
        }
        private void btnResetSearch_Click(object? sender, EventArgs e)
        {
            txtBookSearch.Clear();
            rdoSearchName.Checked = true;
            FilterBooks();
        }
        private void SearchMode_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                FilterBooks();
            }
        }
        private void txtBookSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { FilterBooks(); e.SuppressKeyPress = true; }
        }
        private void dgvBooks_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colStatus.Index)
                e.CellStyle.ForeColor = Convert.ToString(e.Value) == "Hết sách" ? Color.FromArgb(201, 74, 68) : Color.FromArgb(45, 120, 75);
        }
    }
}

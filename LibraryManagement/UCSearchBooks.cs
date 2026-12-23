using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCSearchBooks : UserControl
    {
        public UCSearchBooks()
        {
            InitializeComponent();
            InitializeBooksGrid();
            txtBookSearch.KeyDown += txtBookSearch_KeyDown;
            dgvBooks.CellFormatting += dgvBooks_CellFormatting;
            LoadBooks();
        }

        private void LoadBooks()
        {
            try
            {
                List<Book> books = BookDAO.Instance.LoadBookList();
                ShowBooks(books);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách sách: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchBooks()
        {
            string keyword = txtBookSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadBooks();
                return;
            }

            try
            {
                List<Book> books = BookDAO.Instance.SearchBooks(keyword);
                ShowBooks(books);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tìm sách: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowBooks(List<Book> books)
        {
            dgvBooks.Rows.Clear();

            foreach (Book book in books)
            {
                string status = book.Available > 0 ? "Còn sách" : "Hết sách";
                dgvBooks.Rows.Add(
                    book.ID,
                    book.Title,
                    book.AuthorName,
                    book.CategoryName,
                    book.PublisherName,
                    book.PublishYear,
                    book.Available,
                    status);
            }
        }

        private void InitializeBooksGrid()
        {
            dgvBooks.AutoGenerateColumns = false;
            dgvBooks.Columns.Clear();
            dgvBooks.Columns.Add("BookID", "Mã sách");
            dgvBooks.Columns.Add("Title", "Tên sách");
            dgvBooks.Columns.Add("AuthorName", "Tác giả");
            dgvBooks.Columns.Add("CategoryName", "Thể loại");
            dgvBooks.Columns.Add("PublisherName", "Nhà xuất bản");
            dgvBooks.Columns.Add("PublishYear", "Năm xuất bản");
            dgvBooks.Columns.Add("Available", "Số lượng còn");
            dgvBooks.Columns.Add("Status", "Tình trạng");

            foreach (DataGridViewColumn column in dgvBooks.Columns)
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnSearchBook_Click(object? sender, EventArgs e)
        {
            SearchBooks();
        }

        private void btnResetSearch_Click(object? sender, EventArgs e)
        {
            txtBookSearch.Clear();
            LoadBooks();
            txtBookSearch.Focus();
        }

        private void txtBookSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchBooks();
                e.SuppressKeyPress = true;
            }
        }

        private void dgvBooks_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvBooks.Columns[e.ColumnIndex].Name != "Status")
                return;

            if (e.Value != null && e.Value.ToString() == "Hết sách")
                e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(201, 74, 68);
            else
                e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(45, 120, 75);
        }
    }
}

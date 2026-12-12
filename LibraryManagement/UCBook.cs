using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace LibraryManagement
{
    public partial class UCBook : UserControl
    {
        private readonly string[][] sampleRows = new string[][]
        {
        };
        public UCBook()
        {
            InitializeComponent();
            loadbook();
            loadcomboBoxData();
        }
        private void loadbook()
        {
            dgvBooks.DataSource = BookDAO.Instance.LoadBookList();
            formatloadbookgrid();
        }
        private void formatloadbookgrid()
        {
            if (dgvBooks.Columns["CategoryID"] != null)
                dgvBooks.Columns["CategoryID"].Visible = false;

            if (dgvBooks.Columns["AuthorID"] != null)
                dgvBooks.Columns["AuthorID"].Visible = false;

            if (dgvBooks.Columns["PublisherID"] != null)
                dgvBooks.Columns["PublisherID"].Visible = false;
        }
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                loadbook();
                return;
            }
            try
            {
                dgvBooks.DataSource = BookDAO.Instance.SearchBooks(searchText);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Lỗi tìm kiếm:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
            loadbook();
            loadcomboBoxData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string title = txtTitle.Text.Trim();
                if (string.IsNullOrEmpty(title) || txtCategory.SelectedValue == null || txtAuthor.SelectedValue == null || txtPublisher.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtPublishYear.Text.Trim(), out int publishYear))
                {
                    MessageBox.Show("Năm xuất bản phải là một số nguyên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity))
                {
                    MessageBox.Show("Số lượng phải là một số nguyên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int categoryID = Convert.ToInt32(txtCategory.SelectedValue);
                int authorID = Convert.ToInt32(txtAuthor.SelectedValue);
                int publisherID = Convert.ToInt32(txtPublisher.SelectedValue);
                if (BookDAO.Instance.AddBook(title, categoryID, authorID, publisherID, publishYear, quantity))
                {
                    MessageBox.Show("Thêm sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadbook();
                    loadcomboBoxData();
                    clearInput();
                }
                else
                {
                    MessageBox.Show("Thêm sách thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Lỗi thêm sách:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadcomboBoxData()
        {

            txtCategory.DataSource = DataProvider.Instance.ExecuteQuery("SELECT CategoryID, CategoryName FROM Categories");
            txtCategory.DisplayMember = "CategoryName";
            txtCategory.ValueMember = "CategoryID";

            txtAuthor.DataSource = DataProvider.Instance.ExecuteQuery("SELECT AuthorID, AuthorName FROM Authors");
            txtAuthor.DisplayMember = "AuthorName";
            txtAuthor.ValueMember = "AuthorID";

            txtPublisher.DataSource = DataProvider.Instance.ExecuteQuery("SELECT PublisherID, PublisherName FROM Publishers");
            txtPublisher.DisplayMember = "PublisherName";
            txtPublisher.ValueMember = "PublisherID";
        }
        private void clearInput()
        {
            txtSearch.Clear();
            txtTitle.Clear();
            if (txtCategory.Items.Count > 0) txtCategory.SelectedIndex = 0;
            if (txtAuthor.Items.Count > 0) txtAuthor.SelectedIndex = 0;
            if (txtPublisher.Items.Count > 0) txtPublisher.SelectedIndex = 0;
            txtPublishYear.Clear();
            txtQuantity.Clear();
            txtTitle.Focus();
        }
        private void rowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvBooks.Rows.Count)
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];
                txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? string.Empty;
                txtCategory.SelectedValue = row.Cells["CategoryID"].Value ?? DBNull.Value;
                txtAuthor.SelectedValue = row.Cells["AuthorID"].Value ?? DBNull.Value;
                txtPublisher.SelectedValue = row.Cells["PublisherID"].Value ?? DBNull.Value;
                txtPublishYear.Text = row.Cells["PublishYear"].Value?.ToString() ?? string.Empty;
                txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? string.Empty;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int bookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells["ID"].Value);
            Book? book = BookDAO.Instance.GetBookById(bookId);
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa cuốn sách này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (BookDAO.Instance.DeleteBook(bookId))
                {
                    MessageBox.Show("Xóa sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadbook();
                    clearInput();
                }
                else
                {
                    MessageBox.Show("Xóa sách thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Book book = new Book()
            {
                ID = Convert.ToInt32(dgvBooks.CurrentRow.Cells["ID"].Value),
                Title = txtTitle.Text.Trim(),
                CategoryID = Convert.ToInt32(txtCategory.SelectedValue),
                AuthorID = Convert.ToInt32(txtAuthor.SelectedValue),
                PublisherID = Convert.ToInt32(txtPublisher.SelectedValue),
                PublishYear = int.TryParse(txtPublishYear.Text.Trim(), out int publishYear) ? publishYear : 0,
                Quantity = int.TryParse(txtQuantity.Text.Trim(), out int quantity) ? quantity : 0
            };
            if (MessageBox.Show("Bạn có chắc chắn muốn sửa cuốn sách này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (BookDAO.Instance.UpdateBook(book))
                {
                    MessageBox.Show("Sửa sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadbook();
                    clearInput();
                }
                else
                {
                    MessageBox.Show("Sửa sách thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
//Nam mô A Di Đà Phật, code của con xin được bình an, may mắn, thuận lợi, suôn sẻ, không lỗi lầm, không bug, code chạy mượt mà, không crash, không treo máy, code chạy nhanh như chớp, code chạy ổn định, code chạy êm ru như nhạc du dương, code chạy như gió thổi qua cánh đồng lúa chín vàng ươm, code chạy như dòng sông uốn lượn qua những ngọn núi xanh tươi, code chạy như ánh nắng ban mai chiếu rọi trên cánh đồng hoa rực rỡ sắc màu.

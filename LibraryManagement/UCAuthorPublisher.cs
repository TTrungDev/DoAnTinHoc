using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCAuthorPublisher : UserControl
    {
        private List<Author> authors = new List<Author>();
        private List<Publisher> publishers = new List<Publisher>();

        public UCAuthorPublisher()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                ReloadLists();
        }

        private void ReloadLists()
        {
            try
            {
                authors = AuthorDAO.Instance.LoadAuthorList();
                publishers = PublisherDAO.Instance.LoadPublisherList();
                ShowItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowItems()
        {
            dgvItems.Rows.Clear();

            if (cboType.SelectedIndex == 0)
            {
                lblListTitle.Text = "Danh sách tác giả";
                lblName.Text = "Tên tác giả";

                foreach (Author author in authors)
                    dgvItems.Rows.Add(author.ID, author.AuthorsName);
            }
            else
            {
                lblListTitle.Text = "Danh sách nhà xuất bản";
                lblName.Text = "Tên nhà xuất bản";

                foreach (Publisher publisher in publishers)
                    dgvItems.Rows.Add(publisher.ID, publisher.Name);
            }

            txtName.Clear();
        }

        private void SearchItems()
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword == "")
            {
                ShowItems();
                return;
            }

            dgvItems.Rows.Clear();

            try
            {
                if (cboType.SelectedIndex == 0)
                {
                    List<Author> foundAuthors = AuthorDAO.Instance.SearchAuthors(keyword);
                    foreach (Author author in foundAuthors)
                        dgvItems.Rows.Add(author.ID, author.AuthorsName);
                }
                else
                {
                    List<Publisher> foundPublishers = PublisherDAO.Instance.SearchPublishers(keyword);
                    foreach (Publisher publisher in foundPublishers)
                        dgvItems.Rows.Add(publisher.ID, publisher.Name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tìm kiếm: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedId()
        {
            if (dgvItems.CurrentRow == null || dgvItems.CurrentRow.Cells.Count == 0)
                return 0;

            object? value = dgvItems.CurrentRow.Cells[0].Value;
            if (value == null || value == DBNull.Value)
                return 0;

            return Convert.ToInt32(value);
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            SearchItems();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            ReloadLists();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Vui lòng nhập tên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            try
            {
                bool result;
                if (cboType.SelectedIndex == 0)
                    result = AuthorDAO.Instance.AddAuthor(new Author(0, name));
                else
                    result = PublisherDAO.Instance.AddPublisher(new Publisher(0, name));

                if (result)
                {
                    MessageBox.Show("Thêm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSearch.Clear();
                    ReloadLists();
                }
                else
                    MessageBox.Show("Thêm thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            string name = txtName.Text.Trim();
            if (id == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (name == "")
            {
                MessageBox.Show("Vui lòng nhập tên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            try
            {
                bool result;
                if (cboType.SelectedIndex == 0)
                    result = AuthorDAO.Instance.UpdateAuthor(new Author(id, name));
                else
                    result = PublisherDAO.Instance.UpdatePublisher(new Publisher(id, name));

                if (result)
                {
                    MessageBox.Show("Cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSearch.Clear();
                    ReloadLists();
                }
                else
                    MessageBox.Show("Cập nhật thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa mục đã chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                bool result;
                if (cboType.SelectedIndex == 0)
                    result = AuthorDAO.Instance.DeleteAuthor(id);
                else
                    result = PublisherDAO.Instance.DeletePublisher(id);

                if (result)
                {
                    MessageBox.Show("Xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSearch.Clear();
                    ReloadLists();
                }
                else
                    MessageBox.Show("Xóa thất bại. Mục này có thể đang được sách sử dụng.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            ShowItems();
        }

        private void dgvItems_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null || dgvItems.CurrentRow.Cells.Count < 2)
                return;

            object? value = dgvItems.CurrentRow.Cells[1].Value;
            txtName.Text = value == null ? string.Empty : value.ToString() ?? string.Empty;
        }

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchItems();
                e.SuppressKeyPress = true;
            }
        }
    }
}

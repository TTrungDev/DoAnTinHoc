using LibraryManagement.DAO;
using LibraryManagement.DTO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCCategory : UserControl
    {
        private readonly string[][] sampleRows = new string[][]
        {
        };
        public UCCategory()
        {
            InitializeComponent();
            loadcategory();
        }
        private void loadcategory()
        {
            dgvCategory.DataSource = CategoryDAO.Instance.LoadCategoryList();
        }
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                loadcategory();
                return;
            }
            try
            {
                dgvCategory.DataSource = CategoryDAO.Instance.SearchCategories(searchText);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Lỗi tìm kiếm:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
            txtCategoryName.Clear();
            txtDescription.Clear();
            loadcategory();
        }
        private void rowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvCategory.Rows.Count)
            {
                DataGridViewRow row = dgvCategory.Rows[e.RowIndex];
                txtCategoryName.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string caterotyName = txtCategoryName.Text.Trim();
                string Description = txtDescription.Text.Trim();
                if (string.IsNullOrEmpty(caterotyName))
                {
                    MessageBox.Show("Tên thể loại không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if(CategoryDAO.Instance.AddCategory(new DTO.Category { Name = caterotyName, Description = Description }))
                {
                    MessageBox.Show("Thêm thể loại thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadcategory();
                }
                else
                {
                    MessageBox.Show("Thêm thể loại thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Lỗi thêm thể loại:" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(dgvCategory.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int categoryId = Convert.ToInt32(dgvCategory.CurrentRow.Cells["ID"].Value);
            if(MessageBox.Show("Bạn có chắc chắn muốn xóa thể loại này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if(CategoryDAO.Instance.DeleteCategory(categoryId))
                {
                    MessageBox.Show("Xóa thể loại thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadcategory();
                }
                else
                {
                    MessageBox.Show("Xóa thể loại thất bại. Có thể còn sách thuộc thể loại này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                } 
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if(dgvCategory.CurrentCell == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Category category = new Category()
            {
                ID = Convert.ToInt32(dgvCategory.CurrentRow.Cells["ID"].Value),
                Name = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };
            if (MessageBox.Show("Bạn có chắc chắn muốn sửa thể loại này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (CategoryDAO.Instance.UpdateCategory(category))
                {
                    MessageBox.Show("Cập nhật thể loại thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadcategory();
                    txtCategoryName.Clear();
                    txtDescription.Clear();
                }
                else
                {
                    MessageBox.Show("Cập nhật thể loại thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

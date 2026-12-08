using LibraryManagement.DAO;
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
            loadcategory();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

    }
}

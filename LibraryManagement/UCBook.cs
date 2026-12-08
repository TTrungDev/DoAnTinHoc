using LibraryManagement.DAO;
using System;
using System.Drawing;
using System.Windows.Forms;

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
        }
        private void label2_Click(object sender, EventArgs e)
        {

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
        }
    }
}
//Nam mô A Di Đà Phật, code của con xin được bình an, may mắn, thuận lợi, suôn sẻ, không lỗi lầm, không bug, code chạy mượt mà, không crash, không treo máy, code chạy nhanh như chớp, code chạy ổn định, code chạy êm ru như nhạc du dương, code chạy như gió thổi qua cánh đồng lúa chín vàng ươm, code chạy như dòng sông uốn lượn qua những ngọn núi xanh tươi, code chạy như ánh nắng ban mai chiếu rọi trên cánh đồng hoa rực rỡ sắc màu.

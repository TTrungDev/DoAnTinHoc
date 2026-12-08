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
            RefreshRows();
        }
        private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshRows();
        private void btnSearch_Click(object? sender, EventArgs e) => RefreshRows();
        private void RefreshRows()
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
//Nam mô A Di Đà Phật, code của con xin được bình an, may mắn, thuận lợi, suôn sẻ, không lỗi lầm, không bug, code chạy mượt mà, không crash, không treo máy, code chạy nhanh như chớp, code chạy ổn định, code chạy êm ru như nhạc du dương, code chạy như gió thổi qua cánh đồng lúa chín vàng ươm, code chạy như dòng sông uốn lượn qua những ngọn núi xanh tươi, code chạy như ánh nắng ban mai chiếu rọi trên cánh đồng hoa rực rỡ sắc màu.

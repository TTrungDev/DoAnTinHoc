using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormAdmin : Form
    {   
        public FormAdmin()
        {
            InitializeComponent();
            rdoNavHome.Checked = true;
            ucHome1.BringToFront();
        }
        private void rdoNavHome_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavHome.Checked)
                ucHome1.BringToFront();
        }

        private void rdoNavReaders_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavReaders.Checked)
                ucAdminReader1.BringToFront();
        }

        private void rdoNavBooks_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavBooks.Checked)
                ucAdminBook1.BringToFront();
        }

        private void rdoNavBorrow_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavBorrow.Checked)
                ucAdminBorrow1.BringToFront();
        }

        private void rdoNavReports_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavReports.Checked)
                ucAdminReport1.BringToFront();
        }

        private void rdoNavSettings_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavSettings.Checked)
                ucAdminSettings1.BringToFront();
        }
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Đóng trang quản trị?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Close();
        }
    }
}

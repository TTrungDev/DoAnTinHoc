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

        private bool isloggedout = false;

        private void rdoNavHome_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavHome.Checked)
                ucHome1.BringToFront();
        }

        private void rdoNavReaders_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavReaders.Checked)
                ucReader1.BringToFront();
        }

        private void rdoNavBooks_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavBooks.Checked)
                ucBook1.BringToFront();
        }

        private void rdoNavBorrow_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavBorrow.Checked)
                ucBorrowRecord1.BringToFront();
        }

        private void rdoNavStatistical_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavStatistical.Checked)
                ucStatistical1.BringToFront();
        }

        private void rdoNavSettings_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavSettings.Checked)
                ucAdminSettings1.BringToFront();
        }
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Đóng trang quản trị?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                isloggedout = true;
                this.Close();
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!isloggedout)
            {
                Application.Exit();
            }
        }
    }
}

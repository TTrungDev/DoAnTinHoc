using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormReaders : Form
    {
        public FormReaders()
        {
            InitializeComponent();
            rdoNavSearch.Checked = true;
            ucSearchBooks1.BringToFront();
        }
        private bool isloggedout = false;
        private void rdoNavSearch_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavSearch.Checked) ucSearchBooks1.BringToFront();
        }

        private void rdoNavBorrow_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavBorrow.Checked) ucReaderBorrow1.BringToFront();
        }

        private void rdoNavProfile_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoNavProfile.Checked) ucReaderProfile1.BringToFront();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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

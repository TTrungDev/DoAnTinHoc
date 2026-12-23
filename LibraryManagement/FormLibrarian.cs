using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormLibrarian : Form
    {
        public FormLibrarian()
        {
            InitializeComponent();
            rbtnCategory.Checked = true;
            ucCategory1.BringToFront();
        }
        public bool isloggedout = false;
        private void FormLibrarian_Load(object? sender, EventArgs e)
        {
            if (rbtnCategory.Checked) ucCategory1.BringToFront();
        }
        private void rbtnCategory_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnCategory.Checked) ucCategory1.BringToFront();
        }
        private void rbtnBook_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnBook.Checked) ucBook1.BringToFront();
            UCBook uCBook = new UCBook();   
        }
        private void rbtnReader_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnReader.Checked) ucReader1.BringToFront();
        }
        private void rbtnAuPu_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnAuPu.Checked) ucAuthorPublisher1.BringToFront();
        }
        private void rbtnBorrowRecord_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnBorrowRecord.Checked) ucBorrowRecord1.BringToFront();
        }
        private void rbtnReturnRecord_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnReturnRecord.Checked) ucReturnRecord1.BringToFront();
        }
        private void rbtnOverdue_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnOverdue.Checked) ucOverdue1.BringToFront();
        }
        private void rbtnStatistical_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbtnStatistical.Checked) ucStatistical1.BringToFront();
        }
        private void btnLogOut_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Đóng trang thủ thư?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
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

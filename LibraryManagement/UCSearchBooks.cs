using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCSearchBooks : UserControl
    {
        public UCSearchBooks()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            
        }

        private void FilterBooks()
        {
            
        }

        private void btnSearchBook_Click(object? sender, EventArgs e) => FilterBooks();
        private void btnResetSearch_Click(object? sender, EventArgs e)
        {
            txtBookSearch.Clear();
            rdoSearchName.Checked = true;
            FilterBooks();
        }
        private void SearchMode_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked) FilterBooks();
        }
        private void txtBookSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { FilterBooks(); e.SuppressKeyPress = true; }
        }
        private void dgvBooks_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colStatus.Index)
                e.CellStyle.ForeColor = Convert.ToString(e.Value) == "Hết sách" ? Color.FromArgb(201, 74, 68) : Color.FromArgb(45, 120, 75);
        }
    }
}

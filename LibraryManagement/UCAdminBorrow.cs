using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCAdminBorrow : UserControl
    {
        private readonly string[][] sampleRows = new string[][]
        {
        };
        public UCAdminBorrow()
        {
            InitializeComponent();
            RefreshRows();
        }
        private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshRows();
        private void btnSearch_Click(object? sender, EventArgs e) => RefreshRows();
        private void RefreshRows()
        {
            
        }
    }
}

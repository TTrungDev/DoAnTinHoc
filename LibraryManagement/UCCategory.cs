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
            RefreshRows();
        }
        private void btnSearch_Click(object? sender, EventArgs e) => RefreshRows();
        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshRows();
        }
        private void RefreshRows()
        {
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }
    }
}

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

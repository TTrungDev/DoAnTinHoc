using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCAdminReader : UserControl
    {
        private readonly string[][] sampleRows = new string[][]
        {
           
        };
        public UCAdminReader()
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

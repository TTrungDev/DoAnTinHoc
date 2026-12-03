using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCReturnRecord : UserControl
    {
        private readonly string[][] sampleRows = new string[][]
        {
        };
        public UCReturnRecord()
        {
            InitializeComponent();
            RefreshRows();
        }
        private void btnSearch_Click(object? sender, EventArgs e) => RefreshRows();
        private void btnRefresh_Click(object? sender, EventArgs e)
        {
        }
        private void RefreshRows()
        {
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCAdminSettings : UserControl
    {
        public UCAdminSettings()
        {
            InitializeComponent();
        }
        private void btnResetSettings_Click(object? sender, EventArgs e)
        {
            nudMaxBooks.Value = 5;
            nudBorrowDays.Value = 14;
            nudFinePerDay.Value = 5000;
            nudMaxRenew.Value = 2;
        }
    }
}

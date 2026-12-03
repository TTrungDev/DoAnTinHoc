using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class UCReaderProfile : UserControl
    {
        public UCReaderProfile()
        {
            InitializeComponent();
        }

        private void txtDepositAmount_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
                e.Handled = true;
        }

        private void btnDeposit_Click(object? sender, EventArgs e)
        {

        }

        private void lblPersonalTitle_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

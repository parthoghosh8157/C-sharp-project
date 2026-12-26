using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS
{
    public partial class studentFeeManagement : Form
    {
        public studentFeeManagement()
        {
            InitializeComponent();
        }

        private void FeeManagement_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            userSelection.AccountantID = 0;
            userSelection.username = userSelection.Fullname = userSelection.role = "";
            FrmUserSelection f = new FrmUserSelection();
            f.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AccountantProfile a = new AccountantProfile();
            a.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AccountantDashbord a = new AccountantDashbord();
            a.Show();
            this.Hide();
        }
    }
}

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
    public partial class Accouuntant_Login : Form
    {
        public Accouuntant_Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnacclogin_Click(object sender, EventArgs e)
        {
            lvlerrormsg1.Text = lvlerrormsg2.Text = "";
            if(txtuname.Text == "" && txtpass.Text == "")
            {
                lvlerrormsg1.Text = "please enter user name";
                lvlerrormsg2.Text = "please enter password ";
            }
            else if (txtuname.Text == "")
            {
                lvlerrormsg1.Text = "please enter user name";
            }
            else if (txtpass.Text == "")
            {
                lvlerrormsg2.Text = "please enter password ";
            }
            else
            {
                MessageBox.Show("Congratulation,you are signed up");
                
            }
        }

        private void linklvlbacktouser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmUserSelection u = new FrmUserSelection();
            u.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Accountant_Resistration a = new Accountant_Resistration();
            a.Show();
            this.Hide();
        }
    }
}

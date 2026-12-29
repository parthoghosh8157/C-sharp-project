using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace School_Management_System
{

    public partial class Form1 : Form
    {
       

        private string name,pass;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(string name,string pass)
        {
            InitializeComponent();
            this.name = name;
            this.pass= pass;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (txtname.Text == "" && txtpass.Text == "")
            {
                if (txtname.Text == "")
                    lbename.Text = "Please enter name";
                else
                    name = txtname.Text;
                if (txtpass.Text == "")
                    lbepass.Text = "Please enter password";
                else
                    pass = txtpass.Text;
            }
            else if (txtname.Text == name && txtpass.Text == pass)
            {
                lbename.Text = lbepass.Text = "";
                

                Homepage h = new Homepage(name);
                h.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username and password!");
            }
        }

        private void link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Registration r = new Registration();
            r.Show();
            this.Hide();
        }
    }
}

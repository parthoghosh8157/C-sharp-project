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
    public partial class Accountant_Resistration : Form
    {
        private string fullName,phone,userName,email,permanentAddress,
            presentAddress,password,confirmPassword;

        private void errorlvlphone_Click(object sender, EventArgs e)
        {

        }

        private DateTime dob;
        public Accountant_Resistration()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            errorlvlname.Text = errorlvlphone.Text = errorlvluname.Text =  errorlvldob.Text=errorlvlemail.Text = errorlvlperadd.Text = errorlvlpreadd.Text = "";
            if (txtfullname.Text=="")
            {
                errorlvlname.Text = "Enter Full Name";
            }
            else
            {
                fullName = txtfullname.Text;
            }
            if (txtpnumber.Text == "")
            {
                errorlvlphone.Text = "Enter phone number";
            }
            else
            {
                phone=txtfullname.Text;
            }
            if (txtuname.Text == "")
            {
                errorlvluname.Text = "Enter User name";
            }
            else
            {
                userName = txtuname.Text;
            }
            dob = System.Convert.ToDateTime(dateTimePicker1.Text);
            if(dob == DateTime.Today)
            {
                errorlvldob.Text = "Select Date of Birth";
            }
            else
            {

            }
            if (txtemail.Text == "")
            {
                errorlvlemail.Text = "Enter Email Address";
            }
            else
            {
                email = txtemail.Text;
            }
            if (rtxtpreadd.Text == "")
            {
                errorlvlpreadd.Text = "Enter present address";
            }
            else
            {
                presentAddress = rtxtpreadd.Text;
            }
            if (rtxtperadd.Text=="")
            {
                errorlvlperadd.Text = "Enter Permanent address";
            }
            else
            {
                permanentAddress = rtxtperadd.Text;
            }
            if (txtpass.Text=="")
            {
                errorlvlpass.Text = "Enter password";
            }
            else
            {
                password = txtpass.Text;
            }
            if (txtconpass.Text == "")
            {
                errorlvlconpass.Text = "Enter confirm password";
            }
            else
            {
                confirmPassword = txtconpass.Text;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Accouuntant_Login a =new Accouuntant_Login();
            a.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}

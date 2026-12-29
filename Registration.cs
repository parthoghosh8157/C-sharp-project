using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace School_Management_System
{
    public partial class Registration : Form
    {
        private string name = "", email = "", pass = "", gender = "", degree = "", address1 = "", address2 = "", university="";
        private int DesignationID, subject,years,phone;
        private DateTime dob;

        public string ConnectString = @"Data Source=DESKTOP-JQCSLGL\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;";
        public void Connect()
        {
            SqlConnection conn = new SqlConnection(ConnectString);
            conn.Open();
            string query = "INSERT INTO TEACHERS(Name,Email,Password,DOB,Gender,Degree,DesignationID,Address2,University,Subject,Phone,Years) VALUES('" + name + "','" + email + "','" + pass + "','" + dob + "','" + gender + "','" + degree + "','" + DesignationID + "','" + address2 + "','" + university + "','" + subject + "','" + phone + "','" + years + "')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }
        public Registration()
        {
            InitializeComponent();
        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void l1_Click(object sender, EventArgs e)
        {

        }

        private void lblpn_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblname.Text = lbldob.Text = lblemail.Text =
    lblgender.Text = lblpn.Text = lbladd1.Text = lbladd2.Text =
    lblhd.Text = lbluniversity.Text = lblsubject.Text =
    lblyears.Text = lbldesignation.Text = lblpass.Text = "";

            if (txbname.Text == "")
                lblname.Text = "Please enter name";
            else
                name = txbname.Text;
            dob = Convert.ToDateTime(dateTimePicker1.Text);

            if (dob >= DateTime.Today)
                lbldob.Text = "Invalid date of birth";
            if (txbemail.Text == "")
                lblemail.Text = "Please enter email";
            else
                email = txbemail.Text;
            if (rbmale.Checked == false && rbfemale.Checked == false)
            {
                lblgender.Text = "Please select gender";
            }
            else
            {
                if (rbmale.Checked)
                    gender = "Male";
                else
                    gender = "Female";
            }
            if (txbpn.Text == "")
            {
                lblpn.Text = "Please enter ur phone number";
            }
            else if (int.TryParse(txbpn.Text, out phone) == false)
            {
                lblpn.Text = "Please enter numbers";
            }
            else if (phone < 0)
            {
                lblpn.Text = "Invalid";
            }
            else
            {
                phone = Convert.ToInt32(txbpn.Text);
            }
            if (rtb1.Text == "")
                lbladd1.Text = "Please enter permanent address";
            else
                address1 = rtb1.Text;
            if (rtb2.Text == "")
                lbladd2.Text = "Please enter present address";
            else
                address2 = rtb2.Text;
            if (cb1.Checked == false && cb2.Checked == false && cb3.Checked == false && cb4.Checked == false &&  cb5.Checked == false)
            {
                lblhd.Text = "Please select degree";
            }
            else
            {
                if (cb1.Checked)
                    degree = "SSC";

                if (cb2.Checked)
                    degree += ",HSC";

                if (cb3.Checked)
                    degree += ",BSC";

                if (cb4.Checked)
                    degree += ",MSC";

                if (cb5.Checked)
                    degree += ",PHD";
            }
            if (txbuniversity.Text == "")
                lbluniversity.Text = "Please enter university";
            else
                university = txbuniversity.Text;
            if (comb2.Text == "")
                lblsubject.Text = "Please enter subject";
            else
            {
                if (comb2.Text == "BANGLA")
                    subject = 1;
                else if (comb2.Text == "ENGLISH")
                    subject = 2;
                else if (comb2.Text == "MATH")
                    subject = 3;
                else if (comb2.Text == "SCIENCE")
                    subject = 4;
                else if (comb2.Text == "HISTORY")
                    subject = 5;
                else if (comb2.Text == "RELIGION")
                    subject = 6;
            }
            if (comb1.Text == "")
                lbldesignation.Text = "Please select designation";
            else
            {
                    if (comb1.Text == "Head Teacher")
                        DesignationID = 1;
                    else if (comb1.Text == "Senior Teacher")
                        DesignationID = 2;
                    else if (comb1.Text == "Assistant Teacher")
                        DesignationID = 3;
            }
            if (txbexp.Text == "")
            {
                lblyears.Text = "Please enter experience";
            }
            else if (int.TryParse(txbexp.Text, out years) == false)
            {
                lblyears.Text = "Please enter numbers only";
            }
            else if (years < 0)
            {
                lblyears.Text = "Invalid experience";
            }
            else
            {
                years = Convert.ToInt32(txbexp.Text);
            }
            if (txbpass.Text == "")
                lblpass.Text = "Please enter password";
            else
                pass = txbpass.Text;
            if (lblname.Text == "" && lbldob.Text == "" &&
       lblemail.Text == "" && lblgender.Text == "" && lblgender.Text == "" &&
       lblpn.Text == "" && lbladd1.Text == "" &&
       lbladd2.Text == "" && lblhd.Text == "" &&
       lbluniversity.Text == "" && lblsubject.Text == "" &&
       lblyears.Text == "" && lbldesignation.Text == "" &&
       lblpass.Text == "")
            {
                MessageBox.Show("Registration Successful");
                Connect();
                Form1 f=new Form1(name,pass);
                f.Show();
                this.Hide();
                

            }
            
        }
    }
}

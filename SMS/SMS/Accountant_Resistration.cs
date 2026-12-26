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
using System.Xml.Schema;

namespace SMS
{
    public partial class Accountant_Resistration : Form
    {
        private void connection()
        {
            using (SqlConnection conn = new SqlConnection(@"Data Source=ASUS_TUF_A15\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;"))
            {
                conn.Open();

                string query = @"INSERT INTO ACCOUNTANT(FullName, PhoneNumber, Username, DOB, Email,PresentAddress, PermanentAddress, Gender, PasswordHash)VALUES(@name, @phone, @username, @dob, @email,@preadd, @peradd, @gender, @password);SELECT CAST(SCOPE_IDENTITY() AS INT);";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@username", userName);
                cmd.Parameters.AddWithValue("@dob", dob);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@preadd", presentAddress);
                cmd.Parameters.AddWithValue("@peradd", permanentAddress);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@password", password);
                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                MessageBox.Show("Registration Successful!\n\n" + "Your Accountant ID is: " + newID +"\nYour Password is: " + password,"Registration");
            }
        }
        private string fullName,phone,userName,email,permanentAddress,
            presentAddress,password,confirmPassword,gender;
        private DateTime dob;

        private void errorlvlphone_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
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
                errorlvlname.Text = "*";
            }
            else
            {
                fullName = txtfullname.Text;
            }
            if (txtpnumber.Text == "")
            {
                errorlvlphone.Text = "*";
            }
            else
            {
                phone=txtfullname.Text;
            }
            if (txtuname.Text == "")
            {
                errorlvluname.Text = "*";
            }
            else
            {
                userName = txtuname.Text;
            }
            dob = System.Convert.ToDateTime(dateTimePicker1.Text);
            if(dob == DateTime.Today)
            {
                errorlvldob.Text = "*";
            }
            else
            {

            }
            if (txtemail.Text == "")
            {
                errorlvlemail.Text = "*";
            }
            else
            {
                email = txtemail.Text;
            }
            if (rtxtpreadd.Text == "")
            {
                errorlvlpreadd.Text = "*";
            }
            else
            {
                presentAddress = rtxtpreadd.Text;
            }
            if (rtxtperadd.Text=="")
            {
                errorlvlperadd.Text = "*";
            }
            else
            {
                permanentAddress = rtxtperadd.Text;
            }
            if (txtpass.Text == "")
            {
                errorlvlpass.Text = "*";
            }
            else
            {
                password = txtpass.Text;
            }
            if (rbmail.Checked == false && rbfemail.Checked== false && rbother.Checked==false) 
            {
                errorlvlgender.Text = "*";
            }
            else
            {
                if (rbmail.Checked == true)
                {
                    gender = "Male";
                }
                else if(rbfemail.Checked == true)
                {
                    gender = "Femail";
                }
                else
                {
                    gender = "Other";
                }
                
                connection();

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

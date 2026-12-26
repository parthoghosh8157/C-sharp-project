using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SMS
{
    public partial class AccountantProfile : Form
    {
        private string name, phone, username,password,email,id;
        private void connection(int accountantID)
        {
            using (SqlConnection conn = new SqlConnection(
                @"Data Source=ASUS_TUF_A15\SQLEXPRESS;
        Initial Catalog=SMSDB;
        Integrated Security=True;"))
            {
                conn.Open();

                string query = @"SELECT * FROM ACCOUNTANT
                         WHERE AccountantID = @id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", accountantID);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtboxid.Text = reader["AccountantID"].ToString();
                    txtboxfullname.Text = reader["FullName"].ToString();
                    txtboxuname.Text = reader["Username"].ToString();
                    txtboxemail.Text = reader["Email"].ToString();
                    txtboxpnumber.Text = reader["PhoneNumber"].ToString();
                    txtboxpass.Text = reader["PasswordHash"].ToString();
                }
                else
                {
                    MessageBox.Show("Accountant Not Found!");
                }

                reader.Close();
            }
        }
        public AccountantProfile()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AccountantDashbord a = new AccountantDashbord();
            a.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            connection(userSelection.AccountantID);
            lvlaccountantname.Text=txtboxfullname.Text;
            lvltitle.Text = "Accountant";
        }

        private void btnsavechanges_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(
       @"Data Source=ASUS_TUF_A15\SQLEXPRESS;
        Initial Catalog=SMSDB;
        Integrated Security=True;");

            conn.Open();

            string query = @"UPDATE ACCOUNTANT SET
                     FullName = @name,
                     Username = @username,
                     PhoneNumber = @phone,
                     Email = @email,
                     PasswordHash = @password
                     WHERE AccountantID = @id";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", userSelection.AccountantID);
            cmd.Parameters.AddWithValue("@name", txtboxfullname.Text);
            cmd.Parameters.AddWithValue("@username", txtboxuname.Text);
            cmd.Parameters.AddWithValue("@phone", txtboxpnumber.Text);
            cmd.Parameters.AddWithValue("@email", txtboxemail.Text);
            cmd.Parameters.AddWithValue("@password", txtboxpass.Text);

            int result = cmd.ExecuteNonQuery();

            if (result > 0)
            {
                MessageBox.Show("Profile Updated Successfully!");
            }
            else
            {
                MessageBox.Show("Update Failed!");
            }

            conn.Close();
            cmd.Dispose();
            conn.Dispose();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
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

        private void button5_Click(object sender, EventArgs e)
        {
            studentFeeManagement s = new studentFeeManagement();
            s.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }
    }
}

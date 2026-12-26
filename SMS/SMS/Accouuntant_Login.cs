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

namespace SMS
{
    public partial class Accouuntant_Login : Form
    {
        private void connection()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=ASUS_TUF_A15\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;");
            conn.Open();
            id = txtid.Text;
            password = txtpass.Text;
            string query = @"SELECT AccountantID, Username, FullName, PasswordHash FROM dbo.Accountant WHERE AccountantID = @id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string dbpassword = dr["PasswordHash"].ToString();

                if (password == dbpassword)
                {
                    userSelection.AccountantID = Convert.ToInt32(dr["AccountantID"]);
                    userSelection.username = dr["Username"].ToString();
                    userSelection.Fullname = dr["FullName"].ToString();
                    userSelection.role = "Accountant";
                    MessageBox.Show("Login Successful!");
                    AccountantDashbord a = new AccountantDashbord();
                    a.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong Password");
                }
            }
            else
            {
                MessageBox.Show("Accountant ID Not Found");
            }

            dr.Close();
            conn.Close();
        }
        private string id,password;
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
            if(txtid.Text == "" && txtpass.Text == "")
            {
                lvlerrormsg1.Text = "please enter user name";
                lvlerrormsg2.Text = "please enter password ";
            }
            else if (txtid.Text == "")
            {
                lvlerrormsg1.Text = "please enter user name";
            }
            else if (txtpass.Text == "")
            {
                lvlerrormsg2.Text = "please enter password ";
            }
            else
            {
                connection();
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

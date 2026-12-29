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

namespace School_Management_System
{
    public partial class Salary : Form
    {
        public string connectionString = @"Data Source=DESKTOP-JQCSLGL\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;";

        private void Connect()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "INSERT INTO Accountant(PaymentDate,Amount,Status) VALUES('7/11/2026',1000,'Paid')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }
        public Salary()
        {
            InitializeComponent();
        }
        private void Refresh()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "SELECT PaymentDate,Amount,Status FROM Accountant";

            SqlCommand cmd = new SqlCommand(query, con);


            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["PaymentDate"].ToString(), reader["Amount"].ToString(), reader["Status"].ToString());
            }
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Homepage h = new Homepage();
            h.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnview_Click(object sender, EventArgs e)
        {
            Connect();
            Refresh();
        }
    }
}

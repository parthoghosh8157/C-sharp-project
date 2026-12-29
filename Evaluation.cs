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
    public partial class Evaluation : Form
    {
        public string connectionString = @"Data Source=DESKTOP-JQCSLGL\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;";

        private void Connect()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "INSERT INTO Student(Subject,Midterm,Finalterm,Total) VALUES('bangla',100,100,200)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }
        public Evaluation()
        {
            InitializeComponent();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Homepage h = new Homepage();
            h.Show();
            this.Hide();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txn.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txm.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txf.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txt.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

        }
        public void fresh() {
            
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "SELECT Subject, Midterm, Finalterm, Total FROM Student";

            SqlCommand cmd = new SqlCommand(query, con);


            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["Subject"].ToString(), reader["Midterm"].ToString(), reader["Finalterm"].ToString(), reader["Total"].ToString());
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Connect();
         fresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "UPDATE Student SET Subject='" + txn.Text + "',Midterm='" + txm.Text + "',Finalterm='" + txf.Text + "',Total='"+txt.Text+"'";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            fresh();
        }
    }
}

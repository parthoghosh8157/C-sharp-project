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
    public partial class Activity : Form
    {
        public string connectionString = @"Data Source=DESKTOP-JQCSLGL\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;";
        public Activity()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Connect()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "INSERT INTO Notice(Title,Date,Attachment) VALUES('Mid-Term Exam Routine','12/12/2026','Link here')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }
        private void Connect2()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "INSERT INTO Leave(LeaveType,FromDate,ToDate,Reason,Status) VALUES('Sick Leave','12/12/2026','1/1/2026','I  was not sick','Not approve')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }

        public void Refresh()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "SELECT NoticeID, Title, Date, Attachment FROM Notice";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["NoticeID"].ToString(),reader["Title"].ToString(),Convert.ToDateTime(reader["Date"]).ToString("dd-MM-yyyy"),reader["Attachment"].ToString());
            }
        }

        public void show()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "SELECT LeaveType, FromDate,ToDate,Reason,Status FROM Leave";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dataGridView2.Rows.Add(reader["LeaveType"].ToString(),Convert.ToDateTime(reader["FromDate"]).ToString("dd-MM-yyyy"), Convert.ToDateTime(reader["ToDate"]).ToString("dd-MM-yyyy"), reader["Reason"].ToString(), reader["Status"].ToString());
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            richTextBox1.Text=row.Cells[3].Value.ToString();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnshw_Click(object sender, EventArgs e)
        {
            Connect();
            Refresh();
        }

        private void btnshowapp_Click(object sender, EventArgs e)
        {
            Connect2();
            show();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "UPDATE Leave SET LeaveType='" + txblt.Text + "',Status='" + txbs.Text + "' Where LeaveID=1";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            show();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow r = dataGridView2.Rows[e.RowIndex];
            txblt.Text = r.Cells[4].Value.ToString();
            txbs.Text = r.Cells[5].Value.ToString();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

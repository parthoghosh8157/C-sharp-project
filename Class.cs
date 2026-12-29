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

namespace School_Management_System
{
    public partial class Class : Form
    {
        public string connectionString = @"Data Source=DESKTOP-JQCSLGL\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;";

        private void Connect()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "INSERT INTO Schedule(Day,Time,Subject,Room,TeacherID) VALUES('Sunday','9pm','Bangla','205',1)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }
        private void Refresh()
        {
            SqlConnection con = new SqlConnection(connectionString);
             con.Open();
             string query = "SELECT Day, Time, Subject, Room FROM Schedule";

            SqlCommand cmd = new SqlCommand(query, con);
                    

            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                            {
                                dataGridView1.Rows.Add(reader["Day"].ToString(),reader["Time"].ToString(),reader["Subject"].ToString(),reader["Room"].ToString());
                            }
        }
            
        
        public Class()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Homepage h = new Homepage();
            h.Show();
            this.Hide();
        }

        private void btnview_Click(object sender, EventArgs e)
        {
            Connect();
 
            Refresh();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
    
        }
        
    }
}

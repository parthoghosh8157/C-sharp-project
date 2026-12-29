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
    public partial class Profile : Form
    {
        private string name;
        public Profile()
        {
            InitializeComponent();
        }
        public Profile(string name)
        {
            InitializeComponent();
            this.name = name;
        }
        public string ConnectString = @"Data Source=DESKTOP-JQCSLGL\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;";
        private void Refresh()
        {

            SqlConnection conn = new SqlConnection(ConnectString);
            conn.Open();
            string query = "SeLECT * FROM Teachers";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adp.Fill(ds);
            DataTable dt = ds.Tables[0];
            dataGridView1.DataSource = dt;
            dataGridView1.AutoGenerateColumns = true;
            txbname.Text = txbemail.Text = txbpn.Text = "";
            richTextBox1.Text = "";
        }
        private void Profile_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Homepage h = new Homepage();
            h.Show();
            this.Hide();
        }

        private void btnCngPass_Click(object sender, EventArgs e)
        {
            if (txbnpass.Text == "" && txbnpass.Text != txbcpass.Text)
            {
                MessageBox.Show("New password is empty or does not match");
            }
            if (txbnpass.Text == txbcpass.Text)
            {
                SqlConnection conn = new SqlConnection(ConnectString);
                conn.Open();
                string query = "UPDATE Teachers SET Password='" + txbnpass.Text + "' WHERE TeacherID='" + txbtid.Text + "' AND Password='" + txbppass.Text + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Refresh();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ConnectString);
            conn.Open();
            
            string query = "UPDATE TEACHERS SET Name='" + txbname.Text + "',Email='" + txbemail.Text + "',Phone='" + txbpn.Text +"',Address2='" + richTextBox1.Text + "' WHERE TeacherID='" + txbtid.Text+"'";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            Refresh();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txbtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txbname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txbemail.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txbpn.Text = dataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
            richTextBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txbname_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}

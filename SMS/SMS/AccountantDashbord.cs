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
    public partial class AccountantDashbord : Form
    {
        private decimal connection(string query)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=ASUS_TUF_A15\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;");
            conn.Open();
            SqlCommand cmd = new SqlCommand(query,conn);
            object a = cmd.ExecuteScalar();
            return Convert.ToDecimal(a);
        }
        private void LoadDashboard()
        {
            decimal collected = connection("SELECT ISNULL(SUM(Amount),0) FROM dbo.FeePayment");
            decimal due = connection(@"SELECT ISNULL(SUM(CASE WHEN sf.Amount - ISNULL(p.PaidAmount,0) > 0 THEN sf.Amount - ISNULL(p.PaidAmount,0) ELSE 0 END ),0) FROM dbo.StudentFee sf LEFT JOIN (SELECT StudentFeeID,SUM(Amount) AS PaidAmount FROM dbo.FeePayment GROUP BY StudentFeeID) p ON sf.StudentFeeID = p.StudentFeeID");
            decimal income = connection("SELECT ISNULL(SUM(Amount),0) FROM dbo.OtherIncome");
            decimal expense = connection(@"SELECT (SELECT ISNULL(SUM(Amount),0) FROM dbo.Expense)+(SELECT ISNULL(SUM(Amount),0) FROM dbo.Salary)");
            lblTotalCollected.Text = collected.ToString("N2");
            lblTotalDue.Text = due.ToString("N2");
            lblTotalIncome.Text = income.ToString("N2");
            lblTotalExpense.Text = expense.ToString("N2");
        }
        private void RecentFeeCollection()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=ASUS_TUF_A15\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;");
            conn.Open();
            string query = @"SELECT TOP 10 s.FullName AS [Student Name],c.ClassName AS [Class],fp.Amount AS [Amount],CASE WHEN paid.TotalPaid >= sf.Amount THEN 'Paid'ELSE 'Partial' END AS [Status] FROM FeePayment fp INNER JOIN StudentFee sf
                ON fp.StudentFeeID = sf.StudentFeeID INNER JOIN Student s ON sf.StudentID = s.StudentID INNER JOIN Classes c ON s.ClassID = c.ClassID INNER JOIN (SELECT StudentFeeID,SUM(Amount) AS TotalPaid FROM FeePayment GROUP BY StudentFeeID ) paid ON sf.StudentFeeID = paid.StudentFeeID ORDER BY fp.PaymentDate DESC,fp.PaymentID DESC";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
        }
        public AccountantDashbord()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            studentFeeManagement a = new studentFeeManagement();
            a.Show();
            this.Hide();
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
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

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void tlpsummary_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            RecentFeeCollection();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            AccountantProfile a = new AccountantProfile();
            a.Show();
            this.Hide();
        }

       
        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            studentFeeManagement a = new studentFeeManagement();
            a.Show();
            this.Hide();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            studentFeeManagement s = new studentFeeManagement();
            s.Show();
            this.Hide();
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            string className = "";

            if (rbclass6.Checked)
                className = "Class 6";

            else if (rbclass7.Checked)
                className = "Class 7";

            else if (rbclass8.Checked)
                className = "Class 8";

            else if (rbclass9.Checked)
                className = "Class 9";

            else if (rbclass10.Checked)
                className = "Class 10";

            if (className == "")
            {
                MessageBox.Show("Please Select a Class");
                return;
            }
            decimal amount;
            
            if (!decimal.TryParse(txtboxamount.Text, out amount)
                || amount <= 0)
            {
                MessageBox.Show("Please Enter a Valid Amount");
                return;
            }
            using (SqlConnection conn = new SqlConnection(
                @"Data Source=ASUS_TUF_A15\SQLEXPRESS;Initial Catalog=SMSDB;Integrated Security=True;"))
            {
                conn.Open();
                string query1 = "SELECT FeeTypeID FROM FeeType WHERE FeeName = 'Tuition Fee'";

                SqlCommand cmd1 = new SqlCommand(query1, conn);
                object feeResult = cmd1.ExecuteScalar();
                if (feeResult == null)
                {
                    MessageBox.Show("Tuition Fee Type Not Found");
                    return;
                }
                int feeTypeID = Convert.ToInt32(feeResult);
                string query2 = @"UPDATE t SET t.Amount = @amount FROM TuitionFee t INNER JOIN Classes c ON t.ClassID = c.ClassID WHERE c.ClassName = @className AND t.FeeTypeID = @feeTypeID AND t.EffectiveFrom = @date;INSERT INTO TuitionFee(ClassID, FeeTypeID, Amount, EffectiveFrom)SELECT c.ClassID, @feeTypeID, @amount, @date FROM Classes c WHERE c.ClassName = @className AND NOT EXISTS ( SELECT 1 FROM TuitionFee t WHERE t.ClassID = c.ClassID AND t.FeeTypeID = @feeTypeID AND t.EffectiveFrom = @date);";
                SqlCommand cmd2 = new SqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@className", className);
                cmd2.Parameters.AddWithValue("@feeTypeID", feeTypeID);
                cmd2.Parameters.AddWithValue("@amount", amount);
                cmd2.Parameters.AddWithValue("@date", DateTime.Today);
                int result = cmd2.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Tuition Fee Successfully Set!");
                    txtboxamount.Clear();
                }
                else
                {
                    MessageBox.Show("Class Not Found!");
                }
            }
        }
    }
    
}

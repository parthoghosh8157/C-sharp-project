using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System
{
    public partial class Homepage : Form
    {
        private string name;
        public Homepage()
        {
            InitializeComponent();
        }
        public Homepage(string name)
        {
            InitializeComponent();
            this.name = name;
            lbwelcome.Text = "Welcome " + name + "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Assignment a =new Assignment();
            a.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click_1(object sender, EventArgs e)
        {

        }

        private void lbwelcome_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Class c=new Class();
            c.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Evaluation v=new Evaluation();
            v.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Activity y=new Activity();
            y.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Salary s=new Salary();
            s.Show();
            this.Hide();
        }
    }
}

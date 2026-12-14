using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace moskv
{
    public partial class tovaroved : Form
    {
        public tovaroved()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dobavlenie_tovara dt = new dobavlenie_tovara();
            dt.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            uchet_zakazov uz = new uchet_zakazov();
            uz.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Close();
        }

        private void tovaroved_Load(object sender, EventArgs e)
        {
            SessionManager.Start(this);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new WriteOffForm().Show();
            this.Hide();
        }
    }
}

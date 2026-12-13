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
    public partial class admin : Form
    {
        public admin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            add_polzovanelcs pol = new add_polzovanelcs();
            pol.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            adm_categorycs cat = new adm_categorycs();
            cat.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            spec_vozm sv = new spec_vozm();
            sv.Show();
            this.Hide();
        }

        private void admin_Load(object sender, EventArgs e)
        {
            SessionManager.Start(this);
        }
    }
}

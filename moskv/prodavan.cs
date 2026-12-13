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
    public partial class prodavan : Form
    {
        public prodavan()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            prosmotr_tovarov pt = new prosmotr_tovarov();
            pt.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            klienti kl = new klienti();
            kl.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            noviy_zakaz nz = new noviy_zakaz();
            nz.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            uchet_zakazov uz = new uchet_zakazov();
            uz.Show();
            this.Close();
        }

        private void prodavan_Load(object sender, EventArgs e)
        {
            SessionManager.Start(this);
        }
    }
}

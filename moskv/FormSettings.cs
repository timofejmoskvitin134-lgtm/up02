using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class FormSettings : Form
    {
        public FormSettings()
        {
            InitializeComponent();
            textBox3.PasswordChar = '*';
            numericUpDownIdle.Value = Properties.Settings.Default.IdleTimeout > 0
    ? Properties.Settings.Default.IdleTimeout
    : 30;
        }

            private void button1_Click(object sender, EventArgs e)
            {
            Properties.Settings.Default.IdleTimeout = (int)numericUpDownIdle.Value;
            Properties.Settings.Default.DbHost = textBox1.Text;
                Properties.Settings.Default.DbUser = textBox2.Text;
                Properties.Settings.Default.DbPass = textBox3.Text;
                Properties.Settings.Default.Save();

                string connStr = $"Server={textBox1.Text};Port=3306;Uid={textBox2.Text};Pwd={textBox3.Text};CharSet=utf8mb4;";
                try
                {
                    using (var conn = new MySqlConnection(connStr)) { conn.Open(); }
                    MessageBox.Show("Подключение успешно!", "Успех");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения: " + ex.Message, "Ошибка");
                }
            }

        
    }
}
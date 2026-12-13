using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class WriteOffForm : Form
    {
        private const string ConnectionString =
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
        private int _lastWriteOffId = 0;

        public WriteOffForm()
        {
            InitializeComponent();
            LoadProducts();
            comboBox2.Items.AddRange(new[] { "Брак", "Порча", "Истечение срока годности", "Кража" });
            comboBox2.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                var adapter = new MySqlDataAdapter("SELECT ProductArticleNumber, ProductName, ProductQuantityInStock FROM products", conn);
                var table = new DataTable();
                adapter.Fill(table);
                comboBox1.DataSource = table;
                comboBox1.DisplayMember = "ProductName";
                comboBox1.ValueMember = "ProductArticleNumber";
            }
        }

        private void buttonWriteOff_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null) return;
            string article = comboBox1.SelectedValue.ToString();
            int qty = (int)numericUpDown1.Value;
            string reason = comboBox2.Text;

            if (qty <= 0) { MessageBox.Show("Укажите количество"); return; }

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    decimal cost = 0; int stock = 0;

                    using (var cmd = new MySqlCommand("SELECT ProductCost, ProductQuantityInStock FROM products WHERE ProductArticleNumber=@a", conn))
                    {
                        cmd.Parameters.AddWithValue("@a", article);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read()) { cost = r.GetDecimal(0); stock = r.GetInt32(1); }
                        }
                    }

                    if (stock < qty) { MessageBox.Show("Недостаточно товара на складе!"); return; }
                    decimal total = cost * qty;

                    using (var cmd = new MySqlCommand("INSERT INTO WriteOff (UserID, Reason, TotalCost) VALUES (@u, @r, @c); SELECT LAST_INSERT_ID();", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", CurrentUser.UserID);
                        cmd.Parameters.AddWithValue("@r", reason);
                        cmd.Parameters.AddWithValue("@c", total);
                        _lastWriteOffId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (var cmd = new MySqlCommand("INSERT INTO WriteOffDetail (WriteOffID, ProductArticleNumber, Quantity, Cost) VALUES (@id, @a, @q, @c)", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _lastWriteOffId);
                        cmd.Parameters.AddWithValue("@a", article);
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.Parameters.AddWithValue("@c", total);
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new MySqlCommand("UPDATE products SET ProductQuantityInStock = ProductQuantityInStock - @q WHERE ProductArticleNumber=@a", conn))
                    {
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.Parameters.AddWithValue("@a", article);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Товар успешно списан!", "Успех");
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void buttonPrintAct_Click(object sender, EventArgs e)
        {
            if (_lastWriteOffId == 0) { MessageBox.Show("Сначала спишите товар."); return; }

            string html = "<html><body style='font-family:Arial;'><h2>АКТ О СПИСАНИИ ТОВАРОВ</h2>";
            html += $"<p>Акт №{_lastWriteOffId} от {DateTime.Now:dd.MM.yyyy}</p>";
            html += "<table border='1' cellpadding='5' style='border-collapse:collapse; width:100%;'><tr><th>Товар</th><th>Кол-во</th><th>Сумма</th></tr>";

            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"SELECT p.ProductName, d.Quantity, d.Cost FROM WriteOffDetail d 
                               JOIN products p ON d.ProductArticleNumber = p.ProductArticleNumber 
                               WHERE d.WriteOffID = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", _lastWriteOffId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            html += $"<tr><td>{r.GetString(0)}</td><td>{r.GetInt32(1)}</td><td>{r.GetDecimal(2)} руб.</td></tr>";
                    }
                }
            }
            html += "</table></body></html>";

            SaveFileDialog sfd = new SaveFileDialog { Filter = "Word|*.doc", FileName = $"Акт_списания_{_lastWriteOffId}.doc" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, html, System.Text.Encoding.UTF8);
                System.Diagnostics.Process.Start(sfd.FileName);
            }
        }
    }
}
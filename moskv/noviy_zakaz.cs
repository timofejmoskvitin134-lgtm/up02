using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class noviy_zakaz : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b

        private bool _loaded;
        private DataTable _cartTable;

        public noviy_zakaz()
        {
            InitializeComponent();
            Load += noviy_zakaz_Load;
            FormClosing += (s, ev) => SyncCartWithGlobal();
        }

        private void noviy_zakaz_Load(object sender, EventArgs e)
        {

            if (label21 != null) label21.Text = CurrentUser.FullName;
            if (label20 != null) label20.Text = CurrentUser.Role;

            if (_loaded) return;
            _loaded = true;

            // === КОНТРОЛЬ ВВОДА ===
            if (textBox1 != null)
            {
                textBox1.MaxLength = 50;
                textBox1.KeyPress += (s, ev) => {
                    if (char.IsControl(ev.KeyChar)) return;
                    if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[А-Яа-яЁё\s\-]")) ev.Handled = true;
                };
            }

            if (comboBox1 != null) comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox2 != null) comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.DataBindingComplete += (s, ev) => { dataGridView1.ClearSelection(); dataGridView1.CurrentCell = null; };

            dataGridView2.RowHeadersVisible = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.DataBindingComplete += (s, ev) => { dataGridView2.ClearSelection(); dataGridView2.CurrentCell = null; };

            _cartTable = new DataTable();
            _cartTable.Columns.Add("Артикул", typeof(string));
            _cartTable.Columns.Add("Наименование", typeof(string));
            _cartTable.Columns.Add("Цена", typeof(decimal));
            _cartTable.Columns.Add("Количество", typeof(int));
            _cartTable.Columns.Add("Стоимость", typeof(decimal));
            dataGridView2.DataSource = _cartTable;

            foreach (var item in GlobalCart.Items)
                _cartTable.Rows.Add(item.Article, item.Name, item.Cost, item.Quantity, item.Total);

            LoadClients();
            LoadCategories();

            if (domainUpDown1 != null)
            {
                domainUpDown1.Items.Clear();
                for (int i = 1; i <= 99; i++) domainUpDown1.Items.Add(i.ToString());
                domainUpDown1.SelectedIndex = 0;
            }

            if (textBox1 != null) textBox1.TextChanged += (s, ev) => LoadProducts();
            if (comboBox2 != null) comboBox2.SelectedIndexChanged += (s, ev) => LoadProducts();

            dataGridView1.CellClick += DataGridView1_CellClick;

            LoadProducts();
            UpdateTotal();

            if (label1 != null) label1.Text = "Новый";
            if (label5 != null) label5.Text = DateTime.Now.ToString("dd.MM.yyyy");

            if (GlobalCart.SelectedClientID > 0) comboBox1.SelectedValue = GlobalCart.SelectedClientID;
            else comboBox1.SelectedIndex = -1;

            BeginInvoke(new Action(() =>
            {
                dataGridView1.ClearSelection(); dataGridView1.CurrentCell = null;
                dataGridView2.ClearSelection(); dataGridView2.CurrentCell = null;
            }));
        }

        private void LoadClients()
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var adapter = new MySqlDataAdapter("SELECT ClientID, ClientFullName FROM Client ORDER BY ClientFullName", conn))
                    {
                        var t = new DataTable();
                        adapter.Fill(t);
                        comboBox1.DataSource = t;
                        comboBox1.DisplayMember = "ClientFullName";
                        comboBox1.ValueMember = "ClientID";
                        comboBox1.SelectedIndex = -1;
                    }
                }

                comboBox1.SelectedIndexChanged += (s, ev) =>
                {
                    if (comboBox1.SelectedValue == null || !(comboBox1.SelectedValue is int)) return;
                    GlobalCart.SelectedClientID = (int)comboBox1.SelectedValue;
                    GlobalCart.SelectedClientName = comboBox1.Text;

                    try
                    {
                        using (var conn = new MySqlConnection(ConnectionString))
                        {
                            conn.Open();
                            using (var cmd = new MySqlCommand("SELECT ClientPhone FROM Client WHERE ClientID = @id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", comboBox1.SelectedValue);
                                var result = cmd.ExecuteScalar();
                                if (label7 != null) label7.Text = (result != null && result != DBNull.Value) ? result.ToString() : "—";
                            }
                        }
                    }
                    catch { }
                };
            }
            catch (Exception ex) { MessageBox.Show("Ошибка клиентов: " + ex.Message); }
        }

        private void LoadCategories()
        {
            if (comboBox2 == null) return;
            try
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Все категории");
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT CategoryName FROM Category ORDER BY CategoryName", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) comboBox2.Items.Add(reader["CategoryName"].ToString());
                    }
                }
                comboBox2.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка категорий: " + ex.Message); }
        }

        private void LoadProducts()
        {
            string search = textBox1?.Text.Trim() ?? "";
            string category = comboBox2?.SelectedItem?.ToString() ?? "Все категории";

            string sql = @"SELECT p.ProductArticleNumber AS 'Артикул', 
                                  p.ProductName AS 'Наименование', 
                                  p.ProductCost AS 'Цена', 
                                  p.ProductDiscountAmount AS 'Скидка, %',
                                  p.ProductQuantityInStock AS 'Остаток', 
                                  c.CategoryName AS 'Категория'
                           FROM products p 
                           LEFT JOIN Category c ON p.CategoryID = c.CategoryID 
                           WHERE 1=1";

            if (!string.IsNullOrEmpty(search)) sql += " AND p.ProductName LIKE @s";
            if (category != "Все категории" && !string.IsNullOrEmpty(category)) sql += " AND c.CategoryName = @cat";
            sql += " ORDER BY p.ProductName";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var adapter = new MySqlDataAdapter(sql, conn))
                {
                    if (!string.IsNullOrEmpty(search)) adapter.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");
                    if (category != "Все категории" && !string.IsNullOrEmpty(category)) adapter.SelectCommand.Parameters.AddWithValue("@cat", category);

                    var t = new DataTable();
                    adapter.Fill(t);
                    dataGridView1.DataSource = t;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки товаров: " + ex.Message); }
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string article = dataGridView1.Rows[e.RowIndex].Cells["Артикул"].Value?.ToString();
            if (string.IsNullOrEmpty(article)) return;

            if (pictureBox1 != null) pictureBox1.Image = null;
            if (richTextBox1 != null) richTextBox1.Text = "";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT ProductDescription, ProductPhoto FROM products WHERE ProductArticleNumber=@a", conn))
                    {
                        cmd.Parameters.AddWithValue("@a", article);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (richTextBox1 != null) richTextBox1.Text = reader.IsDBNull(0) ? "" : reader.GetString(0);
                                string photo = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                if (pictureBox1 != null && !string.IsNullOrEmpty(photo))
                                {
                                    string path = Path.Combine(Application.StartupPath, "Images", photo);
                                    if (File.Exists(path))
                                    {
                                        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                                            pictureBox1.Image = Image.FromStream(fs);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void SyncCartWithGlobal()
        {
            GlobalCart.Items.Clear();
            foreach (DataRow row in _cartTable.Rows)
            {
                GlobalCart.Items.Add(new CartItem
                {
                    Article = row["Артикул"].ToString(),
                    Name = row["Наименование"].ToString(),
                    Cost = Convert.ToDecimal(row["Цена"]),
                    Quantity = Convert.ToInt32(row["Количество"])
                });
            }
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            var row = dataGridView1.CurrentRow;
            string article = row.Cells["Артикул"].Value?.ToString();
            string name = row.Cells["Наименование"].Value?.ToString();

            decimal baseCost = Convert.ToDecimal(row.Cells["Цена"].Value ?? 0m);
            int discount = Convert.ToInt32(row.Cells["Скидка, %"].Value ?? 0);

            decimal finalCost = baseCost - (baseCost * discount / 100m);

            int stock = Convert.ToInt32(row.Cells["Остаток"].Value ?? 0);

            int qty = 1;
            if (domainUpDown1 != null && int.TryParse(domainUpDown1.Text, out int val)) qty = val;

            DataRow existing = _cartTable.Rows.Cast<DataRow>().FirstOrDefault(r => r["Артикул"].ToString() == article);
            int currentCartQty = existing != null ? Convert.ToInt32(existing["Количество"]) : 0;

            if (currentCartQty + qty > stock)
            {
                MessageBox.Show($"На складе недостаточно товара «{name}».\nВ наличии: {stock} шт.\nВ корзине: {currentCartQty} шт.", "Ошибка");
                return;
            }

            if (existing != null)
            {
                int newQty = currentCartQty + qty;
                existing["Количество"] = newQty;
                existing["Цена"] = finalCost; 
                existing["Стоимость"] = newQty * finalCost;
            }
            else
            {
                _cartTable.Rows.Add(article, name, finalCost, qty, finalCost * qty);
            }

            UpdateTotal();
            SyncCartWithGlobal();
            LoadProducts();
        }

        private void ButtonRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null) return;
            int index = dataGridView2.CurrentRow.Index;
            if (index >= 0 && index < _cartTable.Rows.Count)
            {
                _cartTable.Rows.RemoveAt(index);
                UpdateTotal();
                SyncCartWithGlobal();
            }
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in _cartTable.Rows) total += Convert.ToDecimal(row["Стоимость"]);
            if (label16 != null) label16.Text = total.ToString("N2");
        }

        private void ButtonCheckout_Click(object sender, EventArgs e)
        {
            if (_cartTable.Rows.Count == 0) { MessageBox.Show("Корзина пуста."); return; }
            if (comboBox1.SelectedValue == null) { MessageBox.Show("Выберите клиента."); return; }

            int clientId = Convert.ToInt32(comboBox1.SelectedValue);
            decimal total = 0;
            foreach (DataRow row in _cartTable.Rows) total += Convert.ToDecimal(row["Стоимость"]);

            try
            {
                int orderId;
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        foreach (DataRow row in _cartTable.Rows)
                        {
                            string art = row["Артикул"].ToString();
                            int qty = Convert.ToInt32(row["Количество"]);

                            using (var checkCmd = new MySqlCommand("SELECT ProductQuantityInStock FROM products WHERE ProductArticleNumber=@art FOR UPDATE", conn, tran))
                            {
                                checkCmd.Parameters.AddWithValue("@art", art);
                                int dbStock = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (dbStock < qty) { MessageBox.Show($"Товар {art} закончился на складе!"); tran.Rollback(); return; }
                            }
                        }

                        using (var cmd = new MySqlCommand(@"INSERT INTO `Order` (OrderDate, ClientID, UserID, OrderStatusID, OrderCost) VALUES (@date, @client, @user, @status, @cost); SELECT LAST_INSERT_ID();", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@client", clientId);
                            cmd.Parameters.AddWithValue("@user", CurrentUser.UserID > 0 ? (object)CurrentUser.UserID : DBNull.Value);
                            cmd.Parameters.AddWithValue("@status", 1);
                            cmd.Parameters.AddWithValue("@cost", total);
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (DataRow row in _cartTable.Rows)
                        {
                            string art = row["Артикул"].ToString();
                            int qty = Convert.ToInt32(row["Количество"]);

                            using (var cmd = new MySqlCommand(@"INSERT INTO OrderProduct (OrderID, ProductArticleNumber, OrderProductQuantity, OrderProductCost) VALUES (@oid, @art, @qty, @cost)", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@oid", orderId);
                                cmd.Parameters.AddWithValue("@art", art);
                                cmd.Parameters.AddWithValue("@qty", qty);
                                cmd.Parameters.AddWithValue("@cost", row["Стоимость"]);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new MySqlCommand(@"UPDATE products SET ProductQuantityInStock = ProductQuantityInStock - @qty WHERE ProductArticleNumber=@art", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@qty", qty); cmd.Parameters.AddWithValue("@art", art);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        tran.Commit();
                    }
                }
                MessageBox.Show($"Заказ №{orderId} оформлен!");
                _cartTable.Rows.Clear();
                GlobalCart.Clear();
                UpdateTotal();
                LoadProducts();
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e) { ButtonAdd_Click(sender, e); }
        private void button3_Click(object sender, EventArgs e) { ButtonRemove_Click(sender, e); }
        private void button2_Click(object sender, EventArgs e) { ButtonCheckout_Click(sender, e); }
        private void button4_Click(object sender, EventArgs e) { new klienti(true).Show(); this.Hide(); }
        private void button5_Click(object sender, EventArgs e) { new prodavan().Show(); this.Close(); }
        private void noviy_zakaz_Load_1(object sender, EventArgs e) { }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button2_Click_1(object sender, EventArgs e) { }
    }
}
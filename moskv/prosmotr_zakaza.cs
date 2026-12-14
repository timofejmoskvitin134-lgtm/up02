using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class prosmotr_zakaza : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
            "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b
        private int _orderId;
        private int _currentStatusId = 0;

        public prosmotr_zakaza() : this(0) { }

        public prosmotr_zakaza(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            Load += prosmotr_zakaza_Load;
        }

        private void prosmotr_zakaza_Load(object sender, EventArgs e)
        {

            // Контроль ввода: ComboBox только для выбора
            if (comboBox1 != null) comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.DataBindingComplete += (s, ev) => { dataGridView1.ClearSelection(); dataGridView1.CurrentCell = null; };

            if (button1 != null) { button1.Click -= ButtonPrint_Click; button1.Click += ButtonPrint_Click; }
            if (button2 != null) { button2.Click -= ButtonSaveStatus_Click; button2.Click += ButtonSaveStatus_Click; }

            LoadStatuses();

            if (_orderId > 0) LoadOrder(_orderId);
        }

        private void LoadStatuses()
        {
            if (comboBox1 == null) return;
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var adapter = new MySqlDataAdapter("SELECT OrderStatusID, OrderStatusName FROM OrderStatus ORDER BY OrderStatusID", conn))
                    {
                        var t = new DataTable();
                        adapter.Fill(t);
                        comboBox1.DataSource = t;
                        comboBox1.DisplayMember = "OrderStatusName";
                        comboBox1.ValueMember = "OrderStatusID";
                        comboBox1.SelectedIndex = -1; // Убираем автовыбор
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка статусов: " + ex.Message); }
        }

        private void LoadOrder(int orderId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string sqlOrder = @"SELECT o.OrderID, DATE_FORMAT(o.OrderDate, '%d.%m.%Y %H:%i') AS OrderDate, o.OrderCost, o.OrderStatusID, c.ClientFullName, c.ClientPhone, u.UserFullName, r.RoleName
                        FROM `Order` o LEFT JOIN Client c ON o.ClientID = c.ClientID LEFT JOIN `User` u ON o.UserID = u.UserID LEFT JOIN Role r ON u.RoleID = r.RoleID WHERE o.OrderID = @id";

                    using (var cmd = new MySqlCommand(sqlOrder, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", orderId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                label1.Text = reader["OrderID"].ToString();
                                label4.Text = reader.IsDBNull(reader.GetOrdinal("ClientFullName")) ? "—" : reader["ClientFullName"].ToString();
                                label7.Text = reader.IsDBNull(reader.GetOrdinal("ClientPhone")) ? "—" : reader["ClientPhone"].ToString();
                                label5.Text = reader["OrderDate"].ToString();
                                label23.Text = reader.IsDBNull(reader.GetOrdinal("UserFullName")) ? "—" : reader["UserFullName"].ToString();
                                label16.Text = reader.IsDBNull(reader.GetOrdinal("RoleName")) ? "—" : reader["RoleName"].ToString();
                                label21.Text = Convert.ToDecimal(reader["OrderCost"] ?? 0m).ToString("N2");

                                _currentStatusId = reader.IsDBNull(reader.GetOrdinal("OrderStatusID")) ? 0 : Convert.ToInt32(reader["OrderStatusID"]);

                                if (comboBox1 != null && _currentStatusId > 0) comboBox1.SelectedValue = _currentStatusId;
                            }
                        }
                    }

                    const string sqlItems = @"SELECT op.ProductArticleNumber AS 'Артикул', p.ProductName AS 'Наименование', p.ProductUnit AS 'Ед. изм.', op.OrderProductQuantity AS 'Кол-во', p.ProductCost AS 'Цена', p.ProductDiscountAmount AS 'Скидка, %', op.OrderProductCost AS 'Стоимость'
                        FROM OrderProduct op LEFT JOIN products p ON p.ProductArticleNumber = op.ProductArticleNumber WHERE op.OrderID = @id ORDER BY op.OrderProductID";

                    var table = new DataTable();
                    using (var adapter = new MySqlDataAdapter(sqlItems, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@id", orderId);
                        adapter.Fill(table);
                    }

                    dataGridView1.DataSource = table;
                    if (label10 != null) label10.Text = table.Rows.Count.ToString();

                    decimal totalCost = 0m, discountSum = 0m;
                    int discountCount = 0;

                    foreach (DataRow row in table.Rows)
                    {
                        totalCost += Convert.ToDecimal(row["Стоимость"] ?? 0m);
                        if (row["Скидка, %"] != DBNull.Value && int.TryParse(row["Скидка, %"].ToString(), out int d)) { discountSum += d; discountCount++; }
                    }

                    if (label25 != null) label25.Text = (discountCount > 0 ? (discountSum / discountCount).ToString("0.#") : "0");
                    if (label15 != null) label15.Text = Math.Round(totalCost * 0.30m, 2).ToString("N2");
                    if (label21 != null && label21.Text == "0.00") label21.Text = totalCost.ToString("N2");

                    if (_currentStatusId == 3 || _currentStatusId == 4) 
                    {
                        if (comboBox1 != null) comboBox1.Enabled = false;
                        if (button2 != null) button2.Enabled = false;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
        }

        private void ButtonSaveStatus_Click(object sender, EventArgs e)
        {
            if (_orderId <= 0 || comboBox1 == null || comboBox1.SelectedValue == null) return;

            int newStatusId = Convert.ToInt32(comboBox1.SelectedValue);
            if (newStatusId == _currentStatusId) { MessageBox.Show("Статус совпадает с текущим."); return; }
            if (_currentStatusId == 3 || _currentStatusId == 4) { MessageBox.Show("Заказ завершён/отменён, изменение запрещено."); return; }

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("UPDATE `Order` SET OrderStatusID=@status WHERE OrderID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatusId);
                        cmd.Parameters.AddWithValue("@id", _orderId);
                        cmd.ExecuteNonQuery();
                    }
                }
                _currentStatusId = newStatusId;
                MessageBox.Show("Статус изменён!", "Успех");
                if (newStatusId == 3 || newStatusId == 4) { comboBox1.Enabled = false; button2.Enabled = false; }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void ButtonPrint_Click(object sender, EventArgs e)
        {
            if (_orderId <= 0) return;

            try
            {
                string sql = @"SELECT o.OrderID, DATE_FORMAT(o.OrderDate, '%d.%m.%Y %H:%i') AS OrderDate, c.ClientFullName, c.ClientPhone, u.UserFullName AS Seller, o.OrderCost
                       FROM `Order` o LEFT JOIN Client c ON o.ClientID = c.ClientID LEFT JOIN `User` u ON o.UserID = u.UserID WHERE o.OrderID = @id";

                string sqlItems = @"SELECT p.ProductName, p.ProductDiscountAmount, op.OrderProductQuantity, p.ProductCost, op.OrderProductCost 
                            FROM OrderProduct op JOIN products p ON p.ProductArticleNumber = op.ProductArticleNumber WHERE op.OrderID = @id";

                string orderInfo = "";
                var items = new List<string>();

                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _orderId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                orderInfo = $"Заказ №{reader["OrderID"]} от {reader["OrderDate"]}<br/>" +
                                            $"Клиент: {reader["ClientFullName"]} ({reader["ClientPhone"]})<br/>" +
                                            $"Продавец: {reader["Seller"]}<br/>";
                            }
                        }
                    }

                    using (var cmd = new MySqlCommand(sqlItems, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _orderId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string discount = reader["ProductDiscountAmount"] == DBNull.Value ? "0" : reader["ProductDiscountAmount"].ToString();
                                if (discount == "0") discount = "—"; 
                                else discount += "%";


                                items.Add($@"<tr>
                            <td>{reader["ProductName"]}</td>
                            <td style='text-align:center; color:#d35400;'>{discount}</td>
                            <td style='text-align:center;'>{reader["OrderProductQuantity"]}</td>
                            <td style='text-align:right;'>{reader["ProductCost"]} руб.</td>
                            <td style='text-align:right;'>{reader["OrderProductCost"]} руб.</td>
                        </tr>");
                            }
                        }
                    }
                }

                var html = new StringBuilder();
                html.Append("<html><head><meta charset='utf-8'></head><body style='font-family:Arial, sans-serif;'>");
                html.Append("<h2 style='text-align:center;'>ТОВАРНЫЙ ЧЕК</h2>");
                html.Append($"<p>{orderInfo}</p>");
                html.Append("<table border='1' cellpadding='8' cellspacing='0' style='width:100%; border-collapse:collapse;'>");

                html.Append("<tr style='background:#eee;'><th>Товар</th><th>Скидка</th><th>Кол-во</th><th>Цена</th><th>Сумма</th></tr>");

                html.Append(string.Join("", items));
                html.Append("</table>");

                html.Append($"<h3 style='text-align:right;'>ИТОГО К ОПЛАТЕ: {label21.Text} руб.</h3>");
                html.Append("<br/><br/><p style='text-align:right;'>Спасибо за покупку!</p>");
                html.Append("</body></html>");

                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var sfd = new SaveFileDialog
                {
                    Filter = "Документ Word (*.doc)|*.doc",
                    FileName = $"Чек_заказ_{_orderId}.doc",
                    InitialDirectory = docPath
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, html.ToString(), Encoding.UTF8);
                    MessageBox.Show("Чек создан!", "Успех");
                    try { System.Diagnostics.Process.Start(sfd.FileName); } catch { }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка печати: " + ex.Message); }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { new uchet_zakazov().Show(); this.Close(); }
    }
}
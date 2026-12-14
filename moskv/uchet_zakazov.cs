using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class uchet_zakazov : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b
        private DataGridViewPager _pager;

        public uchet_zakazov()
        {
            InitializeComponent();
            Load += uchet_zakazov_Load;
        }

        private void uchet_zakazov_Load(object sender, EventArgs e)
        {

            if (_pager != null) return;

            if (CurrentUser.Role == "Товаровед")
            {
                if (button3 != null)
                {
                    button3.Enabled = false;
                    var toolTip = new ToolTip();
                    toolTip.SetToolTip(button3, "Товаровед не может изменять заказы. Просмотр доступен только Продавцу.");
                }
            }

            if (textBox1 != null)
            {
                textBox1.MaxLength = 10;
                textBox1.KeyPress += (s, ev) => {
                    if (char.IsControl(ev.KeyChar)) return;
                    if (!char.IsDigit(ev.KeyChar)) ev.Handled = true;
                };
            }

            if (comboBox1 != null) comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            _pager = new DataGridViewPager(
                dataGridView1, ConnectionString,
                @"SELECT o.OrderID AS '№ заказа',
                 DATE_FORMAT(o.OrderDate, '%d.%m.%Y %H:%i') AS 'Дата',
                 CONCAT(
                     SUBSTRING_INDEX(c.ClientFullName, ' ', 1),
                     IF(SUBSTRING_INDEX(c.ClientFullName, ' ', -1) != SUBSTRING_INDEX(c.ClientFullName, ' ', 1),
                        CONCAT(' ', LEFT(SUBSTRING_INDEX(SUBSTRING_INDEX(c.ClientFullName, ' ', 2), ' ', -1), 1), '.'),
                        '')
                 ) AS 'Клиент',
                 CONCAT(
                     SUBSTRING_INDEX(u.UserFullName, ' ', 1),
                     IF(SUBSTRING_INDEX(u.UserFullName, ' ', -1) != SUBSTRING_INDEX(u.UserFullName, ' ', 1),
                        CONCAT(' ', LEFT(SUBSTRING_INDEX(SUBSTRING_INDEX(u.UserFullName, ' ', 2), ' ', -1), 1), '.'),
                        '')
                 ) AS 'Сотрудник',
                 s.OrderStatusName AS 'Статус',
                 o.OrderCost AS 'Стоимость'
          FROM `Order` o
          LEFT JOIN Client c ON o.ClientID=c.ClientID
          LEFT JOIN `User` u ON o.UserID=u.UserID
          LEFT JOIN OrderStatus s ON o.OrderStatusID=s.OrderStatusID
          {WHERE}
          ORDER BY o.OrderID DESC",
                @"SELECT COUNT(*) FROM `Order` o
          LEFT JOIN `User` u ON o.UserID=u.UserID
          {WHERE}", 10);

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var adapter = new MySqlDataAdapter("SELECT UserID, UserFullName FROM `User` ORDER BY UserFullName", conn))
                    {
                        var t = new DataTable();
                        adapter.Fill(t);
                        var all = t.NewRow();
                        all["UserID"] = 0;
                        all["UserFullName"] = "(все)";
                        t.Rows.InsertAt(all, 0);

                        comboBox1.DataSource = t;
                        comboBox1.DisplayMember = "UserFullName";
                        comboBox1.ValueMember = "UserID";
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Сотрудники: " + ex.Message); }

            if (textBox1 != null) textBox1.TextChanged += (s, ev) => ApplyFilters();
            if (comboBox1 != null) comboBox1.SelectedIndexChanged += (s, ev) => ApplyFilters();
            if (dateTimePicker1 != null) dateTimePicker1.ValueChanged += DateTime_ValueChanged;
            if (dateTimePicker2 != null) dateTimePicker2.ValueChanged += DateTime_ValueChanged;

            if (checkBox1 != null) checkBox1.CheckedChanged += (s, ev) => ApplyFilters();
            if (checkBox2 != null) checkBox2.CheckedChanged += (s, ev) => ApplyFilters();
            if (checkBox3 != null) checkBox3.CheckedChanged += (s, ev) => ApplyFilters();
            if (checkBox4 != null) checkBox4.CheckedChanged += (s, ev) => ApplyFilters();

            if (button1 != null) button1.Click += ResetFilters_Click;
            if (button2 != null) button2.Click += ExportToExcel_Click;


            ApplyFilters();

            BeginInvoke(new Action(() =>
            {
                if (dataGridView1.Rows.Count > 0) { dataGridView1.ClearSelection(); dataGridView1.CurrentCell = null; }
                if (label21 != null) label21.Text = string.IsNullOrEmpty(CurrentUser.FullName) ? "—" : CurrentUser.FullName;
                if (label20 != null) label20.Text = string.IsNullOrEmpty(CurrentUser.Role) ? "—" : CurrentUser.Role;
            }));
        }

        private void DateTime_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1 != null && dateTimePicker2 != null)
            {
                if (dateTimePicker1.Checked && dateTimePicker2.Checked)
                {
                    if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date)
                    {
                        MessageBox.Show("Дата начала не может быть больше даты окончания.", "Ошибка");
                        if (sender == dateTimePicker1) dateTimePicker1.Value = dateTimePicker2.Value;
                        else dateTimePicker2.Value = dateTimePicker1.Value;
                    }
                }
            }
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_pager == null) return;
            var where = new List<string>();
            var parameters = new List<MySqlParameter>();

            string orderSearch = textBox1?.Text.Trim() ?? "";
            int orderId;
            if (!string.IsNullOrEmpty(orderSearch) && int.TryParse(orderSearch, out orderId))
            {
                where.Add("o.OrderID = @oid");
                parameters.Add(new MySqlParameter("@oid", orderId));
            }

            if (comboBox1 != null && comboBox1.SelectedValue != null)
            {
                int uid;
                if (int.TryParse(comboBox1.SelectedValue.ToString(), out uid) && uid > 0)
                {
                    where.Add("o.UserID = @uid");
                    parameters.Add(new MySqlParameter("@uid", uid));
                }
            }

            if (dateTimePicker1 != null && dateTimePicker1.Checked)
            {
                where.Add("o.OrderDate >= @from");
                parameters.Add(new MySqlParameter("@from", dateTimePicker1.Value.Date));
            }
            if (dateTimePicker2 != null && dateTimePicker2.Checked)
            {
                where.Add("o.OrderDate < @to");
                parameters.Add(new MySqlParameter("@to", dateTimePicker2.Value.Date.AddDays(1)));
            }

            var statuses = new List<int>();
            if (checkBox1 != null && checkBox1.Checked) statuses.Add(1);
            if (checkBox2 != null && checkBox2.Checked) statuses.Add(2);
            if (checkBox3 != null && checkBox3.Checked) statuses.Add(3);
            if (checkBox4 != null && checkBox4.Checked) statuses.Add(4);

            if (statuses.Count > 0)
            {
                var placeholders = new List<string>();
                for (int i = 0; i < statuses.Count; i++)
                {
                    string p = "@st" + i;
                    placeholders.Add(p);
                    parameters.Add(new MySqlParameter(p, statuses[i]));
                }
                where.Add("o.OrderStatusID IN (" + string.Join(",", placeholders) + ")");
            }

            string whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";
            _pager.SetFilter(whereClause, parameters.ToArray());
        }

        private void ResetFilters_Click(object sender, EventArgs e)
        {
            if (textBox1 != null) textBox1.Text = "";
            if (dateTimePicker1 != null) dateTimePicker1.Checked = false;
            if (dateTimePicker2 != null) dateTimePicker2.Checked = false;
            if (comboBox1 != null) comboBox1.SelectedIndex = 0;
            if (checkBox1 != null) checkBox1.Checked = false;
            if (checkBox2 != null) checkBox2.Checked = false;
            if (checkBox3 != null) checkBox3.Checked = false;
            if (checkBox4 != null) checkBox4.Checked = false;
            ApplyFilters();
        }


        private void ExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Собираем фильтры
                var where = new List<string>();
                var parameters = new List<MySqlParameter>();

                string orderSearch = textBox1?.Text.Trim() ?? "";
                int orderId;
                if (!string.IsNullOrEmpty(orderSearch) && int.TryParse(orderSearch, out orderId))
                {
                    where.Add("o.OrderID = @oid");
                    parameters.Add(new MySqlParameter("@oid", orderId));
                }

                if (comboBox1 != null && comboBox1.SelectedValue != null)
                {
                    int uid;
                    if (int.TryParse(comboBox1.SelectedValue.ToString(), out uid) && uid > 0)
                    {
                        where.Add("o.UserID = @uid");
                        parameters.Add(new MySqlParameter("@uid", uid));
                    }
                }

                if (dateTimePicker1 != null && dateTimePicker1.Checked)
                {
                    where.Add("o.OrderDate >= @from");
                    parameters.Add(new MySqlParameter("@from", dateTimePicker1.Value.Date));
                }
                if (dateTimePicker2 != null && dateTimePicker2.Checked)
                {
                    where.Add("o.OrderDate < @to");
                    parameters.Add(new MySqlParameter("@to", dateTimePicker2.Value.Date.AddDays(1)));
                }

                var statuses = new List<int>();
                if (checkBox1 != null && checkBox1.Checked) statuses.Add(1);
                if (checkBox2 != null && checkBox2.Checked) statuses.Add(2);
                if (checkBox3 != null && checkBox3.Checked) statuses.Add(3);
                if (checkBox4 != null && checkBox4.Checked) statuses.Add(4);

                if (statuses.Count > 0)
                {
                    var placeholders = new List<string>();
                    for (int i = 0; i < statuses.Count; i++)
                    {
                        string p = "@st" + i;
                        placeholders.Add(p);
                        parameters.Add(new MySqlParameter(p, statuses[i]));
                    }
                    where.Add("o.OrderStatusID IN (" + string.Join(",", placeholders) + ")");
                }

                string whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // 2. Загружаем данные
                var orders = new List<(int Id, string Date, string Client, string Employee, string Status, decimal Cost)>();

                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT o.OrderID, DATE_FORMAT(o.OrderDate, '%d.%m.%Y %H:%i') AS OrderDate, " +
                                 "c.ClientFullName, u.UserFullName AS Employee, s.OrderStatusName, o.OrderCost " +
                                 "FROM `Order` o " +
                                 "LEFT JOIN Client c ON o.ClientID = c.ClientID " +
                                 "LEFT JOIN `User` u ON o.UserID = u.UserID " +
                                 "LEFT JOIN OrderStatus s ON o.OrderStatusID = s.OrderStatusID " +
                                 whereClause + " ORDER BY o.OrderDate DESC";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add((
                                    Convert.ToInt32(reader["OrderID"]),
                                    reader["OrderDate"].ToString(),
                                    reader["ClientFullName"].ToString(),
                                    reader["Employee"].ToString(),
                                    reader["OrderStatusName"].ToString(),
                                    Convert.ToDecimal(reader["OrderCost"] ?? 0m)
                                ));
                            }
                        }
                    }
                }

                if (orders.Count == 0) { MessageBox.Show("Нет данных для отчета."); return; }

                // 3. Считаем статистику
                decimal totalRevenue = 0;
                foreach (var o in orders) totalRevenue += o.Cost;
                decimal avgReceipt = totalRevenue / orders.Count;

                var empStats = orders.GroupBy(o => o.Employee)
                                     .Select(g => new { Name = g.Key, Total = g.Sum(x => x.Cost) })
                                     .OrderByDescending(x => x.Total).ToList();
                decimal maxEmpRev = empStats.Count > 0 ? empStats.Max(x => x.Total) : 0;

                // 4. Генерируем HTML (БЕЗОПАСНЫЙ КОД БЕЗ СЛОЖНЫХ КАВЫЧЕК)
                var sb = new StringBuilder();

                sb.Append("<html>");
                sb.Append("<head>");
                sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8'>");
                sb.Append("<style>");
                sb.Append("body { font-family: 'Times New Roman', Arial, sans-serif; color: #000; }");
                sb.Append("h2 { text-align: center; color: #000080; }");
                sb.Append("h3 { color: #000080; }");
                sb.Append("table { border-collapse: collapse; }");
                sb.Append("th { background-color: #000080; color: #ffffff; padding: 5px; }");
                sb.Append("td { padding: 5px; border: 1px solid #ccc; }");
                sb.Append("</style>");
                sb.Append("</head>");
                sb.Append("<body>");

                // Шапка
                sb.Append("<h2>ОТЧЕТ ПО ПРОДАЖАМ</h2>");
                sb.Append("<p align='right' style='font-size: 12px;'>Сформировал: " + CurrentUser.FullName + "<br>Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "</p>");

                // Блок статистики
                sb.Append("<table border='1' cellpadding='5' cellspacing='0' style='width: 400px; text-align: center;'>");
                sb.Append("<tr>");
                sb.Append("<td bgcolor='#e6e6e6'><b>Всего заказов</b></td>");
                sb.Append("<td bgcolor='#e6e6e6'><b>Общая выручка</b></td>");
                sb.Append("<td bgcolor='#e6e6e6'><b>Средний чек</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>" + orders.Count + " шт.</td>");
                sb.Append("<td style='color: #006400;'><b>" + totalRevenue.ToString("N2") + " руб.</b></td>");
                sb.Append("<td>" + avgReceipt.ToString("N2") + " руб.</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                sb.Append("<br>");
                sb.Append("<h3>Статистика по сотрудникам</h3>");
                sb.Append("<table border='1' cellpadding='5' cellspacing='0' style='width: 600px;'>");
                sb.Append("<tr>");
                sb.Append("<th>Сотрудник</th>");
                sb.Append("<th>Сумма продаж</th>");
                sb.Append("<th>График выручки</th>");
                sb.Append("</tr>");

                foreach (var emp in empStats)
                {
                    int barWidth = maxEmpRev > 0 ? (int)((emp.Total / maxEmpRev) * 300) : 0;
                    if (barWidth < 20) barWidth = 20;

                    sb.Append("<tr>");
                    sb.Append("<td>" + emp.Name + "</td>");
                    sb.Append("<td align='right'>" + emp.Total.ToString("N2") + " руб.</td>");
                    sb.Append("<td><div style='background-color: #4CAF50; width: " + barWidth + "px; height: 15px;'></div></td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");

                sb.Append("<br>");
                sb.Append("<h3>Список заказов</h3>");
                sb.Append("<table border='1' cellpadding='5' cellspacing='0' style='width: 100%;'>");
                sb.Append("<tr>");
                sb.Append("<th>№ заказа</th>");
                sb.Append("<th>Дата</th>");
                sb.Append("<th>Клиент</th>");
                sb.Append("<th>Сотрудник</th>");
                sb.Append("<th>Статус</th>");
                sb.Append("<th>Стоимость</th>");
                sb.Append("</tr>");

                bool alternate = false;
                foreach (var o in orders)
                {
                    string bgColor = alternate ? "#f2f2f2" : "#ffffff";
                    string statusColor = o.Status == "Отменён" ? "#ff0000" : (o.Status == "Выполнен" ? "#008000" : "#000000");

                    sb.Append("<tr bgcolor='" + bgColor + "'>");
                    sb.Append("<td align='center'>" + o.Id + "</td>");
                    sb.Append("<td>" + o.Date + "</td>");
                    sb.Append("<td>" + o.Client + "</td>");
                    sb.Append("<td>" + o.Employee + "</td>");
                    sb.Append("<td style='color: " + statusColor + ";'><b>" + o.Status + "</b></td>");
                    sb.Append("<td align='right'>" + o.Cost.ToString("N2") + " руб.</td>");
                    sb.Append("</tr>");
                    alternate = !alternate;
                }
                sb.Append("</table>");
                sb.Append("<br>");
                sb.Append("<p style='font-size: 10px; color: #888;'>* Отчет сформирован автоматически.</p>");
                sb.Append("</body>");
                sb.Append("</html>");

                // 5. Сохраняем и открываем
                var sfd = new SaveFileDialog
                {
                    Filter = "Excel файл (*.xls)|*.xls",
                    FileName = "Отчет_по_заказам_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xls"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Отчёт успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    try { System.Diagnostics.Process.Start(sfd.FileName); } catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании отчета: " + ex.Message, "Ошибка");
            }
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Выберите заказ."); return; }
            int orderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["№ заказа"].Value);
            new prosmotr_zakaza(orderId).Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role == "Продавец") new prodavan().Show();
            else new tovaroved().Show();
            this.Close();
        }
    }
}
using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class klienti : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b
        private bool _loaded;
        private bool _isFromOrder = false;

        public klienti() : this(false) { }

        public klienti(bool isFromOrder)
        {
            InitializeComponent();
            _isFromOrder = isFromOrder;
            Load += klienti_Load;
        }

        private void klienti_Load(object sender, EventArgs e)
        {

            if (label21 != null) label21.Text = CurrentUser.FullName;
            if (label20 != null) label20.Text = CurrentUser.Role;

            if (_loaded) return;
            _loaded = true;

            // Настройка кнопки "ДОБАВИТЬ В ЗАКАЗ" (button4)
            if (button4 != null)
            {
                button4.Visible = _isFromOrder;
                button4.Click -= Button4_Click;
                button4.Click += Button4_Click;
            }

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // === КОНТРОЛЬ ВВОДА ===

            // 1. Поиск (textBox1) - буквы, цифры и символы телефона
            if (textBox1 != null)
            {
                textBox1.MaxLength = 50;
                textBox1.KeyPress += (s, ev) =>
                {
                    if (char.IsControl(ev.KeyChar)) return;
                    // Разрешаем русские буквы, цифры, пробел, дефис, плюс, скобки
                    if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[А-Яа-яЁё0-9\s\-\(\)\+]"))
                        ev.Handled = true;
                };
            }

            // 2. ФИО (textBox3) - только русские буквы, пробел, дефис + Автокапитализация
            if (textBox3 != null)
            {
                textBox3.MaxLength = 150;
                textBox3.KeyPress += (s, ev) =>
                {
                    if (char.IsControl(ev.KeyChar)) return;
                    if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[А-Яа-яЁё\s\-]"))
                        ev.Handled = true;
                };

                textBox3.TextChanged += (s, ev) =>
                {
                    if (string.IsNullOrEmpty(textBox3.Text)) return;
                    var pos = textBox3.SelectionStart;
                    string formatted = FioHelper.TitleCase(textBox3.Text);
                    if (textBox3.Text != formatted)
                    {
                        textBox3.Text = formatted;
                        textBox3.SelectionStart = Math.Min(pos, formatted.Length);
                    }
                };
            }

            // 3. Маска телефона (textBox2)
            if (textBox2 != null)
            {
                textBox2.Text = "+7(";
                textBox2.SelectionStart = textBox2.Text.Length;
                textBox2.TextChanged += (s, ev) =>
                {
                    if (textBox2.Text == "+7(" || textBox2.Text == "") return;

                    string digits = new string(textBox2.Text.Where(char.IsDigit).ToArray());
                    if (digits.Length > 0 && digits[0] != '7') digits = "7" + digits;
                    if (digits.Length > 11) digits = digits.Substring(0, 11);

                    string formatted = "+7";
                    if (digits.Length > 1) formatted += "(" + digits.Substring(1, Math.Min(3, digits.Length - 1));
                    if (digits.Length > 4) formatted += ") " + digits.Substring(4, Math.Min(3, digits.Length - 4));
                    if (digits.Length > 7) formatted += "-" + digits.Substring(7, Math.Min(2, digits.Length - 7));
                    if (digits.Length > 9) formatted += "-" + digits.Substring(9, Math.Min(2, digits.Length - 9));

                    textBox2.Text = formatted;
                    textBox2.SelectionStart = textBox2.Text.Length;
                };
            }

            if (textBox1 != null) textBox1.TextChanged += (s, ev) => LoadData();
            if (button1 != null) button1.Click += Button1_Click;
            if (button2 != null) button2.Click += Button2_Click;
            if (button3 != null) button3.Click += Button3_Click;

            dataGridView1.DataBindingComplete += (s, ev) =>
            {
                if (dataGridView1.Columns.Contains("ID клиента"))
                    dataGridView1.Columns["ID клиента"].Visible = false;
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            };

            dataGridView1.CellClick += dataGridView1_CellClick;

            LoadData();
        }

        private void LoadData()
        {
            string search = textBox1?.Text.Trim() ?? "";

            string sql = @"SELECT ClientID AS 'ID клиента',
                                  ClientFullName AS 'ФИО',
                                  ClientPhone AS 'Телефон'
                           FROM Client";

            // Поиск по вхождению (с любой части текста)
            if (!string.IsNullOrEmpty(search))
                sql += " WHERE ClientFullName LIKE @s OR ClientPhone LIKE @s";
            sql += " ORDER BY ClientFullName";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var adapter = new MySqlDataAdapter(sql, conn))
                {
                    if (!string.IsNullOrEmpty(search))
                        adapter.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%"); // <-- Изменено на %search%

                    var t = new DataTable();
                    adapter.Fill(t);

                    foreach (DataRow row in t.Rows)
                    {
                        row["ФИО"] = FioHelper.Shorten(row["ФИО"].ToString());
                        row["Телефон"] = FioHelper.MaskPhone(row["Телефон"].ToString());
                    }

                    dataGridView1.DataSource = t;
                    if (label7 != null) label7.Text = t.Rows.Count.ToString();
                    dataGridView1.ClearSelection();
                    dataGridView1.CurrentCell = null;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID клиента"].Value);

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "SELECT ClientFullName, ClientPhone FROM Client WHERE ClientID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textBox3.Text = reader.IsDBNull(0) ? "" : reader.GetString(0);
                                string phone = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                textBox2.Text = string.IsNullOrWhiteSpace(phone) ? "+7(" : phone;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для добавления в заказ.", "Внимание");
                return;
            }

            GlobalCart.SelectedClientID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID клиента"].Value);
            GlobalCart.SelectedClientName = textBox3.Text;

            new noviy_zakaz().Show();
            this.Close();
        }

        private bool IsPhoneValid(out string phone)
        {
            phone = null;
            if (textBox2 == null) return true;

            string digits = new string(textBox2.Text.Where(char.IsDigit).ToArray());
            if (digits.Length <= 1) return true;

            if (digits.Length != 11)
            {
                MessageBox.Show("Телефон должен содержать ровно 11 цифр в формате +7 (XXX) XXX-XX-XX.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            phone = textBox2.Text.Trim();
            return true;
        }

        private void Button1_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента.", "Внимание");
                return;
            }
            string fio = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(fio)) return;

            string phone;
            if (!IsPhoneValid(out phone)) return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID клиента"].Value);
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "UPDATE Client SET ClientFullName=@f, ClientPhone=@p WHERE ClientID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@f", fio);
                        cmd.Parameters.AddWithValue("@p", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                textBox3.Clear(); textBox2.Text = "+7(";
                LoadData();
                MessageBox.Show("Клиент изменён!", "Успех");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Button2_Click(object sender, EventArgs e) // Добавить
        {
            string fio = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(fio))
            {
                MessageBox.Show("Введите ФИО.", "Внимание");
                return;
            }

            string phone;
            if (!IsPhoneValid(out phone)) return;

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // Проверка на дубликат
                    string checkSql = "SELECT COUNT(*) FROM Client WHERE ClientFullName = @f";
                    if (string.IsNullOrEmpty(phone))
                        checkSql += " AND (ClientPhone IS NULL OR ClientPhone = '')";
                    else
                        checkSql += " AND ClientPhone = @p";

                    using (var checkCmd = new MySqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@f", fio);
                        if (!string.IsNullOrEmpty(phone))
                            checkCmd.Parameters.AddWithValue("@p", phone);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Клиент с таким ФИО и телефоном уже существует!", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new MySqlCommand(
                        "INSERT INTO Client (ClientFullName, ClientPhone) VALUES (@f, @p)", conn))
                    {
                        cmd.Parameters.AddWithValue("@f", fio);
                        cmd.Parameters.AddWithValue("@p", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                        cmd.ExecuteNonQuery();
                    }
                }
                textBox3.Clear(); textBox2.Text = "+7(";
                LoadData();
                MessageBox.Show("Клиент добавлен!", "Успех");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Button3_Click(object sender, EventArgs e) 
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID клиента"].Value);

            if (MessageBox.Show("Удалить клиента?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM Client WHERE ClientID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (_isFromOrder)
                new noviy_zakaz().Show();
            else
                new prodavan().Show();

            this.Close();
        }
    }
}
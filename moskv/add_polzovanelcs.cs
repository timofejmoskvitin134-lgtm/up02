using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class add_polzovanelcs : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
            "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b
        private bool _loaded;

        public add_polzovanelcs()
        {
            InitializeComponent();
            Load += add_polzovanelcs_Load;
        }

        private void add_polzovanelcs_Load(object sender, EventArgs e)
        {

            if (label21 != null) label21.Text = CurrentUser.FullName;
            if (label20 != null) label20.Text = CurrentUser.Role;

            if (_loaded) return;
            _loaded = true;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Заполняем роли
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var adapter = new MySqlDataAdapter("SELECT RoleID, RoleName FROM Role ORDER BY RoleID", conn))
                    {
                        var t = new DataTable();
                        adapter.Fill(t);
                        comboBox1.DataSource = t;
                        comboBox1.DisplayMember = "RoleName";
                        comboBox1.ValueMember = "RoleID";

                        comboBox1.SelectedIndex = -1;
                        dataGridView1.ClearSelection();
                        dataGridView1.CurrentCell = null;
                    }

                }
            }
            catch (Exception ex) { MessageBox.Show("Не удалось загрузить роли:\n" + ex.Message); }

            // Автокапитализация ФИО (textBox1)
            if (textBox1 != null)
            {
                textBox1.TextChanged += (s, ev) =>
                {
                    if (string.IsNullOrEmpty(textBox1.Text)) return;
                    var pos = textBox1.SelectionStart;
                    string formatted = FioHelper.TitleCase(textBox1.Text);
                    if (textBox1.Text != formatted)
                    {
                        textBox1.Text = formatted;
                        textBox1.SelectionStart = Math.Min(pos, formatted.Length);
                    }
                };
            }

            // Ограничение ввода по символам
            textBox1.KeyPress += (s, ev) =>
            {
                if (char.IsControl(ev.KeyChar)) return;
                if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[А-Яа-яЁё\s\-]")) ev.Handled = true;
            };

            // Логин (textBox2) — ТОЛЬКО английские буквы и цифры
            textBox2.KeyPress += (s, ev) =>
            {
                if (char.IsControl(ev.KeyChar)) return;
                if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[a-zA-Z0-9]")) ev.Handled = true;
            };

            // Пароль (textBox3) — буквы и цифры
            textBox3.KeyPress += (s, ev) =>
            {
                if (char.IsControl(ev.KeyChar)) return;
                if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[a-zA-Zа-яА-ЯЁё0-9]")) ev.Handled = true;
            };

            // Снимаем выделение + скрываем служебные столбцы
            dataGridView1.DataBindingComplete += (s, ev) =>
            {
                if (dataGridView1.Columns.Contains("RoleID")) dataGridView1.Columns["RoleID"].Visible = false;
                if (dataGridView1.Columns.Contains("UserID")) dataGridView1.Columns["UserID"].Visible = false;
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            };

            // Поиск (если добавишь textBoxSearch)
            if (textBox4 != null) textBox4.TextChanged += (s, ev) => LoadData();

            // Кнопка СБРОС (button6)
            if (button6 != null)
            {
                button6.Click += (s, ev) =>
                {
                    if (textBox4 != null) textBox4.Clear();
                    textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
                    comboBox1.SelectedIndex = -1;
                    LoadData();
                };
            }

            dataGridView1.CellClick += DataGridView1_CellClick;

            LoadData();
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];

            textBox2.Text = row.Cells["Логин"].Value?.ToString() ?? "";
            textBox3.Text = row.Cells["Пароль"].Value?.ToString() ?? "";

            if (row.Cells["RoleID"].Value != null && row.Cells["RoleID"].Value != DBNull.Value)
                comboBox1.SelectedValue = Convert.ToInt32(row.Cells["RoleID"].Value);

            if (row.Cells["UserID"].Value != null)
            {
                int userId = Convert.ToInt32(row.Cells["UserID"].Value);
                try
                {
                    using (var conn = new MySqlConnection(ConnectionString))
                    {
                        conn.Open();
                        using (var cmd = new MySqlCommand("SELECT UserFullName FROM `User` WHERE UserID=@id", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", userId);
                            textBox1.Text = cmd.ExecuteScalar()?.ToString() ?? "";
                        }
                    }
                }
                catch { }
            }
        }

        private void LoadData()
        {
            string search = textBox4?.Text.Trim() ?? "";
            string sql = @"SELECT u.UserID AS 'UserID',
                                  u.UserFullName AS 'ФИО',
                                  u.UserLogin AS 'Логин',
                                  u.UserPassword AS 'Пароль',
                                  r.RoleID AS 'RoleID',
                                  r.RoleName AS 'Роль'
                           FROM `User` u
                           LEFT JOIN Role r ON r.RoleID = u.RoleID";

            if (!string.IsNullOrEmpty(search))
                sql += " WHERE u.UserFullName LIKE @s OR u.UserLogin LIKE @s";

            sql += " ORDER BY u.UserID";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                using (var adapter = new MySqlDataAdapter(sql, conn))
                {
                    if (!string.IsNullOrEmpty(search))
                        adapter.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");

                    var t = new DataTable();
                    adapter.Fill(t);

                    foreach (DataRow row in t.Rows)
                        row["ФИО"] = FioHelper.Shorten(row["ФИО"].ToString());

                    dataGridView1.DataSource = t;

                    if (dataGridView1.Columns.Contains("RoleID")) dataGridView1.Columns["RoleID"].Visible = false;
                    if (dataGridView1.Columns.Contains("UserID")) dataGridView1.Columns["UserID"].Visible = false;

                    if (label6 != null) label6.Text = t.Rows.Count.ToString();
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
        }

        private bool ValidateInputs()
        {
            string fio = textBox1.Text.Trim();
            string login = textBox2.Text.Trim();
            string password = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(fio) || !Regex.IsMatch(fio, @"^[А-Яа-яЁё\s\-]+$"))
            {
                MessageBox.Show("Поле «ФИО» должно содержать только русские буквы, пробелы и дефис.", "Ошибка");
                textBox1.Focus(); return false;
            }
            if (login.Length < 4 || login.Length > 32)
            {
                MessageBox.Show("Поле «Логин» — от 4 до 32 символов.", "Ошибка");
                textBox2.Focus(); return false;
            }
            if (password.Length < 8 || password.Length > 64)
            {
                MessageBox.Show("Поле «Пароль» — от 8 до 64 символов.", "Ошибка");
                textBox3.Focus(); return false;
            }
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль.", "Ошибка");
                comboBox1.Focus(); return false;
            }
            return true;
        }

        private void button2_Click(object sender, EventArgs e) // Добавить
        {
            if (!ValidateInputs()) return;

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var check = new MySqlCommand("SELECT COUNT(*) FROM `User` WHERE UserLogin=@l", conn))
                    {
                        check.Parameters.AddWithValue("@l", textBox2.Text.Trim());
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка");
                            return;
                        }
                    }

                    const string sql = @"INSERT INTO `User` (UserFullName, UserLogin, UserPassword, RoleID)
                                         VALUES (@fio, @login, @pwd, @role)";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fio", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@login", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@pwd", HashHelper.GetHash(textBox3.Text.Trim()));
                        cmd.Parameters.AddWithValue("@role", comboBox1.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                }
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); comboBox1.SelectedIndex = -1;
                LoadData();
                MessageBox.Show("Пользователь успешно добавлен!", "Успех");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка добавления:\n" + ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя.", "Внимание");
                return;
            }
            if (!ValidateInputs()) return;

            int userId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string sql = @"UPDATE `User` SET
                        UserFullName=@fio, UserLogin=@login,
                        UserPassword=@pwd, RoleID=@role
                        WHERE UserID=@id";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fio", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@login", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@pwd", HashHelper.GetHash(textBox3.Text.Trim()));
                        cmd.Parameters.AddWithValue("@role", comboBox1.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); comboBox1.SelectedIndex = -1;
                LoadData();
                MessageBox.Show("Пользователь успешно изменён!", "Успех");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка изменения:\n" + ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);

            if (userId == CurrentUser.UserID)
            {
                MessageBox.Show("Нельзя удалить свою учётную запись.", "Запрещено",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    using (var cmd = new MySqlCommand(
                        "SELECT RoleID FROM `User` WHERE UserID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        var roleObj = cmd.ExecuteScalar();
                        if (roleObj != null && Convert.ToInt32(roleObj) == 1) 
                        {
                            using (var checkAdmins = new MySqlCommand(
                                "SELECT COUNT(*) FROM `User` WHERE RoleID=1", conn))
                            {
                                int adminCount = Convert.ToInt32(checkAdmins.ExecuteScalar());
                                if (adminCount <= 1)
                                {
                                    MessageBox.Show(
                                        "Нельзя удалить последнего администратора системы.",
                                        "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                        }
                    }

                    using (var checkOrders = new MySqlCommand(
                        "SELECT COUNT(*) FROM `Order` WHERE UserID=@id", conn))
                    {
                        checkOrders.Parameters.AddWithValue("@id", userId);
                        int orderCount = Convert.ToInt32(checkOrders.ExecuteScalar());
                        if (orderCount > 0)
                        {
                            MessageBox.Show(
                                $"Нельзя удалить пользователя: за ним закреплено {orderCount} заказ(ов).\n\n" +
                                "Сначала переназначьте заказы другому сотруднику.",
                                "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    if (MessageBox.Show("Удалить пользователя?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;

                    using (var cmd = new MySqlCommand("DELETE FROM `User` WHERE UserID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            MessageBox.Show("Пользователь не найден.", "Ошибка");
                            return;
                        }
                    }
                }

                LoadData();
                MessageBox.Show("Пользователь удалён.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(
                    "Нельзя удалить пользователя: он используется в других таблицах " +
                    "(заказы, журналы и т.п.).",
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            admin adm = new admin();
            adm.Show();
            this.Close();
        }
    }
}
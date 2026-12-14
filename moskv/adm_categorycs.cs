using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class adm_categorycs : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
            "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b
        private DataGridViewPager _pager;
        private bool _loaded;

        public adm_categorycs()
        {
            InitializeComponent();
            Load += adm_categorycs_Load;
        }

        private void adm_categorycs_Load(object sender, EventArgs e)
        {

            if (label21 != null) label21.Text = CurrentUser.FullName;
            if (label20 != null) label20.Text = CurrentUser.Role;

            if (_loaded) return;
            _loaded = true;

            if (textBox1 != null) 
            {
                textBox1.MaxLength = 20;
                textBox1.KeyPress += (s, ev) => {
                    if (char.IsControl(ev.KeyChar)) return;
                    if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[А-Яа-яЁё\s\-]")) ev.Handled = true;
                };
            }
            if (textBox2 != null) // Наименование категории
            {
                textBox2.MaxLength = 20;
                textBox2.KeyPress += (s, ev) => {
                    if (char.IsControl(ev.KeyChar)) return;
                    if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[А-Яа-яЁё\s\-]")) ev.Handled = true;
                };
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.DataBindingComplete += (s, ev) =>
            {
                if (dataGridView1.Columns.Contains("ID"))
                    dataGridView1.Columns["ID"].Visible = false;
                ClearGridSelection();
            };

            _pager = new DataGridViewPager(
                dataGridView1, ConnectionString,
                @"SELECT CategoryID AS 'ID', CategoryName AS 'Наименование категории'
                  FROM Category {WHERE} ORDER BY CategoryName",
                @"SELECT COUNT(*) FROM Category {WHERE}", 10);

            if (textBox1 != null) textBox1.TextChanged += (s, ev) => ApplyFilter();
            if (button1 != null) button1.Click += Button1_Click;
            if (button2 != null) button2.Click += Button2_Click;
            if (button3 != null) button3.Click += Button3_Click;

            if (button4 != null)
            {
                button4.Click += (s, ev) =>
                {
                    textBox1.Clear();
                    textBox2.Clear();
                    ApplyFilter();
                };
            }

            dataGridView1.CellClick += (s, ev) =>
            {
                if (ev.RowIndex < 0) return;
                textBox2.Text = dataGridView1.Rows[ev.RowIndex].Cells["Наименование категории"].Value?.ToString() ?? "";
            };

            ApplyFilter();
        }

        private void ClearGridSelection()
        {
            if (dataGridView1.Rows.Count == 0) return;
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            BeginInvoke(new Action(() =>
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.CurrentCell = null;
                }
            }));
        }

        private void ApplyFilter()
        {
            if (_pager == null) return;
            string search = textBox1?.Text.Trim() ?? "";
            if (string.IsNullOrEmpty(search))
                _pager.SetFilter("");
            else
                _pager.SetFilter("WHERE CategoryName LIKE @s", new MySqlParameter("@s", "%" + search + "%"));
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            string name = textBox2?.Text.Trim() ?? "";

            if (name.Length < 3)
            {
                MessageBox.Show("Наименование категории должно быть не менее 3 символов.", "Ошибка");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("UPDATE Category SET CategoryName=@n WHERE CategoryID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                textBox1.Clear(); textBox2.Clear();
                _pager.Load();
                MessageBox.Show("Категория изменена!", "Успех");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            string name = textBox2?.Text.Trim() ?? "";
            if (name.Length < 3)
            {
                MessageBox.Show("Наименование категории должно быть не менее 3 символов.", "Ошибка");
                return;
            }
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var check = new MySqlCommand("SELECT COUNT(*) FROM Category WHERE CategoryName=@n", conn))
                    {
                        check.Parameters.AddWithValue("@n", name);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Такая категория уже есть.", "Ошибка");
                            return;
                        }
                    }
                    using (var cmd = new MySqlCommand("INSERT INTO Category (CategoryName) VALUES (@n)", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.ExecuteNonQuery();
                    }
                }
                textBox1.Clear(); textBox2.Clear();
                _pager.Load();
                MessageBox.Show("Категория добавлена!", "Успех");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Удалить категорию?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var check = new MySqlCommand("SELECT COUNT(*) FROM products WHERE CategoryID=@id", conn))
                    {
                        check.Parameters.AddWithValue("@id", id);
                        int count = Convert.ToInt32(check.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show($"Нельзя удалить категорию: к ней привязано {count} товаров.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    using (var cmd = new MySqlCommand("DELETE FROM Category WHERE CategoryID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                textBox1.Clear(); textBox2.Clear();
                _pager.Load();
                MessageBox.Show("Категория удалена!", "Успех");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            admin adm = new admin();
            adm.Show();
            this.Close();
        }
    }
}
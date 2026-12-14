using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class prosmotr_tovarov : Form
    {
        private DataGridViewPager _pager;
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b

        public prosmotr_tovarov()
        {
            InitializeComponent();
        }

        private void prosmotr_tovarov_Load(object sender, EventArgs e)
        {
            if (label21 != null) label21.Text = CurrentUser.FullName;
            if (label20 != null) label20.Text = CurrentUser.Role;

            if (_pager != null) return;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            if (pictureBox1 != null)
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }

            dataGridView1.DataBindingComplete += (s, ev) =>
            {
                BeginInvoke(new Action(() =>
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.CurrentCell = null;
                    button1.Enabled = false;
                }));
            };

            _pager = new DataGridViewPager(
                dataGridView1, ConnectionString,
                @"SELECT p.ProductArticleNumber AS 'Артикул',
                 p.ProductName AS 'Наименование',
                 p.ProductCost AS 'Цена',
                 p.ProductQuantityInStock AS 'Остаток'
          FROM products p
          {WHERE}
          ORDER BY p.ProductName ASC",
                @"SELECT COUNT(*) FROM products p {WHERE}", 10);

            if (comboBoxSort != null)
            {
                comboBoxSort.Items.Clear();
                comboBoxSort.Items.AddRange(new object[]
                {
                    "По названию (А-Я)",
                    "По названию (Я-А)",
                    "Цена: по возрастанию",
                    "Цена: по убыванию"
                });
                comboBoxSort.SelectedIndex = 0;
                comboBoxSort.SelectedIndexChanged += (s, ev) => ApplySort();
            }

            if (textBox1 != null) textBox1.TextChanged += (s, ev) => ApplyFilter();
            if (button2 != null) button2.Click += (s, ev) => ApplyFilter();

            button1.Enabled = false;

            dataGridView1.CellClick += (s, ev) =>
            {
                if (ev.RowIndex < 0) return;
                button1.Enabled = true;

                string article = dataGridView1.Rows[ev.RowIndex].Cells["Артикул"].Value?.ToString();
                if (string.IsNullOrEmpty(article)) return;

                int stock = Convert.ToInt32(dataGridView1.Rows[ev.RowIndex].Cells["Остаток"].Value ?? 0);
                int discount = 0;

                if (stock > 1000) discount = 20;
                else if (stock > 500) discount = 15;
                else if (stock > 200) discount = 10;

                if (labelDiscount != null)
                {
                    labelDiscount.Text = discount > 0 ? discount + "%" : "0%";
                    labelDiscount.ForeColor = discount > 0 ? Color.Red : Color.Black;
                }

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
                                    if (richTextBox1 != null)
                                    {
                                        richTextBox1.Text = reader.IsDBNull(0) ? "Нет описания" : reader.GetString(0);
                                    }

                                    string photoFile = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                    if (pictureBox1 != null && !string.IsNullOrEmpty(photoFile))
                                    {
                                        string path = Path.Combine(Application.StartupPath, "Images", photoFile);

                                        if (!File.Exists(path))
                                            path = Path.Combine(Application.StartupPath, photoFile);

                                        if (File.Exists(path))
                                        {
                                            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                                            {
                                                pictureBox1.Image = Image.FromStream(fs);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }
            };

            ApplyFilter();
        }

        private void ApplySort()
        {
            if (_pager == null || comboBoxSort == null) return;

            string order = "p.ProductName ASC";
            switch (comboBoxSort.SelectedIndex)
            {
                case 1: order = "p.ProductName DESC"; break;
                case 2: order = "p.ProductCost ASC"; break;
                case 3: order = "p.ProductCost DESC"; break;
            }

            _pager.SetOrderBy(order);
        }

        private void ApplyFilter()
        {
            if (_pager == null) return;
            string search = textBox1?.Text.Trim() ?? "";
            if (string.IsNullOrEmpty(search))
                _pager.SetFilter("");
            else
                _pager.SetFilter("WHERE p.ProductName LIKE @s",
                    new MySqlParameter("@s", "%" + search + "%"));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар в таблице.", "Внимание");
                return;
            }

            var row = dataGridView1.CurrentRow;
            string article = row.Cells["Артикул"].Value?.ToString();
            if (string.IsNullOrEmpty(article)) return;

            string name = row.Cells["Наименование"].Value?.ToString() ?? "";
            decimal cost = Convert.ToDecimal(row.Cells["Цена"].Value ?? 0m);
            int qty = numericUpDown1 != null ? (int)numericUpDown1.Value : 1;

            var existing = GlobalCart.Items.FirstOrDefault(i => i.Article == article);
            if (existing != null)
                existing.Quantity += qty;
            else
                GlobalCart.Items.Add(new CartItem
                {
                    Article = article,
                    Name = name,
                    Cost = cost,
                    Quantity = qty
                });

            var nz = new noviy_zakaz();
            nz.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            prodavan pr = new prodavan();
            pr.Show();
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { ApplyFilter(); }
    }
}
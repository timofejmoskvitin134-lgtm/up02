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
    public partial class dobavlenie_tovara : Form
    {
        private DataGridViewPager _pager;
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b
        private string _selectedPhotoName = "";

        public dobavlenie_tovara()
        {
            InitializeComponent();
            Load += dobavlenie_tovara_Load;
        }

        private void dobavlenie_tovara_Load(object sender, EventArgs e)
        {

            if (label21 != null) label21.Text = CurrentUser.FullName;
            if (label20 != null) label20.Text = CurrentUser.Role;

            // === КОНТРОЛЬ ВВОДА ===
            // Артикул (Английские буквы и цифры)
            textBox1.MaxLength = 50;
            textBox1.KeyPress += (s, ev) => {
                if (char.IsControl(ev.KeyChar)) return;
                if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[a-zA-Z0-9]")) ev.Handled = true;
            };

            // Название (Русские буквы, пробел, дефис)
            textBox5.MaxLength = 255;
            textBox5.KeyPress += (s, ev) => {
                if (char.IsControl(ev.KeyChar)) return;
                if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[А-Яа-яЁё\s\-]")) ev.Handled = true;
            };

            // Количество (Только цифры)
            textBox2.MaxLength = 6;
            textBox2.KeyPress += (s, ev) => {
                if (char.IsControl(ev.KeyChar)) return;
                if (!char.IsDigit(ev.KeyChar)) ev.Handled = true;
            };

            // Цена (Цифры и запятая/точка)
            textBox3.MaxLength = 10;
            textBox3.KeyPress += (s, ev) => {
                if (char.IsControl(ev.KeyChar)) return;
                if (!Regex.IsMatch(ev.KeyChar.ToString(), @"[0-9\,\.]")) ev.Handled = true;
            };

            // ComboBox только для выбора
            if (comboBox2 != null) comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox3 != null) comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox4 != null) comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;

            if (button8 != null)
                button8.Click += (s, ev) => { ClearInputs(); if (textBox4 != null) textBox4.Clear(); if (_pager != null) _pager.Load(); };

            if (_pager != null) return;

            LoadLookups();

            _pager = new DataGridViewPager(
                dataGridView1, ConnectionString,
                @"SELECT p.ProductArticleNumber AS 'Артикул',
                         p.ProductName AS 'Наименование',
                         p.ProductCost AS 'Цена',
                         m.ManufacturerName AS 'Производитель',
                         s.SupplierName AS 'Поставщик',
                         c.CategoryName AS 'Категория',
                         p.ProductQuantityInStock AS 'Остаток',
                         p.ProductStatus AS 'Статус'
                  FROM products p
                  LEFT JOIN Manufacturer m ON p.ManufacturerID=m.ManufacturerID
                  LEFT JOIN Supplier s ON p.SupplierID=s.SupplierID
                  LEFT JOIN Category c ON p.CategoryID=c.CategoryID
                  {WHERE}
                  ORDER BY p.ProductArticleNumber",
                @"SELECT COUNT(*) FROM products p
                  LEFT JOIN Category c ON p.CategoryID=c.CategoryID {WHERE}",
                10);

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.DataBindingComplete += (s, ev) => {
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            };

            if (textBox4 != null) textBox4.TextChanged += (s, ev) => ApplyFilter();

            if (button1 != null) button1.Click += ButtonAdd_Click;
            if (button4 != null) button4.Click += ButtonEdit_Click;
            if (button3 != null) button3.Click += ButtonDelete_Click;
            if (button2 != null) button2.Click += ButtonPhotoAdd_Click;
            if (button6 != null) button6.Click += ButtonPhotoEdit_Click;
            if (button7 != null) button7.Click += ButtonPhotoDelete_Click;

            if (pictureBox1 != null) { pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; pictureBox1.Cursor = Cursors.Hand; }

            dataGridView1.CellClick += DataGridView1_CellClick;

            ClearInputs(); // Очищаем поля при заходе
            _pager.Load();
        }

        private void LoadLookups()
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    if (comboBox3 != null)
                        using (var a = new MySqlDataAdapter("SELECT ManufacturerID, ManufacturerName FROM Manufacturer ORDER BY ManufacturerName", conn))
                        { var t = new DataTable(); a.Fill(t); comboBox3.DataSource = t; comboBox3.DisplayMember = "ManufacturerName"; comboBox3.ValueMember = "ManufacturerID"; }

                    if (comboBox4 != null)
                        using (var a = new MySqlDataAdapter("SELECT SupplierID, SupplierName FROM Supplier ORDER BY SupplierName", conn))
                        { var t = new DataTable(); a.Fill(t); comboBox4.DataSource = t; comboBox4.DisplayMember = "SupplierName"; comboBox4.ValueMember = "SupplierID"; }

                    if (comboBox2 != null)
                        using (var a = new MySqlDataAdapter("SELECT CategoryID, CategoryName FROM Category ORDER BY CategoryName", conn))
                        { var t = new DataTable(); a.Fill(t); comboBox2.DataSource = t; comboBox2.DisplayMember = "CategoryName"; comboBox2.ValueMember = "CategoryID"; }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка справочников: " + ex.Message); }
        }

        private void SelectComboByText(ComboBox cb, string text)
        {
            if (string.IsNullOrEmpty(text) || cb.DataSource == null) return;
            for (int i = 0; i < cb.Items.Count; i++)
            {
                var row = (DataRowView)cb.Items[i];
                if (row[cb.DisplayMember]?.ToString() == text) { cb.SelectedIndex = i; return; }
            }
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];

            textBox1.Text = row.Cells["Артикул"].Value?.ToString() ?? "";
            textBox5.Text = row.Cells["Наименование"].Value?.ToString() ?? "";
            textBox3.Text = row.Cells["Цена"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["Остаток"].Value?.ToString() ?? "";

            SelectComboByText(comboBox3, row.Cells["Производитель"].Value?.ToString());
            SelectComboByText(comboBox4, row.Cells["Поставщик"].Value?.ToString());
            SelectComboByText(comboBox2, row.Cells["Категория"].Value?.ToString());

            if (pictureBox1 != null) pictureBox1.Image = null;
            if (richTextBox1 != null) richTextBox1.Text = "";
            _selectedPhotoName = "";

            string art = row.Cells["Артикул"].Value?.ToString();
            if (!string.IsNullOrEmpty(art))
            {
                try
                {
                    using (var conn = new MySqlConnection(ConnectionString))
                    {
                        conn.Open();
                        using (var cmd = new MySqlCommand("SELECT ProductDescription, ProductPhoto FROM products WHERE ProductArticleNumber=@a", conn))
                        {
                            cmd.Parameters.AddWithValue("@a", art);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    if (richTextBox1 != null) richTextBox1.Text = reader.IsDBNull(0) ? "" : reader.GetString(0);
                                    string photoFile = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                    _selectedPhotoName = photoFile;

                                    if (pictureBox1 != null && !string.IsNullOrEmpty(photoFile))
                                    {
                                        string path = Path.Combine(Application.StartupPath, "Images", photoFile);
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
        }

        private const long MAX_PHOTO_SIZE = 5 * 1024 * 1024;
        private void SelectPhoto()
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var fileInfo = new FileInfo(ofd.FileName);
                    if (fileInfo.Length > MAX_PHOTO_SIZE) { MessageBox.Show("Файл слишком большой (макс 5 МБ)."); return; }
                    using (var testStream = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    using (var testImage = Image.FromStream(testStream)) { }

                    string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);

                    string art = textBox1.Text.Trim();
                    if (string.IsNullOrEmpty(art)) art = Guid.NewGuid().ToString().Substring(0, 8);
                    string ext = Path.GetExtension(ofd.FileName);
                    string newFileName = art + ext;
                    string destPath = Path.Combine(imagesFolder, newFileName);

                    File.Copy(ofd.FileName, destPath, true);
                    if (pictureBox1 != null) { if (pictureBox1.Image != null) pictureBox1.Image.Dispose(); pictureBox1.Image = Image.FromFile(destPath); }
                    _selectedPhotoName = newFileName;
                }
                catch (Exception ex) { MessageBox.Show("Ошибка фото:\n" + ex.Message); }
            }
        }

        private void ButtonPhotoAdd_Click(object sender, EventArgs e) => SelectPhoto();
        private void ButtonPhotoEdit_Click(object sender, EventArgs e) => SelectPhoto();
        private void ButtonPhotoDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить фото?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (pictureBox1 != null) pictureBox1.Image = null;
            _selectedPhotoName = "";
        }

        private void ApplyFilter()
        {
            if (_pager == null) return;
            string search = textBox4.Text.Trim();
            if (string.IsNullOrEmpty(search)) _pager.SetFilter("");
            else _pager.SetFilter("WHERE p.ProductName LIKE @s", new MySqlParameter("@s", "%" + search + "%"));
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            string art = textBox1.Text.Trim();
            string name = textBox5.Text.Trim();
            if (string.IsNullOrEmpty(art) || string.IsNullOrEmpty(name)) { MessageBox.Show("Заполните артикул и название."); return; }

            decimal cost; decimal.TryParse(textBox3.Text, out cost);
            int qty; int.TryParse(textBox2.Text, out qty);

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var check = new MySqlCommand("SELECT COUNT(*) FROM products WHERE ProductArticleNumber=@art", conn))
                    {
                        check.Parameters.AddWithValue("@art", art);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0) { MessageBox.Show("Товар с таким артикулом уже существует!"); return; }
                    }

                    const string sql = @"INSERT INTO products
                        (ProductArticleNumber, ProductName, ProductDescription, ProductQuantityInStock, ProductCost, CategoryID, ManufacturerID, SupplierID, ProductPhoto, ProductUnit, ProductStatus)
                        VALUES (@art, @name, @desc, @qty, @cost, @cat, @man, @sup, @photo, 'шт.', 'Новый')";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@art", art);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@desc", richTextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@cost", cost);
                        cmd.Parameters.AddWithValue("@cat", (object)comboBox2?.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@man", (object)comboBox3?.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@sup", (object)comboBox4?.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(_selectedPhotoName) ? (object)DBNull.Value : _selectedPhotoName);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs(); _pager.Load(); MessageBox.Show("Товар успешно добавлен!");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка добавления: " + ex.Message); }
        }

        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("Выберите товар."); return; }
            string art = dataGridView1.CurrentRow.Cells["Артикул"].Value?.ToString();
            string name = textBox5.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            decimal cost; decimal.TryParse(textBox3.Text, out cost);
            int qty; int.TryParse(textBox2.Text, out qty);

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string sql = @"UPDATE products SET ProductName=@name, ProductDescription=@desc, ProductQuantityInStock=@qty, ProductCost=@cost, CategoryID=@cat, ManufacturerID=@man, SupplierID=@sup, ProductPhoto=@photo WHERE ProductArticleNumber=@art";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@desc", richTextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@cost", cost);
                        cmd.Parameters.AddWithValue("@cat", (object)comboBox2?.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@man", (object)comboBox3?.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@sup", (object)comboBox4?.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(_selectedPhotoName) ? (object)DBNull.Value : _selectedPhotoName);
                        cmd.Parameters.AddWithValue("@art", art);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs(); _pager.Load(); MessageBox.Show("Товар успешно изменён!");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка изменения: " + ex.Message); }
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            string art = dataGridView1.CurrentRow.Cells["Артикул"].Value?.ToString();

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var checkOrders = new MySqlCommand("SELECT COUNT(*) FROM OrderProduct WHERE ProductArticleNumber=@a", conn))
                    {
                        checkOrders.Parameters.AddWithValue("@a", art);
                        if (Convert.ToInt32(checkOrders.ExecuteScalar()) > 0) { MessageBox.Show("Нельзя удалить: товар есть в заказах."); return; }
                    }

                    if (MessageBox.Show($"Удалить товар {art}?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                    using (var cmd = new MySqlCommand("DELETE FROM products WHERE ProductArticleNumber=@a", conn))
                    {
                        cmd.Parameters.AddWithValue("@a", art);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs(); _pager.Load(); MessageBox.Show("Товар удалён.");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }

        private void ClearInputs()
        {
            textBox1.Clear(); textBox5.Clear(); textBox2.Clear(); textBox3.Clear(); richTextBox1.Clear();
            if (pictureBox1 != null) pictureBox1.Image = null;
            _selectedPhotoName = "";
            if (comboBox2 != null) comboBox2.SelectedIndex = -1;
            if (comboBox3 != null) comboBox3.SelectedIndex = -1;
            if (comboBox4 != null) comboBox4.SelectedIndex = -1;
        }

        private void button5_Click(object sender, EventArgs e) { new tovaroved().Show(); this.Close(); }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) => SelectPhoto();
    }
}
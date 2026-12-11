using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class Form1 : Form
    {
        private const string ConnectionString =
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";

        private int failedAttempts = 0;
        private string currentCaptcha = "";
        private bool captchaVisible = false;
        private Timer blockTimer = new Timer();
        private int blockSecondsLeft = 0;

        public Form1()
        {
            InitializeComponent();

            // Настройка пароля
            if (textBox2 != null) textBox2.PasswordChar = '*';

            // Загружаем пользователей в ComboBox
            LoadUsersToCombo();
            //Блокировка на 10 секунд
            // Настройка таймера блокировки (10 секунд по ТЗ)
            blockTimer.Interval = 1000;
            blockTimer.Tick += BlockTimer_Tick;

            if (button3 != null) button3.Click += (s, e) => GenerateCaptcha();

            SetCaptchaVisible(false);
        }

        private void LoadUsersToCombo()
        {
            try
            {
                comboBox1.Items.Clear();
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT UserFullName FROM `User`", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            comboBox1.Items.Add(reader.GetString(0));
                    }
                }
                // Добавляем учетку по умолчанию
                comboBox1.Items.Add("admin (По умолчанию)");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message); }
        }

        private void SetCaptchaVisible(bool visible)
        {
            captchaVisible = visible;
            pictureBox2.Visible = visible;
            textBox3.Visible = visible;
            button3.Visible = visible;
            if (label5 != null) label5.Visible = visible;
            if (!visible) textBox3.Clear();
        }

        // Генерация капчи с 5 вариантами оформления
        private void GenerateCaptcha()
        {
            Random rnd = new Random();
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            currentCaptcha = "";
            for (int i = 0; i < 4; i++) currentCaptcha += chars[rnd.Next(chars.Length)];

            Bitmap bmp = new Bitmap(pictureBox2.Width, pictureBox2.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // 1. Фон (выбираем случайный из 5 цветов)
                Color[] bgColors = { Color.White, Color.LightGray, Color.LightBlue, Color.LightYellow, Color.MistyRose };
                g.Clear(bgColors[rnd.Next(5)]);

                // 2. Шум (точки)
                for (int i = 0; i < 150; i++)
                    bmp.SetPixel(rnd.Next(bmp.Width), rnd.Next(bmp.Height), Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256)));

                // 3. Линии шума
                for (int i = 0; i < 5; i++)
                    g.DrawLine(new Pen(Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256))), rnd.Next(bmp.Width), rnd.Next(bmp.Height), rnd.Next(bmp.Width), rnd.Next(bmp.Height));

                // 4. Символы (выбираем случайный шрифт из 5)
                string[] fonts = { "Arial", "Times New Roman", "Courier New", "Verdana", "Tahoma" };
                Font font = new Font(fonts[rnd.Next(5)], 20, FontStyle.Bold);

                for (int i = 0; i < 4; i++)
                {
                    // Наклоняем символы, чтобы они были не в одной линии
                    g.TranslateTransform(i * 20 + rnd.Next(5), rnd.Next(5) + 5);
                    g.RotateTransform(rnd.Next(-15, 15));
                    g.DrawString(currentCaptcha[i].ToString(), font, Brushes.DarkSlateBlue, 0, 0);
                    g.ResetTransform();
                }
            }
            pictureBox2.Image = bmp;
            textBox3.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fio = comboBox1.Text;
            string password = textBox2.Text;
            string captchaInput = textBox3.Text;

            if (string.IsNullOrEmpty(fio) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Выберите пользователя и введите пароль!", "Внимание");
                return;
            }

            // Если капча отображается, проверяем ее
            if (captchaVisible && !captchaInput.Equals(currentCaptcha, StringComparison.OrdinalIgnoreCase))
            {
                RegisterFailedAttempt("Неверная капча!");
                return;
            }

            bool isAdminDefault = fio.Contains("admin (По умолчанию)") && password == "admin";
            bool isDbUser = false;
            string role = "";

            if (!isAdminDefault)
            {
                try
                {
                    using (var conn = new MySqlConnection(ConnectionString))
                    {
                        conn.Open();
                        //Логика работы списка
                        // Ищем по ФИО
                        string sql = "SELECT UserPassword, RoleName FROM `User` u JOIN Role r ON u.RoleID = r.RoleID WHERE UserFullName = @fio";
                        using (var cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fio", fio);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string dbHash = reader["UserPassword"].ToString();
                                    string inputHash = HashHelper.GetHash(password);

                                    // Сравниваем хеш (или сам пароль, если БД старая)
                                    if (dbHash == inputHash || dbHash == password)
                                    {
                                        isDbUser = true;
                                        role = reader["RoleName"].ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }
            }

            if (isAdminDefault || isDbUser)
            {
                failedAttempts = 0;
                MessageBox.Show("Успешная авторизация!", "Успех");

                if (isAdminDefault) role = "Администратор";

                if (role == "Администратор") new admin().Show();
                else if (role == "Товаровед") new tovaroved().Show();
                else new prodavan().Show();

                this.Hide();
            }
            else
            {
                // Текст ошибки строго из ТЗ
                RegisterFailedAttempt("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormSettings fs = new FormSettings();
            fs.Show();
        }

            private void RegisterFailedAttempt(string message)
        {
            failedAttempts++;

            if (failedAttempts == 1 && !captchaVisible)
            {
                SetCaptchaVisible(true);
                GenerateCaptcha();
                MessageBox.Show(message + "\n\nВведите код с картинки.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Clear();
                textBox3.Clear();
            }
            else if (failedAttempts >= 2)
            {
                StartBlock();
            }
            else
            {
                MessageBox.Show(message + "\n\nПопробуйте снова.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                GenerateCaptcha();
                textBox3.Clear();
            }
        }

        private void StartBlock()
        {
            blockSecondsLeft = 10; 
            MessageBox.Show($"Система заблокирована на 10 секунд из-за неудачных попыток.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            comboBox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            button1.Enabled = false;

            blockTimer.Start();
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            blockSecondsLeft--;
            if (label5 != null) label5.Text = $"Блокировка: {blockSecondsLeft} сек.";

            if (blockSecondsLeft <= 0)
            {
                blockTimer.Stop();
                comboBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                button1.Enabled = true;

                failedAttempts = 0;
                GenerateCaptcha();
                textBox2.Clear();
                textBox3.Clear();
                if (label5 != null) label5.Text = "Введите код с картинки";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
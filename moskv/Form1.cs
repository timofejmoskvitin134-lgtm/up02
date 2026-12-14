using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class Form1 : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b

        private int failedAttempts = 0;
        private string currentCaptcha = "";
        private bool captchaVisible = false;
        private Timer blockTimer = new Timer();
        private int blockSecondsLeft = 0;

        public Form1()
        {
            InitializeComponent();

            if (textBox2 != null) textBox2.PasswordChar = '*';

            LoadUsersToCombo();

            blockTimer.Interval = 1000;
            blockTimer.Tick += BlockTimer_Tick;
            if (button3 != null) button3.Click += (s, e) => GenerateCaptcha();

            SetCaptchaVisible(false);
        }

        private void LoadUsersToCombo()
        {
            try
            {
                comboBox1.DataSource = null;
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var adapter = new MySqlDataAdapter("SELECT UserLogin FROM `User`", conn))
                    {
                        var t = new DataTable();
                        adapter.Fill(t);

                        // Добавляем учетку по умолчанию прямо в таблицу
                        DataRow defaultAdmin = t.NewRow();
                        defaultAdmin["UserLogin"] = "admin (По умолчанию)";
                        t.Rows.Add(defaultAdmin);

                        comboBox1.DataSource = t;
                        comboBox1.DisplayMember = "UserLogin";
                        comboBox1.ValueMember = "UserLogin";
                    }
                }
                comboBox1.SelectedIndex = -1;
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
                Color[] bgColors = { Color.White, Color.LightGray, Color.LightBlue, Color.LightYellow, Color.MistyRose };
                g.Clear(bgColors[rnd.Next(5)]);

                for (int i = 0; i < 150; i++)
                    bmp.SetPixel(rnd.Next(bmp.Width), rnd.Next(bmp.Height), Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256)));

                for (int i = 0; i < 5; i++)
                    g.DrawLine(new Pen(Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256))), rnd.Next(bmp.Width), rnd.Next(bmp.Height), rnd.Next(bmp.Width), rnd.Next(bmp.Height));

                string[] fonts = { "Arial", "Times New Roman", "Courier New", "Verdana", "Tahoma" };
                Font font = new Font(fonts[rnd.Next(5)], 20, FontStyle.Bold);

                for (int i = 0; i < 4; i++)
                {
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
            string login = comboBox1.Text;
            string password = textBox2.Text;
            string captchaInput = textBox3.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Выберите логин и введите пароль!", "Внимание");
                return;
            }

            if (captchaVisible && !captchaInput.Equals(currentCaptcha, StringComparison.OrdinalIgnoreCase))
            {
                RegisterFailedAttempt("Неверная капча!");
                return;
            }

            // 1. Проверка учетки по умолчанию (admin/admin)
            if (login == "admin (По умолчанию)" && password == "admin")
            {
                failedAttempts = 0;

                // Заполняем данные для отображения на формах
                CurrentUser.UserID = 999; // Служебный ID
                CurrentUser.FullName = "Администратор (По умолчанию)";
                CurrentUser.Role = "Администратор";

                MessageBox.Show($"Добро пожаловать, {CurrentUser.FullName}!", "Успех");
                new admin().Show();
                this.Hide();
                return;
            }

            // 2. Проверка пользователей из БД
            bool isDbUser = false;
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT u.UserID, u.UserFullName, u.UserPassword, r.RoleName 
                                   FROM `User` u 
                                   JOIN Role r ON u.RoleID = r.RoleID 
                                   WHERE u.UserLogin = @login";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbHash = reader["UserPassword"].ToString();
                                string inputHash = HashHelper.GetHash(password);

                                if (dbHash == inputHash || dbHash == password)
                                {
                                    isDbUser = true;

                                    // ЗАПОЛНЯЕМ ДАННЫЕ ПОЛЬЗОВАТЕЛЯ ДЛЯ ФОРМ
                                    CurrentUser.UserID = Convert.ToInt32(reader["UserID"]);
                                    CurrentUser.FullName = reader["UserFullName"].ToString();
                                    CurrentUser.Role = reader["RoleName"].ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка БД: " + ex.Message); return; }

            if (isDbUser)
            {
                failedAttempts = 0;
                MessageBox.Show($"Добро пожаловать, {CurrentUser.FullName} ({CurrentUser.Role})!", "Успех");

                if (CurrentUser.Role == "Администратор") new admin().Show();
                else if (CurrentUser.Role == "Товаровед") new tovaroved().Show();
                else new prodavan().Show();

                this.Hide();
            }
            else
            {
                RegisterFailedAttempt("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные.");
            }
        }

        private void RegisterFailedAttempt(string message)
        {
            failedAttempts++;
            if (failedAttempts == 1 && !captchaVisible)
            {
                SetCaptchaVisible(true);
                GenerateCaptcha();
                MessageBox.Show(message + "\n\nВведите код с картинки.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Clear(); textBox3.Clear();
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
            MessageBox.Show($"Система заблокирована на 10 секунд.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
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
                textBox2.Clear(); textBox3.Clear();
                if (label5 != null) label5.Text = "Введите код с картинки";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormSettings fs = new FormSettings();
            fs.Show();
        }
    }
}
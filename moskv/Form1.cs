using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class Form1 : Form
    {
        private const string ConnectionString =
           "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";

        private int failedAttempts = 0;
        private const int MAX_ATTEMPTS_BEFORE_BLOCK = 2;
        private Timer blockTimer = new Timer();
        private int blockSecondsLeft = 0;
        private const int BLOCK_SECONDS = 15;
        private string currentCaptchaAnswer = "";
        private bool captchaVisible = false;
        private Random rnd = new Random();
        private readonly string captchaFolder = Path.Combine(Application.StartupPath, "Captcha");

        public Form1()
        {
            InitializeComponent();

            textBox1.MaxLength = 32; 
            textBox2.MaxLength = 64; 


            textBox1.KeyPress += (s, ev) =>
            {
                if (char.IsControl(ev.KeyChar)) return;
                if (!System.Text.RegularExpressions.Regex.IsMatch(ev.KeyChar.ToString(), @"[a-zA-Z0-9]"))
                    ev.Handled = true;
            };

            textBox2.KeyPress += (s, ev) =>
            {
                if (char.IsControl(ev.KeyChar)) return;
                if (!System.Text.RegularExpressions.Regex.IsMatch(ev.KeyChar.ToString(), @"[a-zA-Zа-яА-Я0-9]"))
                    ev.Handled = true;
            };

            if (textBox2 != null)

            blockTimer.Interval = 1000;
            blockTimer.Tick += BlockTimer_Tick;
            button3.Click += (s, e) => LoadCaptcha();
            SetCaptchaVisible(false);
        }

        private void SetCaptchaVisible(bool visible)
        {
            captchaVisible = visible;
            pictureBox2.Visible = visible;
            textBox3.Visible = visible;
            button3.Visible = visible;
            if (label5 != null) label5.Visible = visible;
            if (!visible)
            {
                textBox3.Clear();
                currentCaptchaAnswer = "";
            }
        }

        private void LoadCaptcha()
        {
            try
            {
                if (!Directory.Exists(captchaFolder)) return;
                string[] extensions = { "*.png", "*.jpg", "*.jpeg", "*.bmp", "*.gif" };
                var files = extensions.SelectMany(ext => Directory.GetFiles(captchaFolder, ext)).ToList();

                if (files.Count == 0) return;

                string file = files[rnd.Next(files.Count)];
                currentCaptchaAnswer = Path.GetFileNameWithoutExtension(file);

                if (pictureBox2.Image != null)
                {
                    var old = pictureBox2.Image;
                    pictureBox2.Image = null;
                    old.Dispose();
                }
                using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    pictureBox2.Image = Image.FromStream(fs);
                }
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                textBox3.Clear();
            }
            catch { }
        }

        private bool CheckCaptcha()
        {
            return string.Equals(textBox3.Text.Trim(), currentCaptchaAnswer, StringComparison.OrdinalIgnoreCase);
        }

        // ==================== ВХОД ====================
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните логин и пароль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (captchaVisible)
            {
                if (string.IsNullOrEmpty(textBox3.Text.Trim()))
                {
                    MessageBox.Show("Введите код с картинки (капчу)!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox3.Focus();
                    return;
                }
                if (!CheckCaptcha())
                {
                    RegisterFailedAttempt("Неверная капча!");
                    return;
                }
            }

            // === ПРОВЕРКА В БАЗЕ ДАННЫХ ===
            string role = null;
            string fullNameFromDb = "";
            int userIdFromDb = 0;

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string sql = @"
                        SELECT u.UserID, u.UserPassword, u.UserFullName, r.RoleName 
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
                                string dbPassword = reader["UserPassword"].ToString();
                                string inputHash = HashHelper.GetHash(password); 
                                if (dbPassword == inputHash || dbPassword == password)
                                {
                                    role = reader["RoleName"].ToString();
                                    fullNameFromDb = reader["UserFullName"].ToString();
                                    userIdFromDb = Convert.ToInt32(reader["UserID"]);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message);
                return;
            }

            if (role != null)
            {
                // Сохраняем данные залогиненного пользователя
                CurrentUser.UserID = userIdFromDb;
                CurrentUser.FullName = fullNameFromDb;
                CurrentUser.Role = role;

                failedAttempts = 0;
                MessageBox.Show($"Добро пожаловать, {role}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                switch (role)
                {
                    case "Администратор": new admin().Show(); this.Hide(); break;
                    case "Товаровед": new tovaroved().Show(); this.Hide(); break;
                    case "Продавец": new prodavan().Show(); this.Hide(); break;
                    default:
                        MessageBox.Show("Неизвестная роль в базе данных.", "Ошибка");
                        break;
                }
            }
            else
            {
                RegisterFailedAttempt("Неверный логин или пароль!");
            }
        }

        private void RegisterFailedAttempt(string reason)
        {
            failedAttempts++;

            if (failedAttempts == 1 && !captchaVisible)
            {
                SetCaptchaVisible(true);
                LoadCaptcha();
                MessageBox.Show($"{reason}\n\nПопытка {failedAttempts} из {MAX_ATTEMPTS_BEFORE_BLOCK}.\nТеперь для входа потребуется ввести капчу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
                textBox1.Focus();
                return;
            }

            if (failedAttempts >= MAX_ATTEMPTS_BEFORE_BLOCK)
            {
                StartBlock();
                return;
            }

            MessageBox.Show($"{reason}\n\nПопытка {failedAttempts} из {MAX_ATTEMPTS_BEFORE_BLOCK}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            LoadCaptcha();
            textBox3.Clear(); textBox3.Focus();
        }

        // ==================== БЛОКИРОВКА ====================
        private void StartBlock()
        {
            blockSecondsLeft = BLOCK_SECONDS;
            MessageBox.Show($"Система заблокирована на {BLOCK_SECONDS} секунд из-за {MAX_ATTEMPTS_BEFORE_BLOCK} неудачных попыток.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            textBox1.Enabled = false; textBox2.Enabled = false; textBox3.Enabled = false;
            button1.Enabled = false; button2.Enabled = false; button3.Enabled = false;
            blockTimer.Start();
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            blockSecondsLeft--;
            if (label5 != null && captchaVisible)
                label5.Text = $"Блокировка: {blockSecondsLeft} сек.";

            if (blockSecondsLeft <= 0)
            {
                blockTimer.Stop();
                textBox1.Enabled = true; textBox2.Enabled = true; textBox3.Enabled = true;
                button1.Enabled = true; button2.Enabled = true; button3.Enabled = true;

                failedAttempts = 0;
                SetCaptchaVisible(true);
                LoadCaptcha();
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
                textBox1.Focus();

                if (label5 != null) label5.Text = "Введите код с картинки";
                MessageBox.Show("Блокировка снята. Для входа требуется логин, пароль и капча.", "Разблокировано", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
           FormSettings fs = new FormSettings();
            fs.Show();
        }
    }
}
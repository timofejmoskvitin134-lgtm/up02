using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DbInitializer.EnsureDatabase();
            while (true)
            {
                string host = string.IsNullOrEmpty(Properties.Settings.Default.DbHost) ? "127.0.0.1" : Properties.Settings.Default.DbHost;
                string user = string.IsNullOrEmpty(Properties.Settings.Default.DbUser) ? "root" : Properties.Settings.Default.DbUser;
                string pass = string.IsNullOrEmpty(Properties.Settings.Default.DbPass) ? "root" : Properties.Settings.Default.DbPass;

                string connStr = $"Server={host};Port=3306;Uid={user};Pwd={pass};CharSet=utf8mb4;";
                try
                {
                    using (var conn = new MySqlConnection(connStr)) { conn.Open(); }
                    DbInitializer.EnsureDatabase(); 
                    break; 
                }
                catch
                {
                    MessageBox.Show("Не удалось подключиться к СУБД. Проверьте настройки.", "Ошибка");
                    if (new FormSettings().ShowDialog() != DialogResult.OK)
                        return; 
                }
            }

            Application.Run(new Form1());
        }
    }
}
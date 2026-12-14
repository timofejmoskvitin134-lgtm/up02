using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public static class DbInitializer
    {
        private const string ServerConn =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";
=======
            "Server=127.0.0.1;Port=3306;Uid=root;Pwd=root;CharSet=utf8mb4;";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b
        private const string DbName = "db12";

        public static void EnsureDatabase()
        {
            try
            {
                using (var conn = new MySqlConnection(ServerConn))
                {
                    conn.Open();

                    using (var cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM information_schema.tables " +
                        "WHERE table_schema=@db AND table_name='products'", conn))
                    {
                        cmd.Parameters.AddWithValue("@db", DbName);
                        int exists = Convert.ToInt32(cmd.ExecuteScalar());

                        if (exists == 0)
                        {
                            RestoreFromEmbeddedScript(conn);
                            MessageBox.Show(
                                "База данных была повреждена или отсутствовала.\n" +
                                "Она автоматически восстановлена из встроенного скрипта.",
                                "Восстановление БД",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось проверить/восстановить базу данных:\n" + ex.Message +
                    "\n\nУбедитесь, что MySQL-сервер запущен, а логин/пароль в ConnectionString верные.",
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void RestoreFromEmbeddedScript(MySqlConnection conn)
        {
            var asm = Assembly.GetExecutingAssembly();

            string resourceName = asm.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("clocScript1.sql", StringComparison.OrdinalIgnoreCase));

            if (resourceName == null)
                throw new Exception(
                    "Встроенный ресурс 'clocScript1.sql' не найден. " +
                    "Проверьте, что файл добавлен с Build Action = Embedded Resource.\n" +
                    "Доступные ресурсы: " + string.Join(", ", asm.GetManifestResourceNames()));

            string sql;
            using (var stream = asm.GetManifestResourceStream(resourceName))
            using (var reader = new StreamReader(stream))
                sql = reader.ReadToEnd();

            var script = new MySqlScript(conn, sql);
            script.Execute();
        }
    }
}
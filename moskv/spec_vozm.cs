using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public partial class spec_vozm : Form
    {
        private const string ConnectionString =
<<<<<<< HEAD
            "Server=10.207.106.12;Port=3306;Database=db12;Uid=user12;Pwd=ma47;CharSet=utf8mb4;";

        private const string DbHost = "10.207.106.12";
        private const string DbPort = "3306";
        private const string DbName = "db12";
        private const string DbUser = "user12";
        private const string DbPassword = "ma47";
=======
            "Server=127.0.0.1;Port=3306;Database=db12;Uid=root;Pwd=root;CharSet=utf8mb4;";

        private const string DbHost = "127.0.0.1";
        private const string DbPort = "3306";
        private const string DbName = "db12";
        private const string DbUser = "root";
        private const string DbPassword = "root";
>>>>>>> 43029c41f966cda651aa8273e3dcfbcfb282fb5b

        public spec_vozm()
        {
            InitializeComponent();
            Load += spec_vozm_Load;
        }

        private void spec_vozm_Load(object sender, EventArgs e)
        {

            try
            {
                var tables = GetTableList();

                if (comboBox1 != null)
                {
                    comboBox1.Items.Clear();
                    foreach (var t in tables) comboBox1.Items.Add(t);
                    if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
                }

                if (comboBox2 != null)
                {
                    comboBox2.Items.Clear();
                    foreach (var t in tables) comboBox2.Items.Add(t);
                    if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка таблиц:\n" + ex.Message);
            }

            if (button1 != null) { button1.Click -= ButtonImport_Click; button1.Click += ButtonImport_Click; }
            if (button2 != null) { button2.Click -= ButtonExport_Click; button2.Click += ButtonExport_Click; }
            if (button3 != null) { button3.Click -= ButtonBackup_Click; button3.Click += ButtonBackup_Click; }
            if (button4 != null) { button4.Click -= ButtonRestore_Click; button4.Click += ButtonRestore_Click; }
        }

        private List<string> GetTableList()
        {
            var result = new List<string>();
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SHOW TABLES", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        result.Add(reader.GetString(0));
                }
            }
            return result;
        }

        private void ButtonImport_Click(object sender, EventArgs e)
        {
            if (comboBox1 == null || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу для импорта.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tableName = comboBox1.SelectedItem.ToString();

            var ofd = new OpenFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv|Все файлы (*.*)|*.*",
                Title = "Выберите CSV файл для импорта"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                if (lines.Length < 2)
                {
                    MessageBox.Show("Файл пуст или содержит только заголовок.", "Ошибка");
                    return;
                }

                string[] headers = lines[0].Split(';');
                for (int i = 0; i < headers.Length; i++)
                    headers[i] = headers[i].Trim().Trim('"');

                var nullableColumns = GetNullableColumns(tableName);

                int inserted = 0;
                int skipped = 0;

                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        for (int i = 1; i < lines.Length; i++)
                        {
                            if (string.IsNullOrWhiteSpace(lines[i])) continue;
                            var values = SplitCsvLine(lines[i]);

                            using (var cmd = new MySqlCommand())
                            {
                                cmd.Connection = conn;
                                cmd.Transaction = tran;

                                var placeholders = new List<string>();
                                for (int j = 0; j < headers.Length; j++)
                                {
                                    string p = "@p" + j;
                                    placeholders.Add(p);
                                    string val = j < values.Count ? values[j] : "";

                                    if (string.IsNullOrEmpty(val) &&
                                        nullableColumns.ContainsKey(headers[j]) &&
                                        nullableColumns[headers[j]])
                                        cmd.Parameters.AddWithValue(p, DBNull.Value);
                                    else
                                        cmd.Parameters.AddWithValue(p, val);
                                }

                                cmd.CommandText = $"INSERT IGNORE INTO `{tableName}` " +
                                    $"(`{string.Join("`, `", headers)}`) " +
                                    $"VALUES ({string.Join(",", placeholders)})";

                                try
                                {
                                    int res = cmd.ExecuteNonQuery();
                                    if (res > 0) inserted++;
                                    else skipped++;
                                }
                                catch { skipped++; }
                            }
                        }
                        tran.Commit();
                    }
                }

                MessageBox.Show(
                    $"Импорт завершён!\n\nТаблица: {tableName}\n" +
                    $"Добавлено: {inserted}\nПропущено (дубли/ошибки): {skipped}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка импорта:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> SplitCsvLine(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"'); i++;
                    }
                    else inQuotes = !inQuotes;
                }
                else if (c == ';' && !inQuotes)
                {
                    result.Add(sb.ToString()); sb.Clear();
                }
                else sb.Append(c);
            }
            result.Add(sb.ToString());
            return result;
        }

        private Dictionary<string, bool> GetNullableColumns(string tableName)
        {
            var result = new Dictionary<string, bool>();
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand($"SHOW COLUMNS FROM `{tableName}`", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader["Field"].ToString();
                        bool isNull = reader["Null"].ToString().Equals("YES", StringComparison.OrdinalIgnoreCase);
                        result[name] = isNull;
                    }
                }
            }
            return result;
        }

        private void ButtonExport_Click(object sender, EventArgs e)
        {
            if (comboBox2 == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу для экспорта.", "Внимание");
                return;
            }

            string tableName = comboBox2.SelectedItem.ToString();

            var sfd = new SaveFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv",
                FileName = $"{tableName}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                using (var conn = new MySqlConnection(ConnectionString))
                using (var adapter = new MySqlDataAdapter($"SELECT * FROM `{tableName}`", conn))
                {
                    var table = new DataTable();
                    adapter.Fill(table);

                    var headers = table.Columns.Cast<DataColumn>().Select(c => c.ColumnName);
                    sb.AppendLine(string.Join(";", headers));

                    foreach (DataRow row in table.Rows)
                    {
                        var cells = table.Columns.Cast<DataColumn>()
                            .Select(c => EscapeCsv(row[c]?.ToString() ?? ""));
                        sb.AppendLine(string.Join(";", cells));
                    }
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show(
                    $"Экспорт завершён!\n\nТаблица: {tableName}\nФайл: {sfd.FileName}",
                    "Успех");
                try { System.Diagnostics.Process.Start(sfd.FileName); } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта:\n" + ex.Message);
            }
        }

        private string EscapeCsv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (s.Contains(";") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        private void ButtonBackup_Click(object sender, EventArgs e)
        {
            string dumpPath = FindMySqlExecutable("mysqldump.exe");
            if (string.IsNullOrEmpty(dumpPath))
            {
                MessageBox.Show("mysqldump.exe не найден.\nУстановите MySQL Server.", "Ошибка");
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "SQL файл (*.sql)|*.sql",
                FileName = $"{DbName}_backup_{DateTime.Now:yyyyMMdd_HHmm}.sql"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = dumpPath,
                    Arguments = $"--host={DbHost} --port={DbPort} --user={DbUser} --password={DbPassword} " +
                                $"--routines --triggers --events --add-drop-table --databases {DbName}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    using (var fs = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        process.StandardOutput.BaseStream.CopyTo(fs);
                    }
                    string err = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        MessageBox.Show("Ошибка резервного копирования:\n" + err, "Ошибка");
                        return;
                    }
                }

                long sizeKb = new FileInfo(sfd.FileName).Length / 1024;
                MessageBox.Show(
                    $"Резервная копия создана!\n\nФайл: {sfd.FileName}\nРазмер: {sizeKb} КБ\n\n" +
                    "Восстановление из неё сработает, даже если БД полностью удалить.",
                    "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка бэкапа:\n" + ex.Message);
            }
        }

        private void ButtonRestore_Click(object sender, EventArgs e)
        {
            string mysqlPath = FindMySqlExecutable("mysql.exe");
            if (string.IsNullOrEmpty(mysqlPath))
            {
                MessageBox.Show("mysql.exe не найден.\nУстановите MySQL Server.", "Ошибка");
                return;
            }

            var ofd = new OpenFileDialog
            {
                Filter = "SQL файл (*.sql)|*.sql|Все файлы (*.*)|*.*",
                Title = "Выберите SQL файл для восстановления БД"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            if (MessageBox.Show(
                "ВНИМАНИЕ!\n\nВосстановление заменит текущие данные в базе.\n" +
                "Все несохранённые изменения будут потеряны.\n\nПродолжить?",
                "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = mysqlPath,
                    Arguments = $"--host={DbHost} --port={DbPort} --user={DbUser} --password={DbPassword}",
                    RedirectStandardInput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        fs.CopyTo(process.StandardInput.BaseStream);
                    }
                    process.StandardInput.Close();
                    string err = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        MessageBox.Show("Ошибка восстановления:\n" + err, "Ошибка");
                        return;
                    }
                }

                MessageBox.Show(
                    "База данных успешно восстановлена!\n\n" +
                    "Перезапустите приложение, чтобы увидеть изменения.",
                    "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка восстановления:\n" + ex.Message);
            }
        }

        private string FindMySqlExecutable(string exeName)
        {
            var basePaths = new[]
            {
                @"C:\Program Files\MySQL",
                @"C:\Program Files (x86)\MySQL",
                @"C:\ProgramData\MySQL"
            };

            foreach (var basePath in basePaths)
            {
                if (!Directory.Exists(basePath)) continue;
                try
                {
                    var found = Directory.GetFiles(basePath, exeName, SearchOption.AllDirectories)
                        .FirstOrDefault();
                    if (!string.IsNullOrEmpty(found)) return found;
                }
                catch { }
            }

            var pathVar = Environment.GetEnvironmentVariable("PATH") ?? "";
            foreach (var dir in pathVar.Split(';'))
            {
                if (string.IsNullOrWhiteSpace(dir)) continue;
                try
                {
                    var full = Path.Combine(dir.Trim(), exeName);
                    if (File.Exists(full)) return full;
                }
                catch { }
            }

            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = $"{exeName}|{exeName}|Все файлы (*.*)|*.*";
                ofd.Title = $"Не найден {exeName}. Укажите путь вручную:";
                if (ofd.ShowDialog() == DialogResult.OK)
                    return ofd.FileName;
            }
            return null;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            admin adm = new admin();
            adm.Show();
            this.Close();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace moskv
{
    public class DataGridViewPager
    {
        private readonly DataGridView _grid;
        private readonly string _connectionString;
        private readonly string _selectSql;
        private readonly string _countSql;
        private readonly int _pageSize;

        private int _pageIndex = 0;
        private int _totalRows = 0;
        private string _where = "";
        private MySqlParameter[] _parameters = new MySqlParameter[0];

        // Новое поле — SQL с изменённым ORDER BY
        private string _selectSql_Runtime = null;

        private Button _btnPrev;
        private Button _btnNext;
        private Label _lblPage;
        private Panel _panel;

        public int TotalPages
        {
            get
            {
                if (_totalRows == 0) return 1;
                return (int)Math.Ceiling((double)_totalRows / _pageSize);
            }
        }

        public DataGridViewPager(DataGridView grid, string connectionString,
            string selectSql, string countSql, int pageSize = 10)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _connectionString = connectionString;
            _selectSql = selectSql;
            _countSql = countSql;
            _pageSize = pageSize < 1 ? 1 : pageSize;

            CreateControls();
        }

        private void CreateControls()
        {
            Form form = _grid.FindForm();
            if (form == null) return;

            string panelName = "PagerPanel_" + _grid.Name;
            if (form.Controls.Find(panelName, false).Length > 0) return;

            const int panelHeight = 44;

            form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + panelHeight);

            _panel = new Panel
            {
                Name = panelName,
                Height = panelHeight,
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(235, 235, 235)
            };

            _btnPrev = CreateNavButton("◀ Назад", 10);
            _btnPrev.Click += (s, e) => { if (_pageIndex > 0) { _pageIndex--; Load(); } };

            _btnNext = CreateNavButton("Вперёд ▶", 116);
            _btnNext.Click += (s, e) => { if (_pageIndex < TotalPages - 1) { _pageIndex++; Load(); } };

            _lblPage = new Label
            {
                AutoSize = false,
                Height = 30,
                Width = 420,
                Left = 230,
                Top = 8,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Times New Roman", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            _panel.Controls.Add(_btnPrev);
            _panel.Controls.Add(_btnNext);
            _panel.Controls.Add(_lblPage);

            form.Controls.Add(_panel);
            _panel.BringToFront();
        }

        private Button CreateNavButton(string text, int left)
        {
            var btn = new Button
            {
                Text = text,
                Width = 98,
                Height = 30,
                Left = left,
                Top = 7,
                FlatStyle = FlatStyle.Flat,
                BackColor = SystemColors.Desktop,
                ForeColor = Color.White,
                Font = new Font("Times New Roman", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public void SetFilter(string whereClause, params MySqlParameter[] parameters)
        {
            _where = string.IsNullOrWhiteSpace(whereClause) ? "" : whereClause;
            _parameters = parameters ?? new MySqlParameter[0];
            _pageIndex = 0;
            Load();
        }

        /// <summary>
        /// Меняет ORDER BY без пересоздания пагинатора (форма не будет расти).
        /// </summary>
        public void SetOrderBy(string newOrderBy)
        {
            if (string.IsNullOrEmpty(newOrderBy)) return;

            int idx = _selectSql.LastIndexOf("ORDER BY", StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return;

            string prefix = _selectSql.Substring(0, idx);
            _selectSql_Runtime = prefix + "ORDER BY " + newOrderBy;

            _pageIndex = 0;
            Load();
        }

        public void Load()
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    string countSql = _countSql.Replace("{WHERE}", _where);
                    using (var cmd = new MySqlCommand(countSql, conn))
                    {
                        AddClonedParameters(cmd);
                        _totalRows = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (_pageIndex > TotalPages - 1)
                        _pageIndex = Math.Max(0, TotalPages - 1);

                    string baseSql = _selectSql_Runtime ?? _selectSql;
                    string selectSql = baseSql.Replace("{WHERE}", _where)
                        + " LIMIT @offset, @limit";

                    using (var adapter = new MySqlDataAdapter(selectSql, conn))
                    {
                        AddClonedParameters(adapter.SelectCommand);
                        adapter.SelectCommand.Parameters.AddWithValue("@offset", _pageIndex * _pageSize);
                        adapter.SelectCommand.Parameters.AddWithValue("@limit", _pageSize);

                        var table = new DataTable();
                        adapter.Fill(table);

                        _grid.DataSource = table;
                        _grid.AutoResizeColumns();
                    }
                }

                if (_lblPage != null)
                    _lblPage.Text = $"Страница {_pageIndex + 1} из {TotalPages}  •  Всего записей: {_totalRows}";
                if (_btnPrev != null) _btnPrev.Enabled = _pageIndex > 0;
                if (_btnNext != null) _btnNext.Enabled = _pageIndex < TotalPages - 1;

                UpdateExternalCountLabel();

                // Очистка выделения
                if (_grid.Rows.Count > 0)
                {
                    _grid.ClearSelection();
                    _grid.CurrentCell = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateExternalCountLabel()
        {

            try
            {
                Form form = _grid.FindForm();
                if (form == null) return;

                var allLabels = GetAllControls(form).OfType<Label>().ToList();
                var caption = allLabels.FirstOrDefault(l => l.Text.Contains("Количество записей"));
                if (caption == null) return;

                var sibling = caption.Parent.Controls.OfType<Label>()
    .Where(l => l != caption && l.Left > caption.Left
             && Math.Abs(l.Top - caption.Top) < 30)
    .OrderBy(l => l.Left - caption.Left)
    .FirstOrDefault();

                if (sibling != null)
                    sibling.Text = _totalRows.ToString();
            }
            catch { }
        }

        private static IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (var child in GetAllControls(c))
                    yield return child;
            }
        }

        private void AddClonedParameters(MySqlCommand cmd)
        {
            foreach (var p in _parameters)
                cmd.Parameters.Add(new MySqlParameter(p.ParameterName, p.Value));
        }
    }
}
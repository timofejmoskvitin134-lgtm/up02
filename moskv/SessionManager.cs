using System;
using System.Linq;
using System.Windows.Forms;

namespace moskv
{
    public static class SessionManager
    {
        private static Timer _idleTimer;
        private static Form _currentForm;
        private static bool _isFilterAdded = false;

        public static void Start(Form form)
        {
            _currentForm = form;

            int timeoutSec = Properties.Settings.Default.IdleTimeout > 0 ? Properties.Settings.Default.IdleTimeout : 30;

            if (_idleTimer != null) _idleTimer.Stop();

            _idleTimer = new Timer();
            _idleTimer.Interval = timeoutSec * 1000; 
            _idleTimer.Tick += IdleTimer_Tick;

            if (!_isFilterAdded)
            {
                Application.AddMessageFilter(new MouseKeyboardMessageFilter(ResetTimer));
                _isFilterAdded = true;
            }

            _idleTimer.Start();
        }

        private static void ResetTimer()
        {
            if (_idleTimer != null)
            {
                _idleTimer.Stop();
                _idleTimer.Start();
            }
        }

        private static void IdleTimer_Tick(object sender, EventArgs e)
        {
            _idleTimer.Stop();

            MessageBox.Show("Сеанс завершен из-за длительного бездействия. Войдите снова.",
                "Блокировка системы", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            CurrentUser.Clear();

            var openForms = Application.OpenForms.Cast<Form>().ToList();
            bool authFormFound = false;

            foreach (var form in openForms)
            {
                if (form is Form1)
                {
                    form.Show();
                    form.WindowState = FormWindowState.Normal;
                    form.BringToFront();
                    authFormFound = true;
                }
                else
                {
                    form.Close();
                }
            }

            if (!authFormFound)
            {
                new Form1().Show();
            }
        }
    }

    public class MouseKeyboardMessageFilter : IMessageFilter
    {
        private readonly Action _action;
        public MouseKeyboardMessageFilter(Action action) { _action = action; }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == 0x0100 || m.Msg == 0x0200 || m.Msg == 0x0201 || m.Msg == 0x020A)
                _action();
            return false;
        }
    }
}
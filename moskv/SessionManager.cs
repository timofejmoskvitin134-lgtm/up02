using System;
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

            new Form1().Show();
            _currentForm?.Close();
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
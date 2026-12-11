using System;
using System.Windows.Forms;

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

            Application.Run(new Form1());
        }
    }
}
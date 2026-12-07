using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // عشان الأرقام والتواريخ تنعرض بنفس الشكل (3.2839 و 2026-12-05)
            // مهما كانت إعدادات اللغة بالويندوز
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            AppData.LoadStartupFiles(Path.Combine(Application.StartupPath, "Data"));

            // دخول -> شاشة رئيسية -> إذا سجل خروج بنرجع لشاشة الدخول
            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;   // سكر شاشة الدخول بدون ما يدخل
                }

                using (MainForm main = new MainForm())
                {
                    main.ShowDialog();
                    if (!main.LoggedOut)
                        return;   // سكر البرنامج من زر X
                }
            }
        }
    }
}

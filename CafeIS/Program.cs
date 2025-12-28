using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace CafeIS
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа в приложение.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // глобальные обработчики ошибок – ставим самыми первыми[web:554]
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // стандартная конфигурация WinForms (.NET 6+)[web:563]
            ApplicationConfiguration.Initialize();

            Application.Run(new MainForm());
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception, isTerminating: false);
        }

        private static void CurrentDomain_UnhandledException(object? sender, UnhandledExceptionEventArgs e)
        {
            HandleException(e.ExceptionObject as Exception, isTerminating: e.IsTerminating);
        }

        private static void HandleException(Exception? ex, bool isTerminating)
        {
            if (ex == null)
                return;

            Trace.WriteLine(
                $"[UNHANDLED] {(isTerminating ? "Terminating" : "Non-terminating")} exception:");
            Trace.WriteLine(ex);

            var message =
                "Произошла непредвиденная ошибка.\n\n" +
                ex.Message +
                "\n\nПодробности ошибки записаны в журнал.";

            MessageBox.Show(
                message,
                "Критическая ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}

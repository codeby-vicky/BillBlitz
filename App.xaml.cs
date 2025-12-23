using System;
using System.Windows;

namespace BillBlitz
{
    public partial class App : Application
    {
        public App()
        {
            // Hook up error handlers to catch startup crashes
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show("An unhandled error occurred: " + e.Exception.Message, "Crash Alert", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true; // Prevent the app from closing immediately
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                MessageBox.Show("A critical error occurred: " + ex.Message + "\n\n" + ex.StackTrace, "Critical Crash", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
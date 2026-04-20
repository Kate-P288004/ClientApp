// Localization Manager for Astronomical Processing Project
//
// Handles language settings for the application.
// Updates culture settings and refreshes UI.
// Supports globalisation using resource files.
// Works with English, French, and German languages.

using System.Globalization;
using System.Threading;
using System.Windows;
using Application = System.Windows.Application;

namespace ClientApp
{
    // Static class used to manage language settings
    public static class LocalizationManager
    {
        // Sets selected language for application
        public static void SetLanguage(string cultureCode)
        {
            // Create culture based on selected language
            var culture = new CultureInfo(cultureCode);

            // Apply culture to current thread
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            // Apply culture globally for all threads
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
        }

        // Reloads window to apply language changes
        public static void RefreshWindow(Window currentWindow)
        {
            // Create new instance of main window
            var newWindow = new MainWindow();

            // Set new window as main application window
            Application.Current.MainWindow = newWindow;

            // Show new window with updated language
            newWindow.Show();

            // Close current window
            currentWindow.Close();
        }
    }
}
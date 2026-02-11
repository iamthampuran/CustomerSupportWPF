using System;
using System.Windows;

namespace CustomerSupportWPF.Services
{
    /// <summary>
    /// Service for handling navigation between views
    /// </summary>
    public class NavigationService
    {
        private Window? _mainWindow;

        public event Action<object>? Navigated;

        /// <summary>
        /// Set the main window reference
        /// </summary>
        public void SetMainWindow(Window mainWindow)
        {
            _mainWindow = mainWindow;
        }

        /// <summary>
        /// Navigate to a view
        /// </summary>
        public void NavigateTo<T>() where T : Window, new()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var newWindow = new T();

                newWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;

                // Get current active window
                var currentWindow = Application.Current.Windows
                    .OfType<Window>()
                    .SingleOrDefault(w => w.IsActive);

                newWindow.Show();

                // Close current window safely
                currentWindow?.Close();

                _mainWindow = newWindow;
            });
        }




        /// <summary>
        /// Show dialog
        /// </summary>
        public bool? ShowDialog<T>(object? parameter = null) where T : Window, new()
        {
            var window = new T();
            
            if (_mainWindow != null)
            {
                window.Owner = _mainWindow;
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            return window.ShowDialog();
        }

        /// <summary>
        /// Show message box
        /// </summary>
        public MessageBoxResult ShowMessage(string message, string title, MessageBoxButton buttons = MessageBoxButton.OK, MessageBoxImage icon = MessageBoxImage.Information)
        {
            return MessageBox.Show(message, title, buttons, icon);
        }

        /// <summary>
        /// Show error message
        /// </summary>
        public void ShowError(string message, string title = "Error")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Show success message
        /// </summary>
        public void ShowSuccess(string message, string title = "Success")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Show confirmation dialog
        /// </summary>
        public bool ShowConfirmation(string message, string title = "Confirm")
        {
            var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }
    }
}

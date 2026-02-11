using System.Windows;
using CustomerSupportWPF.ViewModels;

namespace CustomerSupportWPF.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            
            var authService = App.GetService<Services.AuthService>();
            var navigationService = App.GetService<Services.NavigationService>();
            
            _viewModel = new LoginViewModel(authService, navigationService);
            DataContext = _viewModel;

            navigationService.SetMainWindow(this);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
        }
    }
}

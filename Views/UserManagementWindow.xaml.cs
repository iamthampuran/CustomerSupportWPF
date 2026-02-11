using System.Windows;
using CustomerSupportWPF.ViewModels;

namespace CustomerSupportWPF.Views
{
    public partial class UserManagementWindow : Window
    {
        public UserManagementWindow()
        {
            InitializeComponent();

            var authService = App.GetService<Services.AuthService>();
            var navigationService = App.GetService<Services.NavigationService>();

            DataContext = new UserManagementViewModel(authService, navigationService, this);
        }
    }
}

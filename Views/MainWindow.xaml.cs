using System.Windows;
using System.Windows.Input;
using CustomerSupportWPF.ViewModels;

namespace CustomerSupportWPF.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var authService = App.GetService<Services.AuthService>();
            var ticketService = App.GetService<Services.TicketService>();
            var navigationService = App.GetService<Services.NavigationService>();

            DataContext = new MainViewModel(authService, ticketService, navigationService);
            navigationService.SetMainWindow(this);
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var viewModel = (MainViewModel)DataContext;
            if (viewModel.SelectedTicket != null)
            {
                viewModel.ViewTicketCommand.Execute(null);
            }
        }
    }
}

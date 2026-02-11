using System;
using System.Windows;
using CustomerSupportWPF.ViewModels;

namespace CustomerSupportWPF.Views
{
    public partial class TicketDetailsWindow : Window
    {
        public TicketDetailsWindow(Guid ticketId)
        {
            InitializeComponent();

            var ticketService = App.GetService<Services.TicketService>();
            var authService = App.GetService<Services.AuthService>();
            var navigationService = App.GetService<Services.NavigationService>();

            DataContext = new TicketDetailsViewModel(ticketId, ticketService, authService, navigationService);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

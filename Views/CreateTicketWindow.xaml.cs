using System.Windows;
using CustomerSupportWPF.ViewModels;

namespace CustomerSupportWPF.Views
{
    public partial class CreateTicketWindow : Window
    {
        public CreateTicketWindow()
        {
            InitializeComponent();

            var ticketService = App.GetService<Services.TicketService>();
            var navigationService = App.GetService<Services.NavigationService>();

            DataContext = new CreateTicketViewModel(ticketService, navigationService, this);
        }
    }
}

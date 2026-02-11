using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CustomerSupportWPF.Models;
using CustomerSupportWPF.Services;
using CustomerSupportWPF.Views;

namespace CustomerSupportWPF.ViewModels
{
    /// <summary>
    /// ViewModel for Main Dashboard
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly TicketService _ticketService;
        private readonly NavigationService _navigationService;

        private ObservableCollection<Ticket> _tickets = new();
        private Ticket? _selectedTicket;
        private bool _isLoading;
        private string _userName = string.Empty;
        private string _userRole = string.Empty;
        private int _totalTickets;
        private int _openTickets;
        private int _inProgressTickets;
        private int _closedTickets;
        private string _searchText = string.Empty;

        public MainViewModel(AuthService authService, TicketService ticketService, NavigationService navigationService)
        {
            _authService = authService;
            _ticketService = ticketService;
            _navigationService = navigationService;

            // Initialize commands
            LoadTicketsCommand = new RelayCommand(async () => await LoadTicketsAsync());
            CreateTicketCommand = new RelayCommand(CreateTicket);
            ViewTicketCommand = new RelayCommand(ViewTicket, () => SelectedTicket != null);
            LogoutCommand = new RelayCommand(Logout);
            UserManagementCommand = new RelayCommand(OpenUserManagement, () => IsAdmin);
            RefreshCommand = new RelayCommand(async () => await LoadTicketsAsync());

            // Load user info
            if (_authService.CurrentUser != null)
            {
                UserName = _authService.CurrentUser.Name;
                UserRole = _authService.CurrentUser.Role;
            }

            // Load tickets on initialization
            _ = LoadTicketsAsync();
        }

        public ObservableCollection<Ticket> Tickets
        {
            get => _tickets;
            set => SetProperty(ref _tickets, value);
        }

        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set
            {
                SetProperty(ref _selectedTicket, value);
                ((RelayCommand)ViewTicketCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string UserRole
        {
            get => _userRole;
            set => SetProperty(ref _userRole, value);
        }

        public bool IsAdmin => _authService.IsAdmin;

        public int TotalTickets
        {
            get => _totalTickets;
            set => SetProperty(ref _totalTickets, value);
        }

        public int OpenTickets
        {
            get => _openTickets;
            set => SetProperty(ref _openTickets, value);
        }

        public int InProgressTickets
        {
            get => _inProgressTickets;
            set => SetProperty(ref _inProgressTickets, value);
        }

        public int ClosedTickets
        {
            get => _closedTickets;
            set => SetProperty(ref _closedTickets, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                FilterTickets();
            }
        }

        public ICommand LoadTicketsCommand { get; }
        public ICommand CreateTicketCommand { get; }
        public ICommand ViewTicketCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand UserManagementCommand { get; }
        public ICommand RefreshCommand { get; }

        private ObservableCollection<Ticket> _allTickets = new();

        private async System.Threading.Tasks.Task LoadTicketsAsync()
        {
            try
            {
                IsLoading = true;

                var tickets = await _ticketService.GetAllTicketsAsync();
                _allTickets = new ObservableCollection<Ticket>(tickets);
                Tickets = new ObservableCollection<Ticket>(tickets);

                // Update statistics
                TotalTickets = tickets.Count;
                OpenTickets = tickets.Count(t => t.Status == "Open");
                InProgressTickets = tickets.Count(t => t.Status == "InProgress");
                ClosedTickets = tickets.Count(t => t.Status == "Closed");
            }
            catch (UnauthorizedAccessException)
            {
                _navigationService.ShowError("Session expired. Please login again.");
                Logout();
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to load tickets: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void FilterTickets()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Tickets = new ObservableCollection<Ticket>(_allTickets);
            }
            else
            {
                var filtered = _allTickets.Where(t =>
                    t.TicketNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    t.Subject.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    t.Status.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    t.Priority.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                Tickets = new ObservableCollection<Ticket>(filtered);
            }
        }

        private void CreateTicket()
        {
            var result = _navigationService.ShowDialog<CreateTicketWindow>();
            if (result == true)
            {
                _ = LoadTicketsAsync();
            }
        }

        private void ViewTicket()
        {
            if (SelectedTicket == null) return;

            var window = new TicketDetailsWindow(SelectedTicket.Id);
            window.Closed += (s, e) => _ = LoadTicketsAsync();
            window.Show();
        }

        private void Logout()
        {
            _authService.Logout();
            _navigationService.NavigateTo<LoginWindow>();
        }

        private void OpenUserManagement()
        {
            var result = _navigationService.ShowDialog<UserManagementWindow>();
        }
    }
}

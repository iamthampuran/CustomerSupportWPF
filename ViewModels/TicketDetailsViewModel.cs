using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CustomerSupportWPF.Models;
using CustomerSupportWPF.Services;

namespace CustomerSupportWPF.ViewModels
{
    /// <summary>
    /// ViewModel for Ticket Details screen
    /// </summary>
    public class TicketDetailsViewModel : BaseViewModel
    {
        private readonly TicketService _ticketService;
        private readonly AuthService _authService;
        private readonly NavigationService _navigationService;
        private readonly Guid _ticketId;

        private TicketDetails? _ticket;
        private ObservableCollection<TicketHistoryItem> _history = new();
        private ObservableCollection<User> _availableAdmins = new();
        private User? _selectedAdmin;
        private string _selectedStatus = "Open";
        private string _comment = string.Empty;
        private bool _isLoading;

        public TicketDetailsViewModel(Guid ticketId, TicketService ticketService, AuthService authService, NavigationService navigationService)
        {
            _ticketId = ticketId;
            _ticketService = ticketService;
            _authService = authService;
            _navigationService = navigationService;

            SaveCommand = new RelayCommand(async () => await SaveAsync(), () => IsAdmin && !IsLoading);
            AddCommentCommand = new RelayCommand(async () => await AddCommentAsync(), () => !IsLoading && !string.IsNullOrWhiteSpace(Comment));
            DeleteTicketCommand = new RelayCommand(async () => await DeleteTicketAsync(), () => IsAdmin && !IsLoading);

            _ = LoadTicketAsync();
            if (IsAdmin)
            {
                _ = LoadAdminsAsync();
            }
        }

        public TicketDetails? Ticket
        {
            get => _ticket;
            set => SetProperty(ref _ticket, value);
        }

        public ObservableCollection<TicketHistoryItem> History
        {
            get => _history;
            set => SetProperty(ref _history, value);
        }

        public ObservableCollection<User> AvailableAdmins
        {
            get => _availableAdmins;
            set => SetProperty(ref _availableAdmins, value);
        }

        public User? SelectedAdmin
        {
            get => _selectedAdmin;
            set => SetProperty(ref _selectedAdmin, value);
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set => SetProperty(ref _selectedStatus, value);
        }

        public string Comment
        {
            get => _comment;
            set
            {
                SetProperty(ref _comment, value);
                ((RelayCommand)AddCommentCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
                ((RelayCommand)AddCommentCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteTicketCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsAdmin => _authService.IsAdmin;

        public List<string> StatusOptions => new() { "Open", "InProgress", "Closed" };

        public ICommand SaveCommand { get; }
        public ICommand AddCommentCommand { get; }
        public ICommand DeleteTicketCommand { get; }

        private async System.Threading.Tasks.Task LoadTicketAsync()
        {
            try
            {
                IsLoading = true;

                var ticket = await _ticketService.GetTicketByIdAsync(_ticketId);
                if (ticket != null)
                {
                    Ticket = ticket;
                    History = new ObservableCollection<TicketHistoryItem>(ticket.History.OrderByDescending(h => h.DateTime));
                    SelectedStatus = ticket.Status;
                }
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to load ticket: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async System.Threading.Tasks.Task LoadAdminsAsync()
        {
            try
            {
                var admins = await _authService.GetAllAdminsAsync();
                AvailableAdmins = new ObservableCollection<User>(admins);

                // Select current assigned admin if exists
                if (Ticket?.AssignedAdmin != null)
                {
                    SelectedAdmin = AvailableAdmins.FirstOrDefault(a => a.Name == Ticket.AssignedAdmin);
                }
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to load admins: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task SaveAsync()
        {
            if (Ticket == null) return;

            try
            {
                IsLoading = true;

                var request = new UpdateTicketRequest
                {
                    TicketId = Ticket.Id,
                    Subject = Ticket.Subject,
                    Description = Ticket.Description,
                    Priority = ConvertPriorityToInt(Ticket.Priority),
                    Status = SelectedStatus,
                    AssignedAdminId = SelectedAdmin?.Id
                };

                await _ticketService.UpdateTicketAsync(_ticketId, request);
                _navigationService.ShowSuccess("Ticket updated successfully!");

                // Reload ticket to get updated history
                await LoadTicketAsync();
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to update ticket: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async System.Threading.Tasks.Task AddCommentAsync()
        {
            if (Ticket == null || string.IsNullOrWhiteSpace(Comment)) return;

            try
            {
                IsLoading = true;

                // Add comment via update with current status
                var request = new UpdateTicketRequest
                {
                    TicketId = Ticket.Id,
                    Subject = Ticket.Subject,
                    Description = Ticket.Description + $"\n\n--- {_authService.CurrentUser?.Name} ({DateTime.Now:yyyy-MM-dd HH:mm}) ---\n{Comment.Trim()}",
                    Priority = ConvertPriorityToInt(Ticket.Priority),
                    Status = SelectedStatus,
                    AssignedAdminId = SelectedAdmin?.Id
                };

                await _ticketService.UpdateTicketAsync(_ticketId, request);
                _navigationService.ShowSuccess("Comment added successfully!");

                Comment = string.Empty;
                await LoadTicketAsync();
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to add comment: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async System.Threading.Tasks.Task DeleteTicketAsync()
        {
            if (Ticket == null) return;

            if (!_navigationService.ShowConfirmation($"Are you sure you want to delete ticket {Ticket.TicketNumber}?", "Delete Ticket"))
            {
                return;
            }

            try
            {
                IsLoading = true;

                await _ticketService.DeleteTicketAsync(_ticketId);
                _navigationService.ShowSuccess("Ticket deleted successfully!");
                
                // Close window (assumes parent will handle this)
                System.Windows.Application.Current.Windows.OfType<System.Windows.Window>()
                    .FirstOrDefault(w => w.DataContext == this)?.Close();
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to delete ticket: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private int ConvertPriorityToInt(string priority)
        {
            return priority switch
            {
                "Low" => 0,
                "Medium" => 1,
                "High" => 2,
                _ => 1
            };
        }
    }
}

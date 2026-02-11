using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using CustomerSupportWPF.Models;
using CustomerSupportWPF.Services;

namespace CustomerSupportWPF.ViewModels
{
    /// <summary>
    /// ViewModel for User Management screen
    /// </summary>
    public class UserManagementViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly NavigationService _navigationService;
        private readonly Window _window;

        private ObservableCollection<User> _users = new();
        private User? _selectedUser;
        private bool _isLoading;

        public UserManagementViewModel(AuthService authService, NavigationService navigationService, Window window)
        {
            _authService = authService;
            _navigationService = navigationService;
            _window = window;

            MakeAdminCommand = new RelayCommand(async () => await MakeAdminAsync(), () => SelectedUser != null && !IsLoading);
            CloseCommand = new RelayCommand(() => _window.Close());

            _ = LoadUsersAsync();
        }

        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public User? SelectedUser
        {
            get => _selectedUser;
            set
            {
                SetProperty(ref _selectedUser, value);
                ((RelayCommand)MakeAdminCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                ((RelayCommand)MakeAdminCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand MakeAdminCommand { get; }
        public ICommand CloseCommand { get; }

        private async System.Threading.Tasks.Task LoadUsersAsync()
        {
            try
            {
                IsLoading = true;

                var users = await _authService.GetAllUsersAsync();
                Users = new ObservableCollection<User>(users.OrderBy(u => u.Name));
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to load users: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async System.Threading.Tasks.Task MakeAdminAsync()
        {
            if (SelectedUser == null) return;

            if (!_navigationService.ShowConfirmation($"Are you sure you want to promote '{SelectedUser.Name}' to Admin?", "Confirm Promotion"))
            {
                return;
            }

            try
            {
                IsLoading = true;

                await _authService.MakeUserAdminAsync(SelectedUser.Id);
                _navigationService.ShowSuccess($"'{SelectedUser.Name}' has been promoted to Admin!");

                // Reload users
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to promote user: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}

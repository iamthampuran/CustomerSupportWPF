using System;
using System.Windows;
using System.Windows.Input;
using CustomerSupportWPF.Services;
using CustomerSupportWPF.Views;

namespace CustomerSupportWPF.ViewModels
{
    /// <summary>
    /// ViewModel for Login screen
    /// </summary>
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly NavigationService _navigationService;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private bool _isLoading;
        private string _errorMessage = string.Empty;

        public LoginViewModel(AuthService authService, NavigationService navigationService)
        {
            _authService = authService;
            _navigationService = navigationService;

            LoginCommand = new RelayCommand(async () => await LoginAsync(), () => !IsLoading && !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password));
            RegisterCommand = new RelayCommand(async () => await RegisterAsync(), () => !IsLoading);
        }

        public string Username
        {
            get => _username;
            set
            {
                SetProperty(ref _username, value);
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
                ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        private async System.Threading.Tasks.Task LoginAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var response = await _authService.LoginAsync(Username, Password);

                // Navigate to main window
                _navigationService.NavigateTo<MainWindow>();
                Application.Current.Windows
                .OfType<LoginWindow>()
                .FirstOrDefault()
                ?.Close();
            }
            catch (UnauthorizedAccessException)
            {
                ErrorMessage = "Invalid username or password";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async System.Threading.Tasks.Task RegisterAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Username and password are required";
                    return;
                }

                if (Password.Length < 6)
                {
                    ErrorMessage = "Password must be at least 6 characters";
                    return;
                }

                await _authService.RegisterAsync(Username, Password);
                _navigationService.ShowSuccess("Registration successful! You can now login.");
                
                // Clear password field
                Password = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}

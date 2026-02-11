using CustomerSupportWPF.Models;
using CustomerSupportWPF.Views;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace CustomerSupportWPF.Services
{
    /// <summary>
    /// Service for authentication and user management
    /// </summary>
    public class AuthService
    {
        private readonly ApiService _apiService;
        private LoginResponse? _currentUser;
        private NavigationService _navigationService;

        public AuthService(ApiService apiService, NavigationService navigationService)
        {
            _apiService = apiService;
            _navigationService = navigationService;

        }

        /// <summary>
        /// Current logged-in user
        /// </summary>
        public LoginResponse? CurrentUser => _currentUser;

        /// <summary>
        /// Check if user is admin
        /// </summary>
        public bool IsAdmin => _currentUser?.Role == "Admin";

        /// <summary>
        /// Check if user is logged in
        /// </summary>
        public bool IsLoggedIn => _currentUser != null;

        /// <summary>
        /// Login user
        /// </summary>
        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            var loginRequest = new LoginRequest
            {
                Name = username,
                Password = password
            };

            var response = await _apiService.PostAsync<LoginResponse>("authorization/login", loginRequest);
            
            if (response == null)
            {
                throw new Exception("Login failed. Please check your credentials.");
            }

            _currentUser = response;
            _apiService.SetAuthToken(response.Token);

            return response;
        }

        /// <summary>
        /// Register new user
        /// </summary>
        public async Task<string> RegisterAsync(string username, string password)
        {
            var registerRequest = new LoginRequest
            {
                Name = username,
                Password = password
            };

            var userId = await _apiService.PostAsync("authorization/register", registerRequest);
            return userId;
        }

        /// <summary>
        /// Logout current user
        /// </summary>
        public void Logout()
        {
            _currentUser = null;
            _apiService.ClearAuthToken();
        }

        /// <summary>
        /// Get all admin users
        /// </summary>
        public async Task<List<User>> GetAllAdminsAsync()
        {
            var admins = await _apiService.GetAsync<List<User>>("authorization/admins");
            return admins ?? new List<User>();
        }

        /// <summary>
        /// Get all regular users (non-admins)
        /// </summary>
        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = await _apiService.GetAsync<List<User>>("authorization/users");
            return users ?? new List<User>();
        }

        /// <summary>
        /// Promote user to admin
        /// </summary>
        public async Task<string> MakeUserAdminAsync(Guid userId)
        {
            var result = await _apiService.PutAsync($"authorization/make-admin/{userId}");
            return result;
        }
    }
}

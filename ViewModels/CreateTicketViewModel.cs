using System;
using System.Windows;
using System.Windows.Input;
using CustomerSupportWPF.Models;
using CustomerSupportWPF.Services;

namespace CustomerSupportWPF.ViewModels
{
    /// <summary>
    /// ViewModel for Create Ticket screen
    /// </summary>
    public class CreateTicketViewModel : BaseViewModel
    {
        private readonly TicketService _ticketService;
        private readonly NavigationService _navigationService;
        private readonly Window _window;

        private string _subject = string.Empty;
        private string _description = string.Empty;
        private int _selectedPriority = 1; // Medium by default
        private bool _isLoading;

        public CreateTicketViewModel(TicketService ticketService, NavigationService navigationService, Window window)
        {
            _ticketService = ticketService;
            _navigationService = navigationService;
            _window = window;

            SubmitCommand = new RelayCommand(async () => await SubmitAsync(), CanSubmit);
            CancelCommand = new RelayCommand(Cancel);
        }

        public string Subject
        {
            get => _subject;
            set
            {
                SetProperty(ref _subject, value);
                ((RelayCommand)SubmitCommand).RaiseCanExecuteChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                SetProperty(ref _description, value);
                ((RelayCommand)SubmitCommand).RaiseCanExecuteChanged();
            }
        }

        public int SelectedPriority
        {
            get => _selectedPriority;
            set => SetProperty(ref _selectedPriority, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                ((RelayCommand)SubmitCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand SubmitCommand { get; }
        public ICommand CancelCommand { get; }

        private bool CanSubmit()
        {
            return !IsLoading && !string.IsNullOrWhiteSpace(Subject) && !string.IsNullOrWhiteSpace(Description);
        }

        private async System.Threading.Tasks.Task SubmitAsync()
        {
            try
            {
                IsLoading = true;

                var request = new CreateTicketRequest
                {
                    Subject = Subject.Trim(),
                    Description = Description.Trim(),
                    Priority = SelectedPriority
                };

                await _ticketService.CreateTicketAsync(request);
                
                _navigationService.ShowSuccess("Ticket created successfully!");
                _window.DialogResult = true;
                _window.Close();
            }
            catch (Exception ex)
            {
                _navigationService.ShowError($"Failed to create ticket: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Cancel()
        {
            _window.DialogResult = false;
            _window.Close();
        }
    }
}

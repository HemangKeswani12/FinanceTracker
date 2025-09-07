 using System;
using System.Windows.Input;
using FinanceTracker.Helpers;
using FinanceTracker.Services;

namespace FinanceTracker.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthenticationService _authService;
        private string _username;
        private string _errorMessage;

        public string Username
        {
            get => _username;
            set => SetField(ref _username, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetField(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public event EventHandler LoginSuccessful;

        public LoginViewModel()
        {
            _authService = AuthenticationService.Instance;
            LoginCommand = new RelayCommand<object>(ExecuteLogin);
            RegisterCommand = new RelayCommand<object>(ExecuteRegister);
        }

        private void ExecuteLogin(object parameter)
        {
            var password = (parameter as System.Windows.Controls.PasswordBox)?.Password;
            
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Please enter username and password.";
                return;
            }

            if (_authService.Login(Username, password))
            {
                LoginSuccessful?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                ErrorMessage = "Invalid username or password.";
            }
        }

        private void ExecuteRegister(object parameter)
        {
            var password = (parameter as System.Windows.Controls.PasswordBox)?.Password;
            
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Please enter username and password.";
                return;
            }

            if (_authService.Register(Username, password))
            {
                ErrorMessage = "Registration successful. Please login.";
            }
            else
            {
                ErrorMessage = "Username already exists.";
            }
        }
    }
}
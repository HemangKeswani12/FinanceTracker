using System;
using System.Windows;
using System.Windows.Controls;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Views
{
    public partial class LoginView : UserControl
    {
        public event EventHandler LoginSuccessful;
        private LoginViewModel _viewModel;

        public LoginView()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            _viewModel.LoginSuccessful += (s, e) => LoginSuccessful?.Invoke(this, e);
            DataContext = _viewModel;
            
            // Wire up button events
            LoginButton.Click += LoginButton_Click;
            RegisterButton.Click += RegisterButton_Click;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.LoginCommand.CanExecute(PasswordBox))
            {
                _viewModel.LoginCommand.Execute(PasswordBox);
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.RegisterCommand.CanExecute(PasswordBox))
            {
                _viewModel.RegisterCommand.Execute(PasswordBox);
            }
        }
    }
}
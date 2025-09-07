 using System.Windows;
using FinanceTracker.Services;
using FinanceTracker.Views;

namespace FinanceTracker
{
    public partial class MainWindow : Window
    {
        private readonly AuthenticationService _authService;

        public MainWindow()
        {
            InitializeComponent();
            _authService = AuthenticationService.Instance;
            ShowLoginView();
        }

        private void ShowLoginView()
        {
            var loginView = new LoginView();
            loginView.LoginSuccessful += OnLoginSuccessful;
            ContentArea.Content = loginView;
            LogoutButton.Visibility = Visibility.Collapsed;
        }

        private void OnLoginSuccessful(object sender, System.EventArgs e)
        {
            ShowDashboard();
        }

        private void ShowDashboard()
        {
            var dashboardView = new DashboardView();
            ContentArea.Content = dashboardView;
            UserNameText.Text = $"Welcome, {_authService.CurrentUser?.Username}";
            LogoutButton.Visibility = Visibility.Visible;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _authService.Logout();
            ShowLoginView();
            UserNameText.Text = string.Empty;
        }
    }
}
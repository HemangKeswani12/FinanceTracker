 using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using FinanceTracker.Helpers;
using FinanceTracker.Models;
using FinanceTracker.Services;

namespace FinanceTracker.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly TransactionService _transactionService;
        private readonly InvestmentService _investmentService;
        private readonly AnalyticsService _analyticsService;
        private readonly AuthenticationService _authService;

        private decimal _totalIncome;
        private decimal _totalExpenses;
        private decimal _netWorth;
        private decimal _portfolioValue;
        private string _topExpenseCategory;
        private ObservableCollection<Alert> _alerts;

        public decimal TotalIncome
        {
            get => _totalIncome;
            set => SetField(ref _totalIncome, value);
        }

        public decimal TotalExpenses
        {
            get => _totalExpenses;
            set => SetField(ref _totalExpenses, value);
        }

        public decimal NetWorth
        {
            get => _netWorth;
            set => SetField(ref _netWorth, value);
        }

        public decimal PortfolioValue
        {
            get => _portfolioValue;
            set => SetField(ref _portfolioValue, value);
        }

        public string TopExpenseCategory
        {
            get => _topExpenseCategory;
            set => SetField(ref _topExpenseCategory, value);
        }

        public ObservableCollection<Alert> Alerts
        {
            get => _alerts;
            set => SetField(ref _alerts, value);
        }

        public ICommand RefreshCommand { get; }

        public DashboardViewModel()
        {
            _transactionService = new TransactionService();
            _investmentService = new InvestmentService();
            _analyticsService = new AnalyticsService();
            _authService = AuthenticationService.Instance;

            Alerts = new ObservableCollection<Alert>();
            RefreshCommand = new RelayCommand(ExecuteRefresh);

            LoadDashboardData();
        }

        private void ExecuteRefresh(object parameter)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            if (_authService.CurrentUser == null) return;

            var userId = _authService.CurrentUser.Id;
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Get transactions for current month
            var transactions = _transactionService.GetTransactionsByMonth(userId, currentMonth, currentYear);
            
            TotalIncome = transactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            TotalExpenses = transactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            NetWorth = TotalIncome - TotalExpenses;

            // Get portfolio value
            var investments = _investmentService.GetUserInvestments(userId);
            PortfolioValue = investments.Sum(i => i.TotalValue);

            // Get top expense category
            var topCategory = _analyticsService.GetTopExpenseCategory(userId, currentMonth, currentYear);
            TopExpenseCategory = topCategory?.ToString() ?? "N/A";

            // Generate alerts
            GenerateAlerts();
        }

        private void GenerateAlerts()
        {
            Alerts.Clear();

            if (TotalExpenses > TotalIncome)
            {
                Alerts.Add(new Alert
                {
                    Type = AlertType.Warning,
                    Title = "Overspending Alert",
                    Message = $"Your expenses ({TotalExpenses:C}) exceed your income ({TotalIncome:C}) this month."
                });
            }

            var concentrationAlert = _analyticsService.CheckPortfolioConcentration(_authService.CurrentUser.Id);
            if (concentrationAlert != null)
            {
                Alerts.Add(concentrationAlert);
            }
        }
    }
}
 using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using FinanceTracker.Helpers;
using FinanceTracker.Models;
using FinanceTracker.Services;

namespace FinanceTracker.ViewModels
{
    public class InvestmentViewModel : BaseViewModel
    {
        private readonly InvestmentService _investmentService;
        private readonly MarketDataService _marketDataService;
        private readonly AuthenticationService _authService;

        private ObservableCollection<Investment> _investments;
        private Investment _selectedInvestment;
        private string _name;
        private string _symbol;
        private InvestmentType _type;
        private string _sector;
        private decimal _purchasePrice;
        private int _quantity;
        private DateTime _purchaseDate;
        private decimal _totalPortfolioValue;
        private decimal _totalGainLoss;

        public ObservableCollection<Investment> Investments
        {
            get => _investments;
            set => SetField(ref _investments, value);
        }

        public Investment SelectedInvestment
        {
            get => _selectedInvestment;
            set
            {
                if (SetField(ref _selectedInvestment, value) && value != null)
                {
                    Name = value.Name;
                    Symbol = value.Symbol;
                    Type = value.Type;
                    Sector = value.Sector;
                    PurchasePrice = value.PurchasePrice;
                    Quantity = value.Quantity;
                    PurchaseDate = value.PurchaseDate;
                }
            }
        }

        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public string Symbol
        {
            get => _symbol;
            set => SetField(ref _symbol, value);
        }

        public InvestmentType Type
        {
            get => _type;
            set => SetField(ref _type, value);
        }

        public string Sector
        {
            get => _sector;
            set => SetField(ref _sector, value);
        }

        public decimal PurchasePrice
        {
            get => _purchasePrice;
            set => SetField(ref _purchasePrice, value);
        }

        public int Quantity
        {
            get => _quantity;
            set => SetField(ref _quantity, value);
        }

        public DateTime PurchaseDate
        {
            get => _purchaseDate;
            set => SetField(ref _purchaseDate, value);
        }

        public decimal TotalPortfolioValue
        {
            get => _totalPortfolioValue;
            set => SetField(ref _totalPortfolioValue, value);
        }

        public decimal TotalGainLoss
        {
            get => _totalGainLoss;
            set => SetField(ref _totalGainLoss, value);
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand UpdatePricesCommand { get; }

        public InvestmentViewModel()
        {
            _investmentService = new InvestmentService();
            _marketDataService = new MarketDataService();
            _authService = AuthenticationService.Instance;

            Investments = new ObservableCollection<Investment>();
            PurchaseDate = DateTime.Now;

            AddCommand = new RelayCommand(ExecuteAdd);
            UpdateCommand = new RelayCommand(ExecuteUpdate);
            DeleteCommand = new RelayCommand(ExecuteDelete);
            UpdatePricesCommand = new RelayCommand(ExecuteUpdatePrices);

            LoadInvestments();
        }

        private void LoadInvestments()
        {
            if (_authService.CurrentUser == null) return;

            var investments = _investmentService.GetUserInvestments(_authService.CurrentUser.Id);
            Investments.Clear();
            foreach (var investment in investments)
            {
                Investments.Add(investment);
            }

            CalculatePortfolioMetrics();
        }

        private void CalculatePortfolioMetrics()
        {
            TotalPortfolioValue = Investments.Sum(i => i.TotalValue);
            TotalGainLoss = Investments.Sum(i => i.GainLoss);
        }

        private void ExecuteAdd(object parameter)
        {
            if (_authService.CurrentUser == null || string.IsNullOrWhiteSpace(Name)) return;

            var investment = new Investment
            {
                UserId = _authService.CurrentUser.Id,
                Name = Name,
                Symbol = Symbol,
                Type = Type,
                Sector = Sector,
                PurchasePrice = PurchasePrice,
                CurrentPrice = PurchasePrice, // Initially same as purchase price
                Quantity = Quantity,
                PurchaseDate = PurchaseDate
            };

            _investmentService.AddInvestment(investment);
            LoadInvestments();
            ClearFields();
        }

        private void ExecuteUpdate(object parameter)
        {
            if (SelectedInvestment == null) return;

            SelectedInvestment.Name = Name;
            SelectedInvestment.Symbol = Symbol;
            SelectedInvestment.Type = Type;
            SelectedInvestment.Sector = Sector;
            SelectedInvestment.PurchasePrice = PurchasePrice;
            SelectedInvestment.Quantity = Quantity;
            SelectedInvestment.PurchaseDate = PurchaseDate;

            _investmentService.UpdateInvestment(SelectedInvestment);
            LoadInvestments();
        }

        private void ExecuteDelete(object parameter)
        {
            if (SelectedInvestment == null) return;

            _investmentService.DeleteInvestment(SelectedInvestment.Id);
            LoadInvestments();
            ClearFields();
        }

        private void ExecuteUpdatePrices(object parameter)
        {
            _marketDataService.UpdateMarketPrices(Investments.ToList());
            LoadInvestments();
        }

        private void ClearFields()
        {
            SelectedInvestment = null;
            Name = string.Empty;
            Symbol = string.Empty;
            Type = InvestmentType.Stock;
            Sector = string.Empty;
            PurchasePrice = 0;
            Quantity = 0;
            PurchaseDate = DateTime.Now;
        }
    }
}
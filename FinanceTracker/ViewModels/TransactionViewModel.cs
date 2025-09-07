 using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using FinanceTracker.Helpers;
using FinanceTracker.Models;
using FinanceTracker.Services;

namespace FinanceTracker.ViewModels
{
    public class TransactionViewModel : BaseViewModel
    {
        private readonly TransactionService _transactionService;
        private readonly AuthenticationService _authService;

        private ObservableCollection<Transaction> _transactions;
        private Transaction _selectedTransaction;
        private TransactionType _selectedType;
        private TransactionCategory _selectedCategory;
        private decimal _amount;
        private string _description;
        private DateTime _date;
        private string _mood;

        public ObservableCollection<Transaction> Transactions
        {
            get => _transactions;
            set => SetField(ref _transactions, value);
        }

        public Transaction SelectedTransaction
        {
            get => _selectedTransaction;
            set
            {
                if (SetField(ref _selectedTransaction, value) && value != null)
                {
                    SelectedType = value.Type;
                    SelectedCategory = value.Category;
                    Amount = value.Amount;
                    Description = value.Description;
                    Date = value.Date;
                    Mood = value.Mood;
                }
            }
        }

        public TransactionType SelectedType
        {
            get => _selectedType;
            set => SetField(ref _selectedType, value);
        }

        public TransactionCategory SelectedCategory
        {
            get => _selectedCategory;
            set => SetField(ref _selectedCategory, value);
        }

        public decimal Amount
        {
            get => _amount;
            set => SetField(ref _amount, value);
        }

        public string Description
        {
            get => _description;
            set => SetField(ref _description, value);
        }

        public DateTime Date
        {
            get => _date;
            set => SetField(ref _date, value);
        }

        public string Mood
        {
            get => _mood;
            set => SetField(ref _mood, value);
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public TransactionViewModel()
        {
            _transactionService = new TransactionService();
            _authService = AuthenticationService.Instance;

            Transactions = new ObservableCollection<Transaction>();
            Date = DateTime.Now;

            AddCommand = new RelayCommand(ExecuteAdd);
            UpdateCommand = new RelayCommand(ExecuteUpdate);
            DeleteCommand = new RelayCommand(ExecuteDelete);
            ClearCommand = new RelayCommand(ExecuteClear);

            LoadTransactions();
        }

        private void LoadTransactions()
        {
            if (_authService.CurrentUser == null) return;

            var transactions = _transactionService.GetUserTransactions(_authService.CurrentUser.Id);
            Transactions.Clear();
            foreach (var transaction in transactions)
            {
                Transactions.Add(transaction);
            }
        }

        private void ExecuteAdd(object parameter)
        {
            if (_authService.CurrentUser == null || Amount <= 0) return;

            var transaction = new Transaction
            {
                UserId = _authService.CurrentUser.Id,
                Type = SelectedType,
                Category = SelectedCategory,
                Amount = Amount,
                Description = Description,
                Date = Date,
                Mood = Mood
            };

            _transactionService.AddTransaction(transaction);
            LoadTransactions();
            ExecuteClear(null);
        }

        private void ExecuteUpdate(object parameter)
        {
            if (SelectedTransaction == null) return;

            SelectedTransaction.Type = SelectedType;
            SelectedTransaction.Category = SelectedCategory;
            SelectedTransaction.Amount = Amount;
            SelectedTransaction.Description = Description;
            SelectedTransaction.Date = Date;
            SelectedTransaction.Mood = Mood;

            _transactionService.UpdateTransaction(SelectedTransaction);
            LoadTransactions();
        }

        private void ExecuteDelete(object parameter)
        {
            if (SelectedTransaction == null) return;

            _transactionService.DeleteTransaction(SelectedTransaction.Id);
            LoadTransactions();
            ExecuteClear(null);
        }

        private void ExecuteClear(object parameter)
        {
            SelectedTransaction = null;
            SelectedType = TransactionType.Expense;
            SelectedCategory = TransactionCategory.Other;
            Amount = 0;
            Description = string.Empty;
            Date = DateTime.Now;
            Mood = string.Empty;
        }
    }
}   
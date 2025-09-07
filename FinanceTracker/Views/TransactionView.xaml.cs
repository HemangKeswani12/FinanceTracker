using System;
using System.Windows.Controls;
using FinanceTracker.Models;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Views
{
    public partial class TransactionView : UserControl
    {
        public TransactionView()
        {
            InitializeComponent();
            var viewModel = new TransactionViewModel();
            DataContext = viewModel;
            
            // Populate ComboBoxes with enum values
            TypeComboBox.ItemsSource = Enum.GetValues(typeof(TransactionType));
            TypeComboBox.SelectedIndex = 0;
            
            CategoryComboBox.ItemsSource = Enum.GetValues(typeof(TransactionCategory));
            CategoryComboBox.SelectedIndex = 0;
        }
    }
}
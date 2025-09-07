using System;
using System.Windows.Controls;
using FinanceTracker.Models;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Views
{
    public partial class InvestmentView : UserControl
    {
        public InvestmentView()
        {
            InitializeComponent();
            var viewModel = new InvestmentViewModel();
            DataContext = viewModel;
            
            // Populate ComboBox with enum values
            TypeComboBox.ItemsSource = Enum.GetValues(typeof(InvestmentType));
            TypeComboBox.SelectedIndex = 0;
        }
    }
}
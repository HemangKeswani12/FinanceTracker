using System.Windows.Controls;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            DataContext = new DashboardViewModel();
            
            // Load the views into frames
            TransactionFrame.Content = new TransactionView();
            InvestmentFrame.Content = new InvestmentView();
        }
    }
}
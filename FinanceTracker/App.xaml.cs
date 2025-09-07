 using System.Windows;
using FinanceTracker.Services;

namespace FinanceTracker
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Initialize database
            DatabaseService.Instance.InitializeDatabase();
        }
    }
}

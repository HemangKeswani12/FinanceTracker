 using System;
using System.Collections.Generic;
using System.Linq;
using FinanceTracker.Models;

namespace FinanceTracker.Services
{
    public class AnalyticsService
    {
        private readonly TransactionService _transactionService;
        private readonly InvestmentService _investmentService;

        public AnalyticsService()
        {
            _transactionService = new TransactionService();
            _investmentService = new InvestmentService();
        }

        public TransactionCategory? GetTopExpenseCategory(int userId, int month, int year)
        {
            var transactions = _transactionService.GetTransactionsByMonth(userId, month, year);
            
            var expenses = transactions
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .OrderByDescending(g => g.Sum(t => t.Amount))
                .FirstOrDefault();

            return expenses?.Key;
        }

        public Alert CheckPortfolioConcentration(int userId)
        {
            var investments = _investmentService.GetUserInvestments(userId);
            
            if (!investments.Any())
                return null;

            var totalValue = investments.Sum(i => i.TotalValue);
            var sectorGroups = investments
                .Where(i => !string.IsNullOrEmpty(i.Sector))
                .GroupBy(i => i.Sector)
                .Select(g => new
                {
                    Sector = g.Key,
                    Value = g.Sum(i => i.TotalValue),
                    Percentage = (g.Sum(i => i.TotalValue) / totalValue) * 100
                })
                .OrderByDescending(s => s.Percentage)
                .FirstOrDefault();

            if (sectorGroups != null && sectorGroups.Percentage > 40)
            {
                return new Alert
                {
                    Type = AlertType.Warning,
                    Title = "Portfolio Concentration Risk",
                    Message = $"Your portfolio has {sectorGroups.Percentage:F1}% exposure to {sectorGroups.Sector} sector. Consider diversifying."
                };
            }

            return null;
        }

        public Dictionary<string, decimal> GetSpendingPatterns(int userId)
        {
            var transactions = _transactionService.GetUserTransactions(userId);
            
            var patterns = transactions
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .ToDictionary(
                    g => g.Key.ToString(),
                    g => g.Sum(t => t.Amount)
                );

            return patterns;
        }

        public List<Alert> GenerateFinancialAlerts(int userId)
        {
            var alerts = new List<Alert>();

            // Check for overspending
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            var transactions = _transactionService.GetTransactionsByMonth(userId, currentMonth, currentYear);

            var income = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            var expenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

            if (expenses > income * 0.9m)
            {
                alerts.Add(new Alert
                {
                    UserId = userId,
                    Type = AlertType.Warning,
                    Title = "High Spending Alert",
                    Message = "Your expenses are approaching or exceeding your income. Consider reviewing your spending."
                });
            }

            // Check portfolio concentration
            var concentrationAlert = CheckPortfolioConcentration(userId);
            if (concentrationAlert != null)
            {
                concentrationAlert.UserId = userId;
                alerts.Add(concentrationAlert);
            }

            return alerts;
        }

        public decimal CalculateRealReturns(int userId, decimal inflationRate)
        {
            var investments = _investmentService.GetUserInvestments(userId);
            
            if (!investments.Any())
                return 0;

            var totalGainLoss = investments.Sum(i => i.GainLoss);
            var totalInvested = investments.Sum(i => i.PurchasePrice * i.Quantity);

            if (totalInvested == 0)
                return 0;

            var nominalReturn = (totalGainLoss / totalInvested) * 100;
            var realReturn = nominalReturn - inflationRate;

            return realReturn;
        }
    }
}
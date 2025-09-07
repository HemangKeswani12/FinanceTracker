 using System;
using System.Collections.Generic;
using System.Linq;
using FinanceTracker.Models;

namespace FinanceTracker.Services
{
    public class MarketDataService
    {
        private readonly Random _random = new Random();
        private readonly InvestmentService _investmentService;

        public MarketDataService()
        {
            _investmentService = new InvestmentService();
        }

        // Mock market data update - simulates fetching real market prices
        public void UpdateMarketPrices(List<Investment> investments)
        {
            foreach (var investment in investments)
            {
                // Simulate price movement (-5% to +5% change)
                var changePercent = (_random.NextDouble() - 0.5) * 0.1;
                var newPrice = investment.CurrentPrice * (decimal)(1 + changePercent);
                
                _investmentService.UpdateInvestmentPrice(investment.Id, newPrice);
            }
        }

        // Mock method to get market trends
        public Dictionary<string, string> GetSectorTrends()
        {
            var sectors = new Dictionary<string, string>
            {
                { "Technology", "Positive" },
                { "Healthcare", "Neutral" },
                { "Finance", "Negative" },
                { "Energy", "Positive" },
                { "Consumer", "Neutral" }
            };

            return sectors;
        }

        // Mock method to get inflation rate
        public decimal GetCurrentInflationRate()
        {
            // Return a mock inflation rate
            return 3.5m;
        }

        public List<MarketData> GetMarketData()
        {
            // Return mock market data
            var marketData = new List<MarketData>
            {
                new MarketData
                {
                    Symbol = "AAPL",
                    Price = 150.25m,
                    Change = 2.50m,
                    ChangePercentage = 1.69m,
                    Sector = "Technology",
                    NewsSentiment = "Positive",
                    UpdatedDate = DateTime.Now
                },
                new MarketData
                {
                    Symbol = "GOOGL",
                    Price = 2750.80m,
                    Change = -15.20m,
                    ChangePercentage = -0.55m,
                    Sector = "Technology",
                    NewsSentiment = "Neutral",
                    UpdatedDate = DateTime.Now
                }
            };

            return marketData;
        }
    }
}
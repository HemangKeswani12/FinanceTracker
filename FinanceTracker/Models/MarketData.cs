 using System;

namespace FinanceTracker.Models
{
    public class MarketData
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public decimal Price { get; set; }
        public decimal Change { get; set; }
        public decimal ChangePercentage { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string Sector { get; set; }
        public string NewsSentiment { get; set; } // Positive, Negative, Neutral
    }

    public class InflationData
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Rate { get; set; }
        public DateTime RecordedDate { get; set; }
    }
}
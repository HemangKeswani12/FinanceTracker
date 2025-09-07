 using System;

namespace FinanceTracker.Models
{
    public enum InvestmentType
    {
        Stock,
        MutualFund,
        Bond,
        RealEstate,
        Commodity,
        Cryptocurrency,
        Other
    }

    public class Investment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
        public InvestmentType Type { get; set; }
        public string Sector { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal CurrentPrice { get; set; }
        public int Quantity { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal TotalValue => CurrentPrice * Quantity;
        public decimal GainLoss => (CurrentPrice - PurchasePrice) * Quantity;
        public decimal GainLossPercentage => PurchasePrice > 0 ? ((CurrentPrice - PurchasePrice) / PurchasePrice) * 100 : 0;

        public Investment()
        {
            PurchaseDate = DateTime.Now;
        }
    }
}
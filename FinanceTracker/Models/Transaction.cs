 using System;

namespace FinanceTracker.Models
{
    public enum TransactionType
    {
        Income,
        Expense
    }

    public enum TransactionCategory
    {
        Groceries,
        Salaries,
        Utilities,
        Entertainment,
        Healthcare,
        Transportation,
        Shopping,
        Investment,
        Other
    }

    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public TransactionType Type { get; set; }
        public TransactionCategory Category { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Mood { get; set; } // For emotion tracking
        public DateTime CreatedDate { get; set; }

        public Transaction()
        {
            Date = DateTime.Now;
            CreatedDate = DateTime.Now;
        }
    }
}
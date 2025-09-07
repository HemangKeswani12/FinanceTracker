 using System;

namespace FinanceTracker.Models
{
    public enum AlertType
    {
        Warning,
        Info,
        Success,
        Critical
    }

    public class Alert
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public AlertType Type { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }

        public Alert()
        {
            CreatedDate = DateTime.Now;
            IsRead = false;
        }
    }
}
using System;
using System.Collections.Generic;

namespace LoanSystemApi.Models
{
    public class Loan
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BorrowerId { get; set; } = string.Empty;
        public decimal Principal { get; set; }
        public decimal Rate { get; set; }
        public int Term { get; set; }
        public string Type { get; set; } = "simple";
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public string? Purpose { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = "active";
        public decimal TotalInterest { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // In a real database, you might store Schedule differently, 
        // e.g., as a separate ScheduleItem entity or JSON string
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace Finlab.Models
{
    public class IncomeSource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SourceType { get; set; } = string.Empty; // POS, Invoice, Bank, Manual

        public string? ReferenceId { get; set; } // orderId, invoiceId, bank transactionId

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Currency { get; set; } = "EUR";

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string Status { get; set; } = "pending"; // paid, pending, overdue
    }
}

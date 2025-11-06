using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finlab.Models
{
    [Table("invoice")] // ✅ Tell EF Core to map to the existing table named "invoice"
    public class Invoice
    {
        [Column("invoice_id")] 
        public long InvoiceId { get; set; }

        [Column("business_id")]
        public int BusinessId { get; set; }

        [Column("type")]
        public string Type { get; set; } = string.Empty;

        [Column("issue_date")]
        public DateTime IssueDate { get; set; }

        [Column("due_date")]
        public DateTime DueDate { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("status")]
        public string Status { get; set; } = string.Empty;

        [Column("file_link")]
        public string FileLink { get; set; } = string.Empty;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}

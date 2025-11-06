using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finlab.Models
{
    [Table("bank_transactions")]
    public class BankTransaction
    {
        [Key]
        public int Id { get; set; }
        public int BusinessId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Unmatched";
        public int? MatchedIncomeId { get; set; }
    }
}

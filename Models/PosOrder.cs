using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finlab.Models
{
    [Table("PosOrders")]
    public class PosOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string OrderId { get; set; } = string.Empty;

        public string? CloudId { get; set; }
        public string? BranchId { get; set; }
        public string? EmployeeId { get; set; }
        public decimal? Total { get; set; }
        public string? Status { get; set; }

        public DateTime? Created { get; set; }
        public DateTime? Updated { get; set; }

        public string? PaymentMethod { get; set; }
    }
}

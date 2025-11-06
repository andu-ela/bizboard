using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finlab.Models
{
    [Table("sales")]
    public class Sale
    {
        [Key]
        [Column("sale_id")]
        public int SaleId { get; set; }

        [Column("business_id")]
        public int BusinessId { get; set; }

        [Column("sale_date")]
        public DateTime SaleDate { get; set; }

        [Column("type")]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Navigation
    }
}

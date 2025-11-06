using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finlab.Models
{
    [Table("Incomes")]
    public class Income
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IncomeId { get; set; }

        [Required]
        [StringLength(100)]
        public string Source { get; set; } = string.Empty;

    
        [StringLength(100)]
        public string? ReferenceNumber { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        public int? BusinessId { get; set; }

        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "timestamp with time zone")]
        public DateTime DateReceived { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(255)]
        public string? Description { get; set; }

        [ForeignKey(nameof(ReferenceNumber))]
        public virtual PosOrder? PosOrder { get; set; }
    }
}

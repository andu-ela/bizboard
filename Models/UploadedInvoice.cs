using System;
using System.ComponentModel.DataAnnotations;

namespace Finlab.Models
{
    public class UploadedInvoice
    {
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}

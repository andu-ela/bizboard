namespace Finlab.Models
{
    public enum ReminderStatus
    {
        Pending,
        Sent,
        Paid,
        Cancelled
    }

    public class InvoiceReminder
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public ReminderStatus Status { get; set; } = ReminderStatus.Pending;
        public DateTime? DueDate { get; set; }
        public string FileUrl { get; set; } = string.Empty;

        public DateTime? LastReminderSent { get; set; }
        public int ReminderCount { get; set; } = 0;
        public string? Notes { get; set; }

        // keep Priority as int since your service uses int
        public int Priority { get; set; } = 1;
    }
}

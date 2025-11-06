namespace Finlab.Models
{
    public class EmailIngestionSettings
    {
        public bool Enabled { get; set; }

        // Mailbox connection
        public string ImapHost { get; set; } = string.Empty;
        public int ImapPort { get; set; } = 993;
        public bool UseSsl { get; set; } = true;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Folder { get; set; } = "INBOX";

        // Defaults for created invoices
        public string DefaultType { get; set; } = "Income";
        public string DefaultStatus { get; set; } = "Pending";
        public int DefaultDueDays { get; set; } = 14;

        // Testing convenience
        public int PollSeconds { get; set; } = 60; // reduce in appsettings for testing
    }
}

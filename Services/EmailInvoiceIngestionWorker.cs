using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Finlab.Models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using Microsoft.Extensions.DependencyInjection;   // <-- important
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Finlab.Services
{
    public class EmailInvoiceIngestionWorker : BackgroundService
    {
        private readonly EmailIngestionSettings _settings;
        private readonly ILogger<EmailInvoiceIngestionWorker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;   // <-- use a scope factory

        public EmailInvoiceIngestionWorker(
            IOptions<EmailIngestionSettings> settings,
            ILogger<EmailInvoiceIngestionWorker> logger,
            IServiceScopeFactory scopeFactory)                 // <-- inject scope factory (not InvoiceService)
        {
            _settings = settings.Value;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var delay = TimeSpan.FromSeconds(Math.Max(5, _settings.PollSeconds));
            _logger.LogInformation("📧 Email ingestion worker started. Poll every {Seconds}s", delay.TotalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckInboxOnceAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error in EmailInvoiceIngestionWorker");
                }

                try
                {
                    await Task.Delay(delay, stoppingToken);
                }
                catch (TaskCanceledException) { /* shutting down */ }
            }
        }

        private async Task CheckInboxOnceAsync(CancellationToken ct)
        {
            using var client = new ImapClient();

            await client.ConnectAsync(
                _settings.ImapHost,
                _settings.ImapPort,
                _settings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls,
                ct);

            await client.AuthenticateAsync(_settings.Username, _settings.Password, ct);

            var folder = await client.GetFolderAsync(_settings.Folder, ct);
            await folder.OpenAsync(FolderAccess.ReadWrite, ct);

            var uids = await folder.SearchAsync(SearchQuery.NotSeen, ct);
            _logger.LogInformation("Found {Count} unseen email(s) in '{Folder}'", uids.Count, _settings.Folder);

            foreach (var uid in uids)
            {
                var msg = await folder.GetMessageAsync(uid, ct);
                var from = msg.From?.Mailboxes?.FirstOrDefault();
                var subject = msg.Subject ?? string.Empty;

                var amount = ExtractAmount(subject);
                var dueDate = ExtractDueDate(subject) ?? DateTime.UtcNow.AddDays(_settings.DefaultDueDays);

                // Resolve scoped services inside a scope
                using var scope = _scopeFactory.CreateScope();
                var invoiceService = scope.ServiceProvider.GetRequiredService<InvoiceService>();

                var invoice = new Invoice
                {
                    BusinessId = 1,
                    Type = _settings.DefaultType,   // "Income"/"Expense"
                    IssueDate = DateTime.UtcNow,
                    DueDate = dueDate,
                    Amount = amount,
                    Status = _settings.DefaultStatus, // "Pending"/"Paid"/"Overdue"
                    FileLink = string.Empty,
                    UpdatedAt = DateTime.UtcNow
                };

                await invoiceService.AddInvoiceAsync(invoice);
                _logger.LogInformation("✅ Created invoice #{Id} from email {From} | Subject: {Subject}",
                    invoice.InvoiceId, from?.Address, subject);

                // Mark email as seen (sync method for compatibility across MailKit versions)
                folder.AddFlags(uid, MessageFlags.Seen, true);
            }

            await client.DisconnectAsync(true, ct);
        }

        private static decimal ExtractAmount(string text)
        {
            // Matches 123 or 123.45 or 123,45
            var m = Regex.Match(text, @"(\d+(?:[.,]\d{1,2})?)");
            if (m.Success)
            {
                var normalized = m.Value.Replace(',', '.');
                if (decimal.TryParse(normalized, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out var d))
                    return d;
            }
            return 0m;
        }

        private static DateTime? ExtractDueDate(string text)
        {
            // Matches ISO date yyyy-mm-dd
            var m = Regex.Match(text, @"\b(20\d{2}-\d{2}-\d{2})\b");
            if (m.Success && DateTime.TryParse(m.Value, out var dt))
                return dt;
            return null;
        }
    }
}

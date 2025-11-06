public class CrmSyncService
{
    private readonly HttpClient _http;

    public CrmSyncService(HttpClient http)
    {
        _http = http;
    }

    public async Task NotifyPaymentReceived(string clientEmail, long invoiceId, decimal amount)
    {
        await _http.PostAsJsonAsync("https://crm.example.com/api/payments/received", new
        {
            clientEmail,
            invoiceId,
            amount,
            receivedAt = DateTime.UtcNow
        });
    }

    public async Task SendInvoiceReminder(string clientEmail, string pdfUrl)
    {
        await _http.PostAsJsonAsync("https://crm.example.com/api/reminders/send", new
        {
            clientEmail,
            pdfUrl,
            message = "Your invoice is due soon. Please review the attached file."
        });
    }
}

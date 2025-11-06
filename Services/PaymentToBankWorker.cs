using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Finlab.Services
{
    public class PaymentToBankWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PaymentToBankWorker> _logger;

        public PaymentToBankWorker(IServiceScopeFactory scopeFactory, ILogger<PaymentToBankWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🏦 PaymentToBankWorker started. Running every 30 minutes...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var invoiceService = scope.ServiceProvider.GetRequiredService<InvoiceService>();
                    var bankService = scope.ServiceProvider.GetRequiredService<BankService>();

                    var invoices = await invoiceService.GetInvoicesAsync();

                    foreach (var inv in invoices)
                    {
                        if (inv.Status == "Paid")
                        {
                            string type = inv.Type == "Income" ? "Credit" : "Debit";

                            await bankService.AddTransactionAsync(
                                inv.InvoiceId,
                                inv.BusinessId,
                                inv.Amount,
                                type,
                                $"Auto payment for invoice #{inv.InvoiceId}"
                            );

                            _logger.LogInformation($"💰 Invoice #{inv.InvoiceId} sent to bank transactions.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error moving payments to bank.");
                }

                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }
}

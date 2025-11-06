using System;
using System.Threading.Tasks;
using Npgsql;
using Microsoft.Extensions.Logging;

namespace Finlab.Services
{
    public class BankService
    {
        private readonly string _connectionString;
        private readonly ILogger<BankService> _logger;

        public BankService(string connectionString, ILogger<BankService> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public async Task AddTransactionAsync(long invoiceId, long businessId, decimal amount, string type, string description)
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                var cmd = new NpgsqlCommand(@"
                    INSERT INTO bank_transactions (invoice_id, business_id, amount, type, description, created_at)
                    VALUES (@invoiceId, @businessId, @amount, @type, @description, NOW());
                ", conn);

                cmd.Parameters.AddWithValue("@invoiceId", invoiceId);
                cmd.Parameters.AddWithValue("@businessId", businessId);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@description", description);

                await cmd.ExecuteNonQueryAsync();

                _logger.LogInformation($"🏦 Transaction saved for Invoice #{invoiceId} | {type} {amount:C}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to save bank transaction");
                throw;
            }
        }
   
   
    }
    
}

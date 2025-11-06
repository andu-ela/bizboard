using Finlab.Models;
using Npgsql;
using Dapper;

namespace Finlab.Services
{
    public class InvoiceService
    {
        private readonly string _connectionString;

        public InvoiceService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<long> AddInvoiceAsync(Invoice invoice)
        {
            // normalize
            invoice.Type = invoice.Type?.Trim().ToLower() == "expense" ? "Expense" : "Income";
            invoice.Status = invoice.Status?.Trim().ToLower() switch
            {
                "paid" => "Paid",
                "overdue" => "Overdue",
                _ => "Pending"
            };

            const string sql = @"
                INSERT INTO invoice
                    (business_id, type, issue_date, due_date, amount, status, file_link, updated_at)
                VALUES
                    (@BusinessId, @Type, @IssueDate, @DueDate, @Amount, @Status, @FileLink, @UpdatedAt)
                RETURNING invoice_id;";

            await using var conn = new NpgsqlConnection(_connectionString);
            var newId = await conn.ExecuteScalarAsync<long>(sql, invoice);
            return newId;
        }

        public async Task<IEnumerable<Invoice>> GetInvoicesAsync()
        {
            const string sql = @"SELECT invoice_id AS InvoiceId, business_id AS BusinessId, type, issue_date AS IssueDate,
                                        due_date AS DueDate, amount, status, file_link AS FileLink, updated_at AS UpdatedAt
                                 FROM invoice
                                 ORDER BY issue_date DESC;";
            await using var conn = new NpgsqlConnection(_connectionString);
            return await conn.QueryAsync<Invoice>(sql);
        }

        public async Task UpdateInvoiceFileAsync(long invoiceId, string fileUrl)
        {
            const string sql = @"UPDATE invoice SET file_link = @fileUrl, updated_at = NOW() WHERE invoice_id = @invoiceId;";
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync(sql, new { fileUrl, invoiceId });
        }
    }
}

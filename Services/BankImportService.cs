using Finlab.Data;
using Finlab.Models;
using System.Globalization;

namespace Finlab.Services
{
    public class BankImportService
    {
        private readonly ApplicationDbContext _context;
        public BankImportService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Parse CSV to transaction list
        public List<BankTransaction> ParseCsv(IFormFile file)
        {
            var transactions = new List<BankTransaction>();
            using var reader = new StreamReader(file.OpenReadStream());
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var cols = line.Split(',');
                if (cols.Length < 2 || !decimal.TryParse(cols[1], out var amount)) continue;
                transactions.Add(new BankTransaction
                {
                    TransactionDate = DateTime.Parse(cols[0], CultureInfo.InvariantCulture),
                    Amount = amount,
                    Description = cols.Length > 2 ? cols[2] : ""
                });
            }
            return transactions;
        }

        // Save uploaded bank transactions
        public void SaveTempTransactions(List<BankTransaction> tx, int businessId)
        {
            foreach (var t in tx) t.BusinessId = businessId;
            _context.BankTransactions.AddRange(tx);
            _context.SaveChanges();
        }

        public List<BankTransaction> GetPendingTransactions(int businessId)
            => _context.BankTransactions.Where(x => x.BusinessId == businessId && x.Status == "Unmatched").ToList();

        // Try to find matches between imported transactions and incomes
        public List<(BankTransaction, Income?)> SuggestMatches(List<BankTransaction> tx)
        {
            var incomes = _context.Incomes.ToList();
            var results = new List<(BankTransaction, Income?)>();

            foreach (var t in tx)
            {
                var match = incomes.FirstOrDefault(i =>
                    Math.Abs(i.Amount - t.Amount) < 0.01m &&
                    Math.Abs((i.DateReceived - t.TransactionDate).TotalDays) <= 1);

                results.Add((t, match));
            }
            return results;
        }

        // Mark transaction as reconciled
        public void Reconcile(int txId, int incomeId)
        {
            var tx = _context.BankTransactions.Find(txId);
            if (tx == null) return;
            tx.Status = "Matched";
            tx.MatchedIncomeId = incomeId;
            _context.SaveChanges();
        }
    }
}

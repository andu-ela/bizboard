using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Finlab.Data;
using Finlab.Models;
using Finlab.Services;
using System.Linq;
using System.IO;
using Newtonsoft.Json;

using System.Threading.Tasks;

namespace Finlab.Controllers
{
    public class IncomesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DotyposService _dotyposService;

        public IncomesController(ApplicationDbContext context, DotyposService dotyposService)
        {
            _context = context;
            _dotyposService = dotyposService;
        }

        // 🧾 List all incomes
        public async Task<IActionResult> Index(string? category)
        {
            var query = _context.Incomes.AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(x => x.Category == category);

            var incomes = await query
                .OrderByDescending(x => x.DateReceived)
                .ToListAsync();

            return View("~/Views/Finlab/Income.cshtml", incomes);
        }

        // ➕ Create new income (GET)
        public IActionResult Create()
        {
            return View("~/Views/Finlab/CreateIncome.cshtml");
        }

        // ➕ Create new income (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Income income)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Finlab/CreateIncome.cshtml", income);

            if (income.DateReceived.Kind == DateTimeKind.Unspecified)
                income.DateReceived = DateTime.SpecifyKind(income.DateReceived, DateTimeKind.Utc);
            else
                income.DateReceived = income.DateReceived.ToUniversalTime();

            income.CreatedAt = DateTime.UtcNow;

            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Income added successfully!";
            return RedirectToAction(nameof(Index));
        }
        // 📥 Import Bank Statement (CSV)
[HttpPost]
public async Task<IActionResult> ImportBankStatement(IFormFile file, int businessId = 1)
{
    if (file == null || file.Length == 0)
    {
        TempData["Error"] = "⚠️ Please upload a valid CSV file.";
        return RedirectToAction("Sales", new { businessId });
    }

    using var reader = new StreamReader(file.OpenReadStream());
    var suggestions = new List<object>();
    var lineNo = 0;

    while (!reader.EndOfStream)
    {
        var line = await reader.ReadLineAsync();
        if (lineNo++ == 0) continue; // skip header
        var parts = line.Split(',');
        if (parts.Length < 2) continue;

        DateTime.TryParse(parts[0], out var date);
        decimal.TryParse(parts[1], out var amount);

        var match = await _context.Incomes
            .FirstOrDefaultAsync(x =>
                x.BusinessId == businessId &&
                Math.Abs(x.Amount - amount) < 0.01m &&
                x.DateReceived.Date == date.Date
            );

        suggestions.Add(new
        {
            Date = date,
            Amount = amount,
            Match = match != null
        });
    }

    HttpContext.Session.SetString("BankSuggestions", JsonConvert.SerializeObject(suggestions));
    TempData["Success"] = "✅ Bank file processed — view suggested matches below.";
    return RedirectToAction("Sales", new { businessId });
}

        // 📋 Get Bank Suggestions
        [HttpGet]
        public IActionResult BankSuggestions()
        {
            var json = HttpContext.Session.GetString("BankSuggestions");
            if (string.IsNullOrEmpty(json))
                return Ok(new object[0]);

            return Content(json, "application/json");
        }


// 🔄 Reconcile Bank Transaction
[HttpPost]
public async Task<IActionResult> Reconcile([FromBody] ReconcileRequest req)
{
    var income = new Income
    {
        BusinessId = req.BusinessId,
        Source = "Bank",
        Category = "Import",
        PaymentMethod = "Bank",
        Amount = req.Amount,
        DateReceived = req.Date,
        CreatedAt = DateTime.UtcNow
    };

    _context.Incomes.Add(income);
    await _context.SaveChangesAsync();

    return Ok(new { message = "✅ Reconciled successfully!" });
}

public class ReconcileRequest
{
    public int BusinessId { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
}


        // 📊 Monthly chart
        [HttpGet]
        public async Task<IActionResult> GetMonthlyIncomeData()
        {
            try
            {
                var incomes = await _context.Incomes
                    .Where(i => i.DateReceived != default(DateTime))
                    .ToListAsync();

                var monthlyData = incomes
                    .GroupBy(i => new { i.DateReceived.Year, i.DateReceived.Month })
                    .Select(g => new
                    {
                        Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                        Total = g.Sum(i => i.Amount)
                    })
                    .OrderBy(x => x.Month)
                    .ToList();

                return Json(monthlyData);
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Error in GetMonthlyIncomeData: " + ex.Message);
                return Json(new List<object>());
            }
        }

        // 📈 Daily chart data
        [HttpGet]
        public async Task<IActionResult> GetIncomeStats()
        {
            try
            {
                var today = DateTime.UtcNow.Date;

                var todayIncomes = await _context.Incomes
                    .Where(i => i.DateReceived.Date == today)
                    .ToListAsync();

                var cashToday = todayIncomes
                    .Where(i => i.PaymentMethod?.ToLower() == "cash")
                    .Sum(i => i.Amount);

                var cardToday = todayIncomes
                    .Where(i => i.PaymentMethod?.ToLower() == "bank" || i.PaymentMethod?.ToLower() == "card")
                    .Sum(i => i.Amount);

                var last7Days = DateTime.UtcNow.AddDays(-6).Date;
                var recentIncomes = await _context.Incomes
                    .Where(i => i.DateReceived.Date >= last7Days)
                    .ToListAsync();

                var dailyData = recentIncomes
                    .GroupBy(i => i.DateReceived.Date)
                    .Select(g => new
                    {
                        label = g.Key.ToString("dd/MM"),
                        cash = g.Where(x => x.PaymentMethod?.ToLower() == "cash").Sum(x => x.Amount),
                        card = g.Where(x => x.PaymentMethod?.ToLower() == "bank" || x.PaymentMethod?.ToLower() == "card").Sum(x => x.Amount)
                    })
                    .OrderBy(x => x.label)
                    .ToList();

                var data = new
                {
                    today = new { cash = cashToday, card = cardToday },
                    daily = dailyData
                };

                return Json(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Error in GetIncomeStats: " + ex.Message);
                return Json(new
                {
                    today = new { cash = 0, card = 0 },
                    daily = new List<object>()
                });
            }
        }

        // 🔄 Sync from POS
        [HttpPost]
        public async Task<IActionResult> SyncFromPos()
        {
            try
            {
                // ✅ FIXED: Removed invalid int assignment
                await _dotyposService.ImportSalesAsIncomeAsync();

                TempData["Success"] = "✅ POS sales synced successfully!";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ POS sync error: {ex.Message}");
                TempData["Error"] = "❌ Failed to sync POS data. Please check Dotypos configuration.";
            }

            return RedirectToAction(nameof(Index));
        }

        // 🔄 Sync from invoices
        [HttpPost]
        public async Task<IActionResult> SyncFromInvoices()
        {
            var paidInvoices = await _context.Invoices
                .Where(i => EF.Functions.ILike(i.Status.Trim(), "paid"))
                .Select(i => new
                {
                    i.InvoiceId,
                    i.Amount,
                    i.IssueDate,
                    i.DueDate,
                    i.Status
                })
                .ToListAsync();

            int count = 0;

            foreach (var invoice in paidInvoices)
            {
                bool exists = await _context.Incomes
                    .AnyAsync(x => x.ReferenceNumber == $"INV-{invoice.InvoiceId}");

                if (!exists)
                {
                    var income = new Income
                    {
                        Source = "Invoice",
                        ReferenceNumber = $"INV-{invoice.InvoiceId}",
                        Category = "Service",
                        PaymentMethod = "Bank",
                        Amount = invoice.Amount,
                        DateReceived = (invoice.DueDate != default ? invoice.DueDate : invoice.IssueDate).ToUniversalTime(),
                        Description = $"Invoice #{invoice.InvoiceId} marked as Paid"
                    };

                    _context.Incomes.Add(income);
                    count++;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"✅ {count} invoices synced successfully!";
            return RedirectToAction(nameof(Index));
        }
[HttpGet("totals/{businessId}")]
public async Task<IActionResult> GetTotals(int businessId)
{
    var now = DateTime.UtcNow;
    var today = now.Date;
    var monthStart = new DateTime(now.Year, now.Month, 1);
    var yearStart = new DateTime(now.Year, 1, 1);

    var query = _context.Incomes.Where(x => x.BusinessId == businessId);

    var totals = new
    {
        Today = await query.Where(x => x.DateReceived >= today).SumAsync(x => (decimal?)x.Amount) ?? 0,
        Month = await query.Where(x => x.DateReceived >= monthStart).SumAsync(x => (decimal?)x.Amount) ?? 0,
        Year = await query.Where(x => x.DateReceived >= yearStart).SumAsync(x => (decimal?)x.Amount) ?? 0
    };

    return Ok(totals);
}

        // 🧾 Combine Income + POS
        [HttpGet]
        public async Task<IActionResult> GetIncomeWithProducts()
        {
            var data = await (
                from inc in _context.Incomes
                join pos in _context.PosOrders on inc.ReferenceNumber equals pos.OrderId into posJoin
                from pos in posJoin.DefaultIfEmpty()
                select new
                {
                    Source = inc.Source ?? "POS",
                    Category = inc.Category ?? "Sales",
                    PaymentMethod = pos.PaymentMethod ?? inc.PaymentMethod ?? "Unknown",
                    Amount = pos.Total ?? inc.Amount,
                    DateReceived = inc.DateReceived != default ? inc.DateReceived : pos.Created,
                    Products = (
                        from item in _context.PosOrderItems
                        where pos.OrderId == item.OrderId
                        select item.ProductName + " x" + item.Quantity
                    ).ToList(),
                    OrderId = pos.OrderId
                }
            ).OrderByDescending(x => x.DateReceived).ToListAsync();

            var result = data.Select(x => new
            {
                source = x.Source,
                category = x.Category,
                paymentMethod = x.PaymentMethod,
                amount = x.Amount,
                dateReceived = x.DateReceived,
                description = (x.OrderId != null && x.Products.Any())
                    ? $"Order #{x.OrderId} — {string.Join(", ", x.Products)}"
                    : (x.Products.Any() ? string.Join(", ", x.Products) : "—")
            });

            return Json(result);
        }
// Controllers/IncomesController.cs
public async Task<IActionResult> Sales(int businessId)
{
    var incomes = await _context.Incomes
        .Where(i => i.BusinessId == businessId)
        .OrderByDescending(i => i.DateReceived)
        .ToListAsync();

    ViewBag.BusinessId = businessId;
    return View("~/Views/Finlab/Income.cshtml", incomes); // reuse the same view
}
// Controllers/IncomesController.cs
[HttpGet]
public IActionResult Create(int businessId = 1)
{
    ViewBag.BusinessId = businessId;
    return View("~/Views/Finlab/CreateIncome.cshtml");
}

[HttpPost]
[ValidateAntiForgeryToken]

        // ❌ Delete income
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var income = await _context.Incomes.FindAsync(id);
            if (income != null)
            {
                _context.Incomes.Remove(income);
                await _context.SaveChangesAsync();
                TempData["Success"] = "✅ Income deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Finlab.Models;
using Finlab.Data;
using Finlab.Services;

namespace Finlab.Controllers
{
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BankImportService _bankImportService;

        public SalesController(ApplicationDbContext context, BankImportService bankImportService)
        {
            _context = context;
            _bankImportService = bankImportService;
        }

        // 🧭 MAIN VIEW
        public IActionResult Index(int businessId, string? source)
        {
            var salesQuery = _context.Incomes
                .Where(x => x.BusinessId == businessId);

            if (!string.IsNullOrEmpty(source))
                salesQuery = salesQuery.Where(x => x.Source == source);

            var sales = salesQuery
                .OrderByDescending(x => x.DateReceived)
                .ToList();

            ViewBag.SelectedSource = source;
            ViewBag.BusinessId = businessId;

            return View("~/Views/Finlab/Sales.cshtml", sales);
        }

        // 📊 TOTALS API
        [HttpGet("/api/sales/totals/{businessId}")]
        public IActionResult GetSalesTotals(int businessId)
        {
            var today = DateTime.UtcNow.Date;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var startOfYear = new DateTime(today.Year, 1, 1);

            decimal Sum(int days, string method, DateTime? from = null)
            {
                var query = _context.Incomes.Where(x => x.BusinessId == businessId && x.PaymentMethod == method);
                if (from.HasValue)
                    query = query.Where(x => x.DateReceived >= from.Value);
                else
                    query = query.Where(x => x.DateReceived.Date == today);
                return query.Sum(x => (decimal?)x.Amount) ?? 0;
            }

            var cashToday = Sum(1, "Cash");
            var cardToday = Sum(1, "Card");
            var cashMonth = Sum(30, "Cash", startOfMonth);
            var cardMonth = Sum(30, "Card", startOfMonth);
            var cashYear = Sum(365, "Cash", startOfYear);
            var cardYear = Sum(365, "Card", startOfYear);

            return Json(new
            {
                today = new { cash = cashToday, card = cardToday, total = cashToday + cardToday },
                month = new { cash = cashMonth, card = cardMonth, total = cashMonth + cardMonth },
                year = new { cash = cashYear, card = cardYear, total = cashYear + cardYear }
            });
        }

        // 🟢 MANUAL SALE FORM
        public IActionResult CreateSale(int businessId)
        {
            var income = new Income
            {
                BusinessId = businessId,
                Source = "Manual",
                DateReceived = DateTime.UtcNow
            };
            return View("~/Views/Finlab/CreateSale.cshtml", income);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSale(Income model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Finlab/CreateSale.cshtml", model);

            model.Source = "Manual";
            model.CreatedAt = DateTime.UtcNow;
            model.DateReceived = model.DateReceived.ToUniversalTime();

            _context.Incomes.Add(model);
            _context.SaveChanges();

            TempData["Success"] = "Manual sale added successfully!";
            return RedirectToAction(nameof(Index), new { businessId = model.BusinessId });
        }

        // 🟣 POS WEBHOOK (automatic import)
        [HttpPost("/api/sales/pos-webhook")]
        public IActionResult PosWebhook([FromBody] PosSaleDto data)
        {
            if (data == null)
                return BadRequest("Invalid payload.");

            var income = new Income
            {
                BusinessId = data.BusinessId,
                Amount = data.Amount,
                PaymentMethod = data.PaymentMethod,
                DateReceived = data.Date,
                Source = "POS",
                CreatedAt = DateTime.UtcNow
            };

            _context.Incomes.Add(income);
            _context.SaveChanges();

            return Ok(new { success = true });
        }

        // 🟡 BANK IMPORT
        public IActionResult ImportBank(int businessId)
        {
            ViewBag.BusinessId = businessId;
            return View("~/Views/Finlab/BankImport.cshtml");
        }

        [HttpPost]
        public IActionResult ImportBank(IFormFile file, int businessId)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please upload a valid file.";
                return RedirectToAction("ImportBank", new { businessId });
            }

            var transactions = _bankImportService.ParseCsv(file);
            _bankImportService.SaveTempTransactions(transactions, businessId);

            return RedirectToAction("Reconcile", new { businessId });
        }

        // 🧾 RECONCILIATION VIEW
        public IActionResult Reconcile(int businessId)
        {
            var pending = _bankImportService.GetPendingTransactions(businessId);
            var matches = _bankImportService.SuggestMatches(pending);
            return View("~/Views/Finlab/Reconcile.cshtml", matches);
        }

        [HttpPost]
        public IActionResult ConfirmReconcile(int transactionId, int incomeId)
        {
            _bankImportService.Reconcile(transactionId, incomeId);
            TempData["Success"] = "Transaction reconciled successfully!";
            return RedirectToAction("Reconcile");
        }
    }

    // DTO for POS webhooks
    public class PosSaleDto
    {
        public int BusinessId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "";
        public DateTime Date { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc;
using Finlab.Services;
using Finlab.Data;
using System.Threading.Tasks;

namespace Finlab.Controllers
{
    public class DotyposController : Controller
    {
        private readonly DotyposService _dotyposService;
        private readonly ApplicationDbContext _context;

        public DotyposController(DotyposService dotyposService, ApplicationDbContext context)
        {
            _dotyposService = dotyposService;
            _context = context;
        }

        // 👥 GET: Customers from Dotypos API
        public async Task<IActionResult> Customers()
        {
            var customers = await _dotyposService.GetCustomersAsync();
            return View("~/Views/Finlab/Customers.cshtml", customers);
        }

        // 🔄 POST: Sync latest POS sales & import as Incomes
        [HttpPost("/SyncOrders")]
        public async Task<IActionResult> SyncOrders(int businessId = 1)
        {
            try
            {
                // ✅ Import new POS sales as Income entries directly
                await _dotyposService.ImportSalesAsIncomeAsync();

                TempData["Success"] = "✅ Sales successfully synced from Dotypos (POS)!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error syncing POS sales: {ex.Message}";
            }

            // Redirect to the main Sales dashboard
            return RedirectToAction("Index", "Sales", new { businessId });
        }
    }
}

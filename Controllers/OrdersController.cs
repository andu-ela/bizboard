using Microsoft.AspNetCore.Mvc;
using Finlab.Services;
using Finlab.Data;
using Finlab.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace Finlab.Controllers
{
    public class OrdersController : Controller
    {
        private readonly DotyposService _dotyposService;
        private readonly ApplicationDbContext _context;

        public OrdersController(DotyposService dotyposService, ApplicationDbContext context)
        {
            _dotyposService = dotyposService;
            _context = context;
        }

        // 🧾 MAIN VIEW - show all orders from DB
        public async Task<IActionResult> Index()
        {
            var orders = await _context.PosOrders
                .OrderByDescending(o => o.Created)
                .ToListAsync();

            return View("~/Views/Finlab/Orders.cshtml", orders);
        }

        // 🔄 MANUAL SYNC BUTTON - fetch real sales/orders from Dotypos API and save to DB
        [HttpPost]
        public async Task<IActionResult> Sync()
        {
            try
            {
                // ✅ Just await the import (no int return)
                await _dotyposService.ImportSalesAsIncomeAsync();
                TempData["Success"] = "✅ Successfully imported sales/orders from Dotypos!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Sync failed: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // 🧪 DEBUG - Get raw JSON of orders directly from API (for testing)
        public async Task<IActionResult> TestOrders()
        {
            try
            {
                var json = await _dotyposService.GetOrdersAsync();
                return Json(json);
            }
            catch (Exception ex)
            {
                return Content($"Error fetching test orders: {ex.Message}", "text/plain");
            }
        }

        // 🧪 DEBUG - test Dotypos access token
        public async Task<IActionResult> TestToken()
        {
            try
            {
                var token = await _dotyposService.GetAccessTokenAsync();
                return Content($"Access Token: {token}");
            }
            catch (Exception ex)
            {
                return Content($"Token Error: {ex.Message}");
            }
        }
    }
}

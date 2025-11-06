using Microsoft.AspNetCore.Mvc;
using Finlab.Services;
using Finlab.Models;   // <-- for Customer + CustomersResponse
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Finlab.Controllers
{
    public class CustomersController : Controller
    {
        private readonly DotyposService _dotyposService;

        public CustomersController(DotyposService dotyposService)
        {
            _dotyposService = dotyposService;
        }

        // Main action → returns customers in a Razor View
        public async Task<IActionResult> Index()
        {
            try
            {
    var customers = await _dotyposService.GetCustomersAsync();
    return View("~/Views/Finlab/Customers.cshtml", customers);
            }
            catch (Exception ex)
            {
                return Content($"Error: {ex.Message}", "text/plain");
            }
        }

        // Debug → just check if token works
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

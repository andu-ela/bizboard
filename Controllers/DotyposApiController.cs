using Microsoft.AspNetCore.Mvc;
using Finlab.Services;

namespace Finlab.Controllers
{
    [ApiController]
    [Route("api/pos")]
    public class DotyposApiController : ControllerBase
    {
        private readonly DotyposService _dotyposService;

        public DotyposApiController(DotyposService dotyposService)
        {
            _dotyposService = dotyposService;
        }

        // 🔌 Test connection to Dotypos API
        [HttpGet("dotypos/test-connection")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var token = await _dotyposService.GetAccessTokenAsync();
                return Ok(new
                {
                    success = true,
                    message = "POS connection successful ✅",
                    token
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        // 🧾 Import real sales + orders from Dotypos
        [HttpPost("dotypos/import")]
        public async Task<IActionResult> ImportDotyposSales()
        {
            try
            {
                // The service returns Task, not Task<int>, so just await it
                await _dotyposService.ImportSalesAsIncomeAsync();
                return Ok(new
                {
                    success = true,
                    message = "Dotypos sales import completed successfully ✅"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        // 📦 Optional: Just fetch & display latest orders (debug)
        [HttpGet("dotypos/orders")]
        public async Task<IActionResult> GetOrdersPreview()
        {
            try
            {
                var orders = await _dotyposService.GetOrdersAsync();
                return Ok(new
                {
                    success = true,
                    message = "Orders fetched successfully ✅",
                    data = orders
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }
    }
}

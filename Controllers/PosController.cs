using Microsoft.AspNetCore.Mvc;
using Finlab.Services;

namespace Finlab.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PosController : ControllerBase
    {
        private readonly DotyposService _dotyposService;

        public PosController(DotyposService dotyposService)
        {
            _dotyposService = dotyposService;
        }

        [HttpGet("sync-sales")]
        public async Task<IActionResult> SyncSales()
        {
            try
            {
           await _dotyposService.ImportSalesAsIncomeAsync();

                return Ok(new { message = "Sales synced successfully from Dotypos POS." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("test-connection")]
        public IActionResult TestConnection()
        {
            return Ok("POS controller is working fine ✅");
        }
        
    }
    
}

using Microsoft.AspNetCore.Mvc;

namespace Finlab.Controllers
{
    public class ExpensesController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/Finlab/Outcome.cshtml");
        }

        [HttpGet]
        public JsonResult GetExpensesStats()
        {
            // Këtu lidhu me DB realisht – unë po jap shembull dummy
            var today = new { workers = 150, goods = 200, other = 50 };
            var month = new { workers = 3000, goods = 4500, other = 1200 };

            var daily = new[]
            {
                new { label = "01", workers = 100, goods = 200, other = 50 },
                new { label = "02", workers = 120, goods = 150, other = 70 },
                new { label = "03", workers = 130, goods = 180, other = 90 },
            };

            var monthly = new[]
            {
                new { label = "Jan", workers = 1200, goods = 2000, other = 600 },
                new { label = "Feb", workers = 1400, goods = 1800, other = 500 },
                new { label = "Mar", workers = 1500, goods = 2200, other = 700 }
            };

            return Json(new { today, month, daily, monthly });
        }
    }
}

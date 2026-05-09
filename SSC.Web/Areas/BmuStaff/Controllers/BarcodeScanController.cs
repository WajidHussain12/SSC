using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SSC.Web.Areas.BmuStaff.Controllers
{
    [Area("BmuStaff")]
    [Authorize(Roles = "BMU Staff,BMU Admin,Admin")]
    public sealed class BarcodeScanController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Create", "SampleRegistration", new { area = "BmuStaff" });
        }
    }
}

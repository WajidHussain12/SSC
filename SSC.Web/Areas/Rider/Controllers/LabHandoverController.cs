using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SSC.Web.Areas.Rider.Controllers
{
    [Area("Rider")]
    [Authorize(Roles = "Rider,Admin")]
    public sealed class LabHandoverController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Assignments", new { area = "Rider" });
        }
    }
}

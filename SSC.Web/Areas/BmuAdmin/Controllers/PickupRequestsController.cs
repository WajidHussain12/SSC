using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SSC.Web.Areas.BmuAdmin.Controllers
{
    [Area("BmuAdmin")]
    [Authorize(Roles = "BMU Admin,Admin")]
    public sealed class PickupRequestsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "PickupRequests", new { area = "BmuStaff" });
        }

        [HttpGet]
        public IActionResult Details(Guid id)
        {
            return RedirectToAction("Details", "PickupRequests", new { area = "BmuStaff", id });
        }
    }
}

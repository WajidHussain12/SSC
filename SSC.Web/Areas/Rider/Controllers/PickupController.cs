using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SSC.Web.Areas.Rider.Controllers
{
    [Area("Rider")]
    [Authorize(Roles = "Rider,Admin")]
    public sealed class PickupController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Assignments", new { area = "Rider" });
        }

        [HttpGet("Rider/Pickup/Scan/{assignmentId:guid}")]
        public IActionResult Scan(Guid assignmentId)
        {
            return RedirectToAction("Details", "Assignments", new { area = "Rider", id = assignmentId });
        }
    }
}

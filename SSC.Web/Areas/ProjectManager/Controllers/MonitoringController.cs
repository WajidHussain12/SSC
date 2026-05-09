using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SSC.Web.Areas.ProjectManager.Controllers
{
    [Area("ProjectManager")]
    [Authorize(Roles = "Project Manager,Admin")]
    public sealed class MonitoringController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Assignments", "Reports", new { area = "ProjectManager" });
        }
    }
}

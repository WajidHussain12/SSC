using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SSC.Web.Areas.LabStaff.Controllers
{
    [Area("LabStaff")]
    [Authorize(Roles = "Lab Staff,Admin")]
    public sealed class ReceiptController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Receipts", new { area = "LabStaff" });
        }
    }
}

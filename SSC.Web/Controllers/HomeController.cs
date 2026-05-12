using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Helpers;
using SSC.Web.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace SSC.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Auth");
            }

            return Redirect(Request.ToAppPath(GetDashboardRoute()));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private string GetDashboardRoute()
        {
            var routeFromClaims = User.FindFirstValue("DefaultDashboardRoute");
            if (!string.IsNullOrWhiteSpace(routeFromClaims))
            {
                return routeFromClaims;
            }

            if (User.IsInRole("Admin")) return "/Admin/Dashboard";
            if (User.IsInRole("Project Manager")) return "/ProjectManager/Dashboard";
            if (User.IsInRole("BMU Admin")) return "/BmuAdmin/Dashboard";
            if (User.IsInRole("BMU Staff")) return "/BmuStaff/Dashboard";
            if (User.IsInRole("Rider")) return "/Rider/Dashboard";
            if (User.IsInRole("Lab Staff")) return "/LabStaff/Dashboard";

            return "/Auth/Login";
        }
    }
}

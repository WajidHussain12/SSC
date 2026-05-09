using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using SSC.Web.Models.Rider;
using SSC.Web.Services;

namespace SSC.Web.Areas.Rider.Controllers
{
    [Area("Rider")]
    [Authorize(Roles = "Rider,Admin")]
    public sealed class DeliveryController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public DeliveryController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Assignments", new { area = "Rider" });
        }

        [HttpGet("/Rider/Delivery/{assignmentId:guid}")]
        public IActionResult Details(Guid assignmentId)
        {
            return RedirectToAction("Details", "Assignments", new { area = "Rider", id = assignmentId });
        }

        [HttpPost("/Rider/Delivery/{id:guid}/mark-delivered")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkDelivered(Guid id, RiderWorkflowActionViewModel model, CancellationToken cancellationToken)
        {
            using var _ = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/rider/assignments/{id}/mark-delivered")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            return RedirectToAction("Details", "Assignments", new { area = "Rider", id });
        }
    }
}

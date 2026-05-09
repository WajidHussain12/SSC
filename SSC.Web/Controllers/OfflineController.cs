using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Services;

namespace SSC.Web.Controllers
{
    [Authorize]
    [Route("Offline")]
    public sealed class OfflineController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public OfflineController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpPost("Sync")]
        public async Task<IActionResult> Sync([FromBody] JsonElement request, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/offline/sync")
                {
                    Content = JsonContent.Create(request)
                },
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            Response.StatusCode = (int)response.StatusCode;
            return Content(content, "application/json");
        }
    }
}

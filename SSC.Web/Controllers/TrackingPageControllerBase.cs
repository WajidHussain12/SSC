using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Reporting;
using SSC.Web.Services;

namespace SSC.Web.Controllers
{
    public abstract class TrackingPageControllerBase : Controller
    {
        private readonly ISscApiClient _apiClient;

        protected TrackingPageControllerBase(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        protected async Task<IActionResult> TrackingPageAsync(
            string title,
            string? ticketNumber,
            string? barcodeValue,
            string? cnNumber,
            CancellationToken cancellationToken)
        {
            SampleTrackingViewModel? tracking = null;
            string? error = null;

            if (!string.IsNullOrWhiteSpace(ticketNumber) ||
                !string.IsNullOrWhiteSpace(barcodeValue) ||
                !string.IsNullOrWhiteSpace(cnNumber))
            {
                var query = QueryString.Create(new Dictionary<string, string?>
                {
                    ["ticketNumber"] = ticketNumber,
                    ["barcodeValue"] = barcodeValue,
                    ["cnNumber"] = cnNumber
                });

                try
                {
                    var result = await _apiClient.GetAsync<ApiResult<SampleTrackingViewModel>>(
                        "api/tracking/sample" + query,
                        cancellationToken);
                    tracking = result?.Data;
                    error = result?.Success == true ? null : result?.Message;
                }
                catch (HttpRequestException)
                {
                    error = "No sample timeline was found for the supplied search.";
                }
            }

            return View("~/Views/Shared/SampleTracking.cshtml", new TrackingPageViewModel
            {
                Title = title,
                TicketNumber = ticketNumber,
                BarcodeValue = barcodeValue,
                CNNumber = cnNumber,
                Result = tracking,
                ErrorMessage = error
            });
        }
    }
}

using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Bmu;
using SSC.Web.Services;

namespace SSC.Web.Areas.BmuStaff.Controllers
{
    [Area("BmuStaff")]
    [Authorize(Roles = "BMU Staff,BMU Admin,Admin")]
    public sealed class SampleRegistrationController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public SampleRegistrationController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Create));
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            return View(new SampleRegistrationPageViewModel
            {
                TestTypes = await GetTestTypesAsync(cancellationToken)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSampleRegistrationViewModel model, CancellationToken cancellationToken)
        {
            var parsed = ParseBarcodeLines(model.BarcodeLines);
            if (parsed.Count == 0)
            {
                ModelState.AddModelError(nameof(model.BarcodeLines), "At least one Barcode/CN row is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(new SampleRegistrationPageViewModel
                {
                    Form = model,
                    TestTypes = await GetTestTypesAsync(cancellationToken),
                    ErrorMessage = "Please correct the highlighted fields."
                });
            }

            var request = new CreateSampleRegistrationApiRequest
            {
                PatientName = model.PatientName,
                PatientMobileNumber = model.PatientMobileNumber,
                TestTypeCode = model.TestTypeCode,
                Platform = "Web",
                Barcodes = parsed
            };

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/bmu/sample-registrations")
                {
                    Content = JsonContent.Create(request)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<SampleRegistrationViewModel>>(cancellationToken);
            if (result?.Success == true)
            {
                return RedirectToAction(nameof(Details), new { id = result.Data!.SampleTicketId });
            }

            return View(new SampleRegistrationPageViewModel
            {
                Form = model,
                TestTypes = await GetTestTypesAsync(cancellationToken),
                ErrorMessage = result?.Message ?? "Sample registration could not be completed."
            });
        }

        [HttpGet]
        public async Task<IActionResult> Today(CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<SampleRegistrationViewModel>>>(
                "api/bmu/sample-registrations/today",
                cancellationToken);

            return View(result?.Data ?? Array.Empty<SampleRegistrationViewModel>());
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<SampleRegistrationViewModel>>(
                $"api/bmu/sample-registrations/{id}",
                cancellationToken);

            if (result?.Success != true || result.Data is null)
            {
                return RedirectToAction(nameof(Today));
            }

            return View(result.Data);
        }

        private static List<BarcodeScanApiRequest> ParseBarcodeLines(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new List<BarcodeScanApiRequest>();
            }

            return value
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Split(new[] { ',', '|', '\t' }, StringSplitOptions.TrimEntries))
                .Where(parts => parts.Length >= 1 &&
                                !string.IsNullOrWhiteSpace(parts[0]))
                .Select(parts => new BarcodeScanApiRequest
                {
                    BarcodeValue = parts[0],
                    CNNumber = parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[1]) ? parts[1] : parts[0],
                    ScanSource = 1
                })
                .ToList();
        }

        private async Task<IReadOnlyList<TestTypeViewModel>> GetTestTypesAsync(CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<TestTypeViewModel>>>(
                "api/bmu/sample-registrations/test-types",
                cancellationToken);

            return result?.Data ?? new[]
            {
                new TestTypeViewModel { Code = "HIV", Name = "HIV" },
                new TestTypeViewModel { Code = "HEP", Name = "HEP" },
                new TestTypeViewModel { Code = "TB", Name = "TB" }
            };
        }
    }
}

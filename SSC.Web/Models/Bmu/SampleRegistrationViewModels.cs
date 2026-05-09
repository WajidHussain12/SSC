using System.ComponentModel.DataAnnotations;

namespace SSC.Web.Models.Bmu
{
    public sealed class CreateSampleRegistrationViewModel
    {
        [Required, MaxLength(150)]
        public string PatientName { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string PatientMobileNumber { get; set; } = string.Empty;

        [Required]
        public string TestTypeCode { get; set; } = string.Empty;

        [Required]
        public string BarcodeLines { get; set; } = string.Empty;
    }

    public sealed class BarcodeScanApiRequest
    {
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public int ScanSource { get; init; } = 1;
    }

    public sealed class CreateSampleRegistrationApiRequest
    {
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobileNumber { get; init; } = string.Empty;
        public string TestTypeCode { get; init; } = string.Empty;
        public string Platform { get; init; } = "Web";
        public string? ClientActionId { get; init; }
        public string? IdempotencyKey { get; init; }
        public IReadOnlyList<BarcodeScanApiRequest> Barcodes { get; init; } = Array.Empty<BarcodeScanApiRequest>();
    }

    public sealed class TestTypeViewModel
    {
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
    }

    public sealed class SampleBarcodeViewModel
    {
        public Guid Id { get; init; }
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public int CurrentSampleStatus { get; init; }
        public int BarcodeStatus { get; init; }
    }

    public sealed class SampleRegistrationViewModel
    {
        public Guid SampleTicketId { get; init; }
        public string TicketNumber { get; init; } = string.Empty;
        public Guid PatientId { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobileNumber { get; init; } = string.Empty;
        public string TestTypeCode { get; init; } = string.Empty;
        public string TestTypeName { get; init; } = string.Empty;
        public string BmuName { get; init; } = string.Empty;
        public DateTimeOffset RegistrationTime { get; init; }
        public int Status { get; init; }
        public int BarcodeCount { get; init; }
        public IReadOnlyList<SampleBarcodeViewModel> Barcodes { get; init; } = Array.Empty<SampleBarcodeViewModel>();
    }

    public sealed class SampleRegistrationPageViewModel
    {
        public CreateSampleRegistrationViewModel Form { get; init; } = new();
        public IReadOnlyList<TestTypeViewModel> TestTypes { get; init; } = Array.Empty<TestTypeViewModel>();
        public string? SuccessMessage { get; init; }
        public string? ErrorMessage { get; init; }
    }
}

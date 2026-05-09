using SSC.Domain.Enums;

namespace SSC.Application.Features.Bmu.SampleRegistration.DTOs
{
    public sealed class BarcodeScanRequest
    {
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public ScanSource ScanSource { get; init; } = ScanSource.DesktopScanner;
    }

    public sealed class CreateSampleRegistrationRequest
    {
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobileNumber { get; init; } = string.Empty;
        public string TestTypeCode { get; init; } = string.Empty;
        public string Platform { get; init; } = "Web";
        public string? ClientActionId { get; init; }
        public string? IdempotencyKey { get; init; }
        public DateTimeOffset? CapturedAt { get; init; }
        public IReadOnlyList<BarcodeScanRequest> Barcodes { get; init; } = Array.Empty<BarcodeScanRequest>();
    }

    public sealed class TestTypeDto
    {
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
    }

    public sealed class BarcodeScanValidationRequest
    {
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
    }

    public sealed class SampleBarcodeDto
    {
        public Guid Id { get; init; }
        public string BarcodeValue { get; init; } = string.Empty;
        public string CNNumber { get; init; } = string.Empty;
        public SampleStatus CurrentSampleStatus { get; init; }
        public BarcodeStatus BarcodeStatus { get; init; }
    }

    public sealed class SampleRegistrationDto
    {
        public Guid SampleTicketId { get; init; }
        public string TicketNumber { get; init; } = string.Empty;
        public Guid PatientId { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public string PatientMobileNumber { get; init; } = string.Empty;
        public string TestTypeCode { get; init; } = string.Empty;
        public string TestTypeName { get; init; } = string.Empty;
        public Guid BmuId { get; init; }
        public string BmuName { get; init; } = string.Empty;
        public DateTimeOffset RegistrationTime { get; init; }
        public SampleStatus Status { get; init; }
        public int BarcodeCount { get; init; }
        public IReadOnlyList<SampleBarcodeDto> Barcodes { get; init; } = Array.Empty<SampleBarcodeDto>();
    }
}

using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Bmu
{
    public interface IBmuSampleRegistrationService
    {
        Task<Result<SampleBarcodeDto>> ValidateBarcodeScanAsync(
            Guid currentUserId,
            BarcodeScanValidationRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<SampleRegistrationDto>> CreateRegistrationAsync(
            Guid currentUserId,
            CreateSampleRegistrationRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<SampleRegistrationDto>>> GetTodayRegistrationsAsync(
            Guid currentUserId,
            CancellationToken cancellationToken = default);

        Task<Result<SampleRegistrationDto>> GetRegistrationDetailsAsync(
            Guid currentUserId,
            Guid sampleTicketId,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<TestTypeDto>>> GetTestTypesAsync(
            CancellationToken cancellationToken = default);
    }
}

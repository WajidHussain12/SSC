using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Laboratory
{
    public interface ILaboratoryReceiptService
    {
        Task<Result<IReadOnlyList<LabReceiptSummaryDto>>> GetPendingReceiptsAsync(
            Guid currentUserId,
            CancellationToken cancellationToken = default);

        Task<Result<LabReceiptDetailsDto>> GetReceiptDetailsAsync(
            Guid currentUserId,
            Guid assignmentId,
            CancellationToken cancellationToken = default);

        Task<Result<LabReceiptDetailsDto>> ScanReceiptAsync(
            Guid currentUserId,
            Guid assignmentId,
            ScanLabSampleReceiptRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<LabReceiptDetailsDto>> MarkItemConditionAsync(
            Guid currentUserId,
            Guid assignmentId,
            MarkLabReceiptItemConditionRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<LabReceiptDetailsDto>> ManualConfirmAsync(
            Guid currentUserId,
            Guid assignmentId,
            ManualLabReceiptConfirmationRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<LabReceiptDetailsDto>> CompleteReceiptAsync(
            Guid currentUserId,
            Guid assignmentId,
            CompleteLabReceiptRequest? request = null,
            CancellationToken cancellationToken = default);
    }
}

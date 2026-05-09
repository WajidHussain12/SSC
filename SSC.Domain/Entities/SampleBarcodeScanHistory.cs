using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class SampleBarcodeScanHistory : AppendOnlyEntity
    {
        public Guid SampleBarcodeId { get; set; }

        public SampleBarcode SampleBarcode { get; set; } = null!;

        public Guid SampleTicketId { get; set; }

        public SampleTicket SampleTicket { get; set; } = null!;

        public string BarcodeValue { get; set; } = string.Empty;

        public string CNNumber { get; set; } = string.Empty;

        public SampleScanStage ScanStage { get; set; }

        public ScanSource ScanSource { get; set; }

        public ScanResult ScanResult { get; set; } = ScanResult.Success;

        public Guid ScannedByUserId { get; set; }

        public Guid? RiderId { get; set; }

        public Rider? Rider { get; set; }

        public Guid? BmuId { get; set; }

        public Bmu? Bmu { get; set; }

        public Guid? LaboratoryId { get; set; }

        public Laboratory? Laboratory { get; set; }

        public DateTimeOffset ScannedAt { get; set; }

        public string? DeviceIdentifier { get; set; }

        public string? Remarks { get; set; }
    }
}

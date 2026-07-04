using Surveillance.Domain.Enums;

namespace Surveillance.Application.DTOs
{
    public sealed class OutbreakNearbyCaseDto
    {
        public int CaseRecordId { get; set; }

        public string FacilityName { get; set; } = string.Empty;

        public string? Ward { get; set; }

        public string? Locality { get; set; }

        public DateTime DateReported { get; set; }

        public CaseStatus Status { get; set; }

        public bool HasVerifiedPositiveLabResult { get; set; }

        public double? DistanceMeters { get; set; }
    }
}

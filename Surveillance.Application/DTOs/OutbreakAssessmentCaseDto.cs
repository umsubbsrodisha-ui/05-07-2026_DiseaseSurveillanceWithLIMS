using Surveillance.Domain.Enums;

namespace Surveillance.Application.DTOs
{
    public sealed class OutbreakAssessmentCaseDto
    {
        public int CaseRecordId { get; set; }

        public string DiseaseName { get; set; } = string.Empty;

        public CaseStatus Status { get; set; }

        public DateTime OnsetDate { get; set; }

        public DateTime DateReported { get; set; }

        public string? Ward { get; set; }

        public string? Locality { get; set; }

        public string FacilityName { get; set; } = string.Empty;

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public bool HasVerifiedPositiveLabResult { get; set; }
    }
}

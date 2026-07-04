namespace Surveillance.Application.DTOs
{
    public sealed class OutbreakAssessmentDto
    {
        public int CaseRecordId { get; set; }

        public string DiseaseName { get; set; } = string.Empty;

        public OutbreakAlertLevel AlertLevel { get; set; }

        public string AlertLevelName => AlertLevel switch
        {
            OutbreakAlertLevel.SuspectedCluster => "Suspected Cluster",
            OutbreakAlertLevel.ProbableOutbreak => "Probable Outbreak",
            OutbreakAlertLevel.ConfirmedOutbreak => "Confirmed Outbreak",
            _ => "No Alert"
        };

        public int NearbyCaseCount { get; set; }

        public int ConfirmedPositiveNearbyCaseCount { get; set; }

        public int WindowDays { get; set; }

        public double RadiusMeters { get; set; }

        public DateTime WindowStart { get; set; }

        public DateTime WindowEnd { get; set; }

        public string? Ward { get; set; }

        public string? Locality { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public bool RequiresManualConfirmation =>
            AlertLevel == OutbreakAlertLevel.ProbableOutbreak;

        public string AssessmentReason { get; set; } = string.Empty;

        public List<OutbreakNearbyCaseDto> NearbyCases { get; set; } = [];
    }
}

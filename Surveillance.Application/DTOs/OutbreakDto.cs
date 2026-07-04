namespace UPHC.SurveillanceDashboard.Models
{
    public class OutbreakDto
    {
        public string DiseaseName { get; set; } =string.Empty;
        public string FacilityName { get; set; } = string.Empty;
        public int Count { get; set; }
        public DateTime FirstCaseDate { get; set; }
        public string AlertLevel { get; set; } = string.Empty;
        public string? Ward { get; set; }
        public string? Locality { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double RadiusMeters { get; set; }
        public int ConfirmedPositiveCount { get; set; }
        public bool RequiresManualConfirmation { get; set; }



        public List<string> ReportingFacilities { get; set; } = new();

        public int ReportingFacilityCount => ReportingFacilities.Count;
    }
    // This DTO can be used to represent outbreak information in the dashboard, such as:
    // - Disease Name
    // - Facility Name
    // - Number of Cases
    // - Date of First Case

    //Used for Confirmed Outbreaks section in the dashboard
    //Used for SUSPECTED CLUSTERS section in the dashboard
}

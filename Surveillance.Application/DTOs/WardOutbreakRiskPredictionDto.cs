namespace Surveillance.Application.DTOs
{
    public sealed class WardOutbreakRiskPredictionDto
    {
        public string Ward { get; set; } = string.Empty;

        public string DiseaseName { get; set; } = string.Empty;

        public bool IsOutbreakLikely { get; set; }

        public float Probability { get; set; }

        public float Score { get; set; }

        public string RiskLevel
        {
            get
            {
                if (Probability >= 0.75f)
                {
                    return "High";
                }

                if (Probability >= 0.45f)
                {
                    return "Medium";
                }

                return "Low";
            }
        }
    }
}

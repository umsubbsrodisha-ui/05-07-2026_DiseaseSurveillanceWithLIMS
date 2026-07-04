namespace Surveillance.ML.Models
{
    internal sealed class WardOutbreakTrainingRow
    {
        public string Ward { get; set; } = string.Empty;

        public string DiseaseName { get; set; } = string.Empty;

        public float CasesLast7Days { get; set; }

        public float CasesPrevious7Days { get; set; }

        public float ConfirmedCasesLast7Days { get; set; }

        public float SuspectedCasesLast7Days { get; set; }

        public float AverageDailyCasesLast14Days { get; set; }

        public float DaysSinceLastCase { get; set; }

        public bool Label { get; set; }
    }
}

using Microsoft.ML.Data;

namespace Surveillance.ML.Models
{
    internal sealed class WardOutbreakPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool IsOutbreakLikely { get; set; }

        public float Probability { get; set; }

        public float Score { get; set; }
    }
}

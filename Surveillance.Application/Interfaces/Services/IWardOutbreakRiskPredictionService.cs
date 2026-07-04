using Surveillance.Application.DTOs;

namespace Surveillance.Application.Interfaces.Services
{
    public interface IWardOutbreakRiskPredictionService
    {
        Task TrainAsync(
            IReadOnlyCollection<WardOutbreakTrainingDataDto> trainingData,
            CancellationToken cancellationToken = default);

        Task<WardOutbreakRiskPredictionDto> PredictAsync(
            WardOutbreakTrainingDataDto caseTrend,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<WardOutbreakRiskPredictionDto>> PredictAsync(
            IReadOnlyCollection<WardOutbreakTrainingDataDto> caseTrends,
            CancellationToken cancellationToken = default);
    }
}

using Microsoft.ML;
using Microsoft.ML.Data;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;
using Surveillance.ML.Models;

namespace Surveillance.ML.Services
{
    public sealed class MlNetWardOutbreakRiskPredictionService : IWardOutbreakRiskPredictionService
    {
        private const int MinimumTrainingRows = 10;
        private readonly object _modelLock = new();
        private readonly MLContext _mlContext;
        private ITransformer? _model;

        public MlNetWardOutbreakRiskPredictionService()
        {
            _mlContext = new MLContext(seed: 7);
        }

        public Task TrainAsync(
            IReadOnlyCollection<WardOutbreakTrainingDataDto> trainingData,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(trainingData);

            if (trainingData.Count < MinimumTrainingRows)
            {
                throw new InvalidOperationException(
                    $"At least {MinimumTrainingRows} training rows are required to train the ward outbreak model.");
            }

            cancellationToken.ThrowIfCancellationRequested();

            var rows = trainingData.Select(MapToTrainingRow).ToList();
            var dataView = _mlContext.Data.LoadFromEnumerable(rows);
            var pipeline = BuildTrainingPipeline();
            var trainedModel = pipeline.Fit(dataView);

            lock (_modelLock)
            {
                _model = trainedModel;
            }

            return Task.CompletedTask;
        }

        public Task<WardOutbreakRiskPredictionDto> PredictAsync(
            WardOutbreakTrainingDataDto caseTrend,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(caseTrend);

            cancellationToken.ThrowIfCancellationRequested();

            var model = GetModelOrThrow();
            var predictionEngine =
                _mlContext.Model.CreatePredictionEngine<WardOutbreakTrainingRow, WardOutbreakPrediction>(model);
            var prediction = predictionEngine.Predict(MapToTrainingRow(caseTrend));

            return Task.FromResult(MapToPredictionDto(caseTrend, prediction));
        }

        public Task<IReadOnlyList<WardOutbreakRiskPredictionDto>> PredictAsync(
            IReadOnlyCollection<WardOutbreakTrainingDataDto> caseTrends,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(caseTrends);

            cancellationToken.ThrowIfCancellationRequested();

            if (caseTrends.Count == 0)
            {
                return Task.FromResult<IReadOnlyList<WardOutbreakRiskPredictionDto>>(
                    Array.Empty<WardOutbreakRiskPredictionDto>());
            }

            var model = GetModelOrThrow();
            var inputRows = caseTrends.Select(MapToTrainingRow).ToList();
            var dataView = _mlContext.Data.LoadFromEnumerable(inputRows);
            var scoredData = model.Transform(dataView);
            var predictions = _mlContext.Data
                .CreateEnumerable<WardOutbreakPrediction>(scoredData, reuseRowObject: false)
                .ToList();
            var result = caseTrends.Zip(predictions, MapToPredictionDto).ToList();

            return Task.FromResult<IReadOnlyList<WardOutbreakRiskPredictionDto>>(result);
        }

        private IEstimator<ITransformer> BuildTrainingPipeline()
        {
            return _mlContext.Transforms.Categorical.OneHotEncoding(
                    outputColumnName: "WardEncoded",
                    inputColumnName: nameof(WardOutbreakTrainingRow.Ward))
                .Append(_mlContext.Transforms.Categorical.OneHotEncoding(
                    outputColumnName: "DiseaseEncoded",
                    inputColumnName: nameof(WardOutbreakTrainingRow.DiseaseName)))
                .Append(_mlContext.Transforms.Concatenate(
                    "Features",
                    "WardEncoded",
                    "DiseaseEncoded",
                    nameof(WardOutbreakTrainingRow.CasesLast7Days),
                    nameof(WardOutbreakTrainingRow.CasesPrevious7Days),
                    nameof(WardOutbreakTrainingRow.ConfirmedCasesLast7Days),
                    nameof(WardOutbreakTrainingRow.SuspectedCasesLast7Days),
                    nameof(WardOutbreakTrainingRow.AverageDailyCasesLast14Days),
                    nameof(WardOutbreakTrainingRow.DaysSinceLastCase)))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                    labelColumnName: nameof(WardOutbreakTrainingRow.Label),
                    featureColumnName: "Features"));
        }

        private ITransformer GetModelOrThrow()
        {
            lock (_modelLock)
            {
                return _model
                    ?? throw new InvalidOperationException(
                        "The ward outbreak model has not been trained. Call TrainAsync before requesting predictions.");
            }
        }

        private static WardOutbreakTrainingRow MapToTrainingRow(WardOutbreakTrainingDataDto source)
        {
            return new WardOutbreakTrainingRow
            {
                Ward = source.Ward,
                DiseaseName = source.DiseaseName,
                CasesLast7Days = source.CasesLast7Days,
                CasesPrevious7Days = source.CasesPrevious7Days,
                ConfirmedCasesLast7Days = source.ConfirmedCasesLast7Days,
                SuspectedCasesLast7Days = source.SuspectedCasesLast7Days,
                AverageDailyCasesLast14Days = source.AverageDailyCasesLast14Days,
                DaysSinceLastCase = source.DaysSinceLastCase,
                Label = source.IsOutbreak
            };
        }

        private static WardOutbreakRiskPredictionDto MapToPredictionDto(
            WardOutbreakTrainingDataDto source,
            WardOutbreakPrediction prediction)
        {
            return new WardOutbreakRiskPredictionDto
            {
                Ward = source.Ward,
                DiseaseName = source.DiseaseName,
                IsOutbreakLikely = prediction.IsOutbreakLikely,
                Probability = prediction.Probability,
                Score = prediction.Score
            };
        }
    }
}

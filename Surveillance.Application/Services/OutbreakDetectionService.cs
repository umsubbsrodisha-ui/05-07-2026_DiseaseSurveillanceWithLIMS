using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Enums;
using UPHC.SurveillanceDashboard.Models;

namespace Surveillance.Application.Services
{
    public sealed class OutbreakDetectionService : IOutbreakDetectionService
    {
        private const int WindowDays = 7;
        private const double RadiusMeters = 300;
        private const int SuspectedClusterMinimumCases = 3;
        private const int ProbableOutbreakMinimumCases = 5;
        private const int ProbableOutbreakMinimumPositiveCases = 3;
        private const double SameWardGraceRadiusMeters = 750;
        private readonly IRepository _repository;

        public OutbreakDetectionService(IRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// This is an updated version of IsNearby ... Will be updated only if more precise paid version of google geocoding api is used...
        /// </summary>
        /// <param name="target"></param>
        /// <param name="candidate"></param>
        /// <returns></returns>
        private static bool IsNearby_Googlegeocoding(
    OutbreakAssessmentCaseDto target,
    OutbreakNearbyCaseDto candidate)
        {
            if (!candidate.DistanceMeters.HasValue)
            {
                return IsSameWard(target.Ward, candidate.Ward);
            }

            if (candidate.DistanceMeters.Value <= RadiusMeters)
            {
                return true;
            }
            //If both patient address are more than 750m apart and exists in the same ward (then rejected) no outbreak or cluster
            if (candidate.DistanceMeters.Value <= SameWardGraceRadiusMeters &&
                IsSameWard(target.Ward, candidate.Ward))
            {
                return true;
            }

            return false;
        }

        private static bool IsSameWard(string? targetWard, string? candidateWard)
        {
            var normalizedTargetWard = NormalizeLocation(targetWard);
            var normalizedCandidateWard = NormalizeLocation(candidateWard);

            return !string.IsNullOrWhiteSpace(normalizedTargetWard) &&
                   normalizedTargetWard == normalizedCandidateWard;
        }

        public async Task<OutbreakAssessmentDto> AssessCaseAsync(int caseRecordId)
        {
            var caseRecord = await _repository.GetCaseById_ForUpdateAsync(caseRecordId)
                ?? throw new InvalidOperationException($"Case record {caseRecordId} was not found.");

            if (!caseRecord.IsCommunicable)
            {
                return CreateNoAlertAssessment(caseRecordId, caseRecord.DiseaseName, "Case is not marked communicable.");
            }

            if (string.IsNullOrWhiteSpace(caseRecord.DiseaseName))
            {
                return CreateNoAlertAssessment(caseRecordId, caseRecord.DiseaseName, "Disease name is required for outbreak detection.");
            }

            var windowEnd = caseRecord.DateReported.Date;
            var windowStart = windowEnd.AddDays(-(WindowDays - 1));
            var recentCases = await _repository.GetRecentCommunicableCasesWithLocationAsync(
                caseRecord.DiseaseName,
                windowStart,
                windowEnd);

            var target = new OutbreakAssessmentCaseDto
            {
                CaseRecordId = caseRecord.Id,
                DiseaseName = caseRecord.DiseaseName,
                Status = caseRecord.Status,
                OnsetDate = caseRecord.OnsetDate,
                DateReported = caseRecord.DateReported,
                Ward = caseRecord.Ward,
                Locality = caseRecord.Locality,
                FacilityName = caseRecord.Facility?.FacilityName ?? string.Empty,
                Latitude = caseRecord.Latitude,
                Longitude = caseRecord.Longitude,
                HasVerifiedPositiveLabResult = await _repository.HasAnyPositiveLabResultForCaseAsync(caseRecord.Id)
            };

            return AssessCase(target, recentCases, windowStart, windowEnd);
        }

        public async Task<List<OutbreakDto>> GetSuspectedClustersAsync(DateTime fromDate)
        {
            var assessments = await AssessRecentCasesAsync(fromDate);

            return assessments
                .Where(a => a.AlertLevel == OutbreakAlertLevel.SuspectedCluster)
                .GroupBy(a => new
                {
                    a.DiseaseName,
                    Ward = NormalizeLocation(a.Ward) ?? NormalizeLocation(a.Locality) ?? "Unknown"
                })
                .Select(g => ToOutbreakDto(g.OrderByDescending(x => x.NearbyCaseCount).First()))
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.DiseaseName)
                .ToList();
        }

        public async Task<List<OutbreakDto>> GetConfirmedOutbreaksAsync(DateTime fromDate)
        {
            var assessments = await AssessRecentCasesAsync(fromDate);

            return assessments
                .Where(a => a.AlertLevel == OutbreakAlertLevel.ConfirmedOutbreak)
                .GroupBy(a => new
                {
                    a.DiseaseName,
                    Ward = NormalizeLocation(a.Ward) ?? NormalizeLocation(a.Locality) ?? "Unknown"
                })
                .Select(g => ToOutbreakDto(g.OrderByDescending(x => x.ConfirmedPositiveNearbyCaseCount).First()))
                .OrderByDescending(x => x.ConfirmedPositiveCount)
                .ThenByDescending(x => x.Count)
                .ThenBy(x => x.DiseaseName)
                .ToList();
        }

        public async Task<List<OutbreakDto>> GetProbableOutbreaksAsync(DateTime fromDate)
        {
            var assessments = await AssessRecentCasesAsync(fromDate);

            return assessments
                .Where(a => a.AlertLevel == OutbreakAlertLevel.ProbableOutbreak)
                .GroupBy(a => new
                {
                    a.DiseaseName,
                    Ward = NormalizeLocation(a.Ward) ?? NormalizeLocation(a.Locality) ?? "Unknown"
                })
                .Select(g => 
                
                
                ToOutbreakDto(g.OrderByDescending(x => x.NearbyCaseCount).First())
                
                
                
                )
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.DiseaseName)
                .ToList();
        }

        private async Task<List<OutbreakAssessmentDto>> AssessRecentCasesAsync(DateTime fromDate)
        {
            var windowStart = fromDate.Date;
            var windowEnd = DateTime.UtcNow.Date;
            var cases = await _repository.GetRecentCommunicableCasesWithLocationAsync(
                diseaseName: null,
                windowStart,
                windowEnd);

            return cases
                .Where(c => c.Latitude.HasValue && c.Longitude.HasValue)
                .Select(c => AssessCase(c, cases, c.DateReported.Date.AddDays(-(WindowDays - 1)), c.DateReported.Date))
                .Where(a => a.AlertLevel != OutbreakAlertLevel.NoAlert)
                .ToList();
        }

        private static OutbreakAssessmentDto AssessCase(
            OutbreakAssessmentCaseDto target,
            IReadOnlyCollection<OutbreakAssessmentCaseDto> recentCases,
            DateTime windowStart,
            DateTime windowEnd)
        {
            var nearbyCases = recentCases
                .Where(c => IsSameDisease(target, c))
                .Where(c => IsSuspectedOrConfirmed(c.Status))
                .Where(c => c.DateReported.Date >= windowStart && c.DateReported.Date <= windowEnd)
                .Select(c => ToNearbyCase(target, c))
                .Where(c => IsNearby(target, c))
                .OrderBy(c => c.DistanceMeters ?? double.MaxValue)
                .ThenByDescending(c => c.DateReported)
                .ToList();

            var nearbyCaseCount = nearbyCases.Count;
            var confirmedPositiveCount = nearbyCases.Count(c => c.HasVerifiedPositiveLabResult);
            var alertLevel = ResolveAlertLevel(nearbyCaseCount, confirmedPositiveCount);

            return new OutbreakAssessmentDto
            {
                CaseRecordId = target.CaseRecordId,
                DiseaseName = target.DiseaseName,
                AlertLevel = alertLevel,
                NearbyCaseCount = nearbyCaseCount,
                ConfirmedPositiveNearbyCaseCount = confirmedPositiveCount,
                WindowDays = WindowDays,
                RadiusMeters = RadiusMeters,
                WindowStart = windowStart,
                WindowEnd = windowEnd,
                Ward = target.Ward,
                Locality = target.Locality,
                Latitude = target.Latitude,
                Longitude = target.Longitude,
                AssessmentReason = BuildReason(alertLevel, nearbyCaseCount, confirmedPositiveCount),
                NearbyCases = nearbyCases
            };
        }

        private static OutbreakNearbyCaseDto ToNearbyCase(
            OutbreakAssessmentCaseDto target,
            OutbreakAssessmentCaseDto candidate)
        {
            return new OutbreakNearbyCaseDto
            {
                CaseRecordId = candidate.CaseRecordId,
                FacilityName = candidate.FacilityName,
                Ward = candidate.Ward,
                Locality = candidate.Locality,
                DateReported = candidate.DateReported,
                Status = candidate.Status,
                HasVerifiedPositiveLabResult = candidate.HasVerifiedPositiveLabResult,
                DistanceMeters = CalculateDistanceMeters(
                    target.Latitude,
                    target.Longitude,
                    candidate.Latitude,
                    candidate.Longitude)
            };
        }

        private static bool IsNearby(OutbreakAssessmentCaseDto target, OutbreakNearbyCaseDto candidate)
        {
            if (candidate.DistanceMeters <= RadiusMeters)
            {
                return true;
            }

            var targetWard = NormalizeLocation(target.Ward);
            var candidateWard = NormalizeLocation(candidate.Ward);

            return !string.IsNullOrWhiteSpace(targetWard) &&
                   targetWard == candidateWard;
        }

        private static OutbreakAlertLevel ResolveAlertLevel(int nearbyCaseCount, int confirmedPositiveCount)
        {
            if (confirmedPositiveCount >= ProbableOutbreakMinimumCases)
            {
                return OutbreakAlertLevel.ConfirmedOutbreak;
            }

            if (nearbyCaseCount >= ProbableOutbreakMinimumCases)
            {
                return OutbreakAlertLevel.ProbableOutbreak;
            }

            if (nearbyCaseCount >= SuspectedClusterMinimumCases)
            {
                return OutbreakAlertLevel.SuspectedCluster;
            }

            return OutbreakAlertLevel.NoAlert;
        }

        private static string BuildReason(
            OutbreakAlertLevel alertLevel,
            int nearbyCaseCount,
            int confirmedPositiveCount)
        {
            return alertLevel switch
            {
                OutbreakAlertLevel.ConfirmedOutbreak =>
                    $"{confirmedPositiveCount} verified positive cases nearby within {WindowDays} days.",
                OutbreakAlertLevel.ProbableOutbreak =>
                    $"{nearbyCaseCount} suspected/confirmed cases nearby within {WindowDays} days.",
                OutbreakAlertLevel.SuspectedCluster =>
                    $"{nearbyCaseCount} suspected/confirmed cases nearby within {WindowDays} days.",
                _ => $"Fewer than {SuspectedClusterMinimumCases} nearby suspected/confirmed cases within {WindowDays} days."
            };
        }

        private static bool IsSameDisease(OutbreakAssessmentCaseDto target, OutbreakAssessmentCaseDto candidate)
        {
            return string.Equals(
                target.DiseaseName?.Trim(),
                candidate.DiseaseName?.Trim(),
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsSuspectedOrConfirmed(CaseStatus status)
        {
            return status is CaseStatus.Suspected or CaseStatus.Confirmed;
        }

        private static string? NormalizeLocation(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim().ToUpperInvariant();
        }


        /// <summary>
        /// HaverSine formula to calculate arc distance between 2 points
        /// 'a' represents the direct tunnel distance between 2 points... while 'c' is the angle between OA and OB as 'o' is centre of earth 
        /// and OA and OB are two arms A and B are two patient addresses..
        /// the havesine pic is inside presentation layer /wwwroot
        /// </summary>
        /// <param name="latitude1"></param>
        /// <param name="longitude1"></param>
        /// <param name="latitude2"></param>
        /// <param name="longitude2"></param>
        /// <returns></returns>

        private static double? CalculateDistanceMeters(
            double? latitude1,
            double? longitude1,
            double? latitude2,
            double? longitude2)
        {
            if (!latitude1.HasValue || !longitude1.HasValue || !latitude2.HasValue || !longitude2.HasValue)
            {
                return null;
            }

            const double earthRadiusMeters = 6371000;
            var lat1 = ToRadians(latitude1.Value);
            var lat2 = ToRadians(latitude2.Value);
            var deltaLat = ToRadians(latitude2.Value - latitude1.Value);
            var deltaLon = ToRadians(longitude2.Value - longitude1.Value);

            var a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                    Math.Cos(lat1) * Math.Cos(lat2) *
                    Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusMeters * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }

        private static OutbreakDto ToOutbreakDto(OutbreakAssessmentDto assessment)
        {

            var facilities = assessment.NearbyCases
       .Select(c => c.FacilityName)
       .Where(f => !string.IsNullOrWhiteSpace(f))
       .Distinct()
       .OrderBy(f => f)
       .ToList();

            return new OutbreakDto
            {
                DiseaseName = assessment.DiseaseName,

                FacilityName = facilities.Count == 1
                    ? facilities[0]
                    : $"{facilities.Count} reporting facilities",

                ReportingFacilities = facilities,  

                Count = assessment.NearbyCaseCount,

                FirstCaseDate = assessment.NearbyCases.Count == 0
                    ? assessment.WindowStart
                    : assessment.NearbyCases.Min(c => c.DateReported),

                AlertLevel = assessment.AlertLevel.ToString(),

                Ward = assessment.Ward,
                Locality = assessment.Locality,

                Latitude = assessment.Latitude,
                Longitude = assessment.Longitude,

                RadiusMeters = assessment.RadiusMeters,
                ConfirmedPositiveCount = assessment.ConfirmedPositiveNearbyCaseCount,
                RequiresManualConfirmation = assessment.RequiresManualConfirmation
            };

















            //return new OutbreakDto
            //{
            //    DiseaseName = assessment.DiseaseName,
            //    FacilityName = "Multiple reporting facilities",
            //    Count = assessment.NearbyCaseCount,
            //    FirstCaseDate = assessment.NearbyCases.Count == 0
            //        ? assessment.WindowStart
            //        : assessment.NearbyCases.Min(c => c.DateReported),
            //    AlertLevel = assessment.AlertLevelName,
            //    Ward = assessment.Ward,
            //    Locality = assessment.Locality,
            //    Latitude = assessment.Latitude,
            //    Longitude = assessment.Longitude,
            //    RadiusMeters = assessment.RadiusMeters,
            //    ConfirmedPositiveCount = assessment.ConfirmedPositiveNearbyCaseCount,
            //    RequiresManualConfirmation = assessment.RequiresManualConfirmation
            //};
        }

        private static OutbreakAssessmentDto CreateNoAlertAssessment(
            int caseRecordId,
            string diseaseName,
            string reason)
        {
            return new OutbreakAssessmentDto
            {
                CaseRecordId = caseRecordId,
                DiseaseName = diseaseName,
                AlertLevel = OutbreakAlertLevel.NoAlert,
                WindowDays = WindowDays,
                RadiusMeters = RadiusMeters,
                AssessmentReason = reason
            };
        }
    }
}

using Surveillance.Application.DTOs;
using UPHC.SurveillanceDashboard.Models;

namespace Surveillance.Application.Interfaces.Services
{
    public interface IOutbreakDetectionService
    {
        Task<OutbreakAssessmentDto> AssessCaseAsync(int caseRecordId);

        Task<List<OutbreakDto>> GetConfirmedOutbreaksAsync(DateTime fromDate);

        Task<List<OutbreakDto>> GetSuspectedClustersAsync(DateTime fromDate);

        Task<List<OutbreakDto>> GetProbableOutbreaksAsync(DateTime fromDate);
    }
}

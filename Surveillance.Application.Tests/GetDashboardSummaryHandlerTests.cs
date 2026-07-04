using Moq;
using Xunit;
using Surveillance.Application.Features.Dashboard.Queries;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Application.DTOs;
using System.Threading;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using UPHC.SurveillanceDashboard.Models;

namespace Surveillance.Application.Tests
{
    public class GetDashboardSummaryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsDashboardDto_ComposedFromRepositoryTasks()
        {
            var mockRepo = new Mock<IRepository>();
            var mockOutbreakDetection = new Mock<IOutbreakDetectionService>();
            mockRepo.Setup(r => r.GetCommunicableCaseCountAsync(It.IsAny<DateTime>())).ReturnsAsync(10);
            mockOutbreakDetection.Setup(s => s.GetConfirmedOutbreaksAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<OutbreakDto>());
            mockOutbreakDetection.Setup(s => s.GetProbableOutbreaksAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<OutbreakDto>());
            mockOutbreakDetection.Setup(s => s.GetSuspectedClustersAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<OutbreakDto>());
            mockRepo.Setup(r => r.GetFacilityStatsAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<FacilityStatDto>());
            mockRepo.Setup(r => r.GetTrendDataAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<TrendPointDto>());
            mockRepo.Setup(r => r.GetDiseaseDistributionAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<DiseaseDistributionDto>());
            mockRepo.Setup(r => r.GetFacilityChartDataAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<FacilityChartDto>());

            var handler = new GetDashboardSummaryHandler(mockRepo.Object, mockOutbreakDetection.Object);
            var query = new GetDashboardSummaryQuery { Days = 7 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(10, result.TotalPatients);
            Assert.NotNull(result.ConfirmedOutbreaks);
            Assert.NotNull(result.ProbableOutbreaks);
            Assert.NotNull(result.SuspectedClusters);
        }
    }
}

using Moq;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Services;
using Surveillance.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Surveillance.Application.Tests
{
    public class OutbreakDetectionServiceTests
    {
        [Fact]
        public async Task GetConfirmedOutbreaksAsync_ReturnsConfirmedOutbreak_WhenFiveNearbyCasesHavePositiveLabs()
        {
            var service = CreateService(CreateCases(5, positiveCount: 5));

            var result = await service.GetConfirmedOutbreaksAsync(DateTime.UtcNow.AddDays(-14));

            Assert.Single(result);
            Assert.Equal("ConfirmedOutbreak", result[0].AlertLevel);
            Assert.Equal(5, result[0].ConfirmedPositiveCount);
        }

        [Fact]
        public async Task GetProbableOutbreaksAsync_ReturnsProbableOutbreak_WhenFiveNearbyCasesHaveFewerThanFivePositiveLabs()
        {
            var service = CreateService(CreateCases(5, positiveCount: 2));

            var result = await service.GetProbableOutbreaksAsync(DateTime.UtcNow.AddDays(-14));

            Assert.Single(result);
            Assert.Equal("ProbableOutbreak", result[0].AlertLevel);
            Assert.Equal(5, result[0].Count);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(4)]
        public async Task GetSuspectedClustersAsync_ReturnsSuspectedCluster_WhenThreeOrFourNearbyCasesExist(int caseCount)
        {
            var service = CreateService(CreateCases(caseCount, positiveCount: 0));

            var result = await service.GetSuspectedClustersAsync(DateTime.UtcNow.AddDays(-14));

            Assert.Single(result);
            Assert.Equal("SuspectedCluster", result[0].AlertLevel);
            Assert.Equal(caseCount, result[0].Count);
        }

        private static OutbreakDetectionService CreateService(List<OutbreakAssessmentCaseDto> cases)
        {
            var repository = new Mock<IRepository>();
            repository
                .Setup(r => r.GetRecentCommunicableCasesWithLocationAsync(
                    It.IsAny<string?>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(cases);

            return new OutbreakDetectionService(repository.Object);
        }

        private static List<OutbreakAssessmentCaseDto> CreateCases(int count, int positiveCount)
        {
            var cases = new List<OutbreakAssessmentCaseDto>();
            var today = DateTime.UtcNow.Date;

            for (var i = 0; i < count; i++)
            {
                cases.Add(new OutbreakAssessmentCaseDto
                {
                    CaseRecordId = i + 1,
                    DiseaseName = "Dengue",
                    Status = i < positiveCount ? CaseStatus.Confirmed : CaseStatus.Suspected,
                    OnsetDate = today.AddDays(-1),
                    DateReported = today,
                    Ward = "Ward 1",
                    Locality = "Locality 1",
                    FacilityName = i % 2 == 0 ? "UPHC A" : "UPHC B",
                    Latitude = 19.0760 + (i * 0.0001),
                    Longitude = 72.8777 + (i * 0.0001),
                    HasVerifiedPositiveLabResult = i < positiveCount
                });
            }

            return cases;
        }
    }
}

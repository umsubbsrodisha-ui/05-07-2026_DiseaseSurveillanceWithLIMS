using Bunit;
using MediatR;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Surveillance.Application.DTOs;
using Surveillance.Application.Features.Cases.Queries;
using Surveillance.Application.Features.Dashboard.Queries;
using Surveillance.Application.Features.Lab.Queries;
using Surveillance.Application.Features.Samples.Queries;
using Surveillance.Domain.Enums;
using UPHC.SurveillanceDashboard.Components.Pages;
using UPHC.SurveillanceDashboard.Models;

namespace Surveillance.Web.Tests;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Surveillance.Domain.Entities;

public class CriticalPageTests : BunitContext
{


    private static Mock<UserManager<ApplicationUser>> CreateMockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();

        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            Mock.Of<IOptions<IdentityOptions>>(),
            Mock.Of<IPasswordHasher<ApplicationUser>>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            Mock.Of<ILookupNormalizer>(),
            Mock.Of<IdentityErrorDescriber>(),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());
    }



    [Fact]
    public void Dashboard_Should_Render_Kpi_Cards()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        var mediator = new Mock<IMediator>();

        mediator.Setup(x => x.Send(It.IsAny<GetDashboardSummaryQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DashboardSummaryDto
            {
                TotalPatients = 10,
                ConfirmedOutbreaks = new List<OutbreakDto>
                {
                    new() { DiseaseName = "Dengue", FacilityName = "Unit-4", Count = 3, FirstCaseDate = DateTime.Today }
                },
                SuspectedClusters = new List<OutbreakDto>(),
                FacilityStats = new List<FacilityStatDto>(),
                TrendData = new List<TrendPointDto>(),
                DiseaseDistribution = new List<DiseaseDistributionDto>(),
                FacilityChart = new List<FacilityChartDto>()
            });

        mediator.Setup(x => x.Send(It.IsAny<GetFacilityDiseaseBreakdownQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FacilityDiseaseBreakdownDto>());

        Services.AddSingleton(mediator.Object);
        Services.AddSingleton<AuthenticationStateProvider>(new UiTestAuthStateProvider());

        var component = Render<Dashboard>();

        Assert.Contains("Surveillance Dashboard", component.Markup);
        Assert.Contains("Total Cases", component.Markup);
        Assert.Contains("Confirmed Outbreaks", component.Markup);
        Assert.Contains("Dengue", component.Markup);
    }

    [Fact]
    public void CaseDetails_Should_Render_Case_Data()
    {
        var mediator = new Mock<IMediator>();

        mediator.Setup(x => x.Send(It.IsAny<GetCaseByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CaseDetailsDto
            {
                Id = 101,
                PatientName = "John Doe",
                Phone = "9123456789",
                DiseaseName = "Dengue",
                Gender = "M",
                FacilityName = "UCHC Unit-4",
                IsCommunicable = true,
                CaseStatus = "Suspected",
                AddressOfPatient = "Unit 4"
        });

        Services.AddSingleton(mediator.Object);
        Services.AddSingleton<AuthenticationStateProvider>(new UiTestAuthStateProvider("Admin", 1));

        var component = Render<CaseDetails>(p => p.Add(x => x.id, 101));

        Assert.Contains("Dengue", component.Markup);
        Assert.Contains("John Doe", component.Markup);
        Assert.Contains("UCHC Unit-4", component.Markup);
        Assert.Contains("Communicable", component.Markup);
    }

    [Fact]
    public void SampleQueue_Should_Render_Samples_For_Admin()
    {
        var mediator = new Mock<IMediator>();

        mediator.Setup(x => x.Send(It.IsAny<GetSampleQueueQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<SampleQueueDto>
            {
                new()
                {
                    SampleId = Guid.NewGuid(),
                    CaseRecordId = 10,
                    PatientName = "Sample Patient",
                    DiseaseName = "Dengue",
                    FacilityId = 1,
                    SampleTypeName = "Blood",
                    SampleStatus = SampleStatus.PendingCollection.ToString(),
                    Barcode = "TMP-001",
                    CreatedAt = DateTime.UtcNow
                }
            });

        Services.AddSingleton(mediator.Object);
        Services.AddSingleton<AuthenticationStateProvider>(new UiTestAuthStateProvider("Admin", 1));

        var userManager = CreateMockUserManager();

        userManager.Setup(x => x.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>()))
            .ReturnsAsync(new ApplicationUser
            {
                Id = "test-user",
                UserName = "test-user",
                FacilityId = 1
            });

        Services.AddSingleton(userManager.Object);

        var component = Render<SampleQueue>();

        Assert.Contains("LT Sample Queue", component.Markup);
        Assert.Contains("Sample Patient", component.Markup);
        Assert.Contains("Dengue", component.Markup);
        Assert.Contains("Blood", component.Markup);
    }

    [Fact]
    public void LabWorkbench_Should_Render_Lab_Tests_For_Admin()
    {
        var mediator = new Mock<IMediator>();

        mediator.Setup(x => x.Send(It.IsAny<GetLabWorkbenchQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<LabWorkbenchDto>
            {
                new()
                {
                    CaseRecordLabTestId = Guid.NewGuid(),
                    CaseRecordId = 20,
                    PatientName = "Lab Patient",
                    DiseaseName = "Malaria",
                    FacilityId = 1,
                    SampleBarcode = "BAR-001",
                    SampleTypeName = "Blood",
                    SampleStatus = SampleStatus.Received.ToString(),
                    LabTestId = 1,
                    LabTestName = "CBC"
                }
            });

        Services.AddSingleton(mediator.Object);
        Services.AddSingleton<AuthenticationStateProvider>(new UiTestAuthStateProvider("Admin", 1));

        var userManager = CreateMockUserManager();
        
        userManager.Setup(x => x.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>()))
            .ReturnsAsync(new ApplicationUser
            {
                Id = "test-user",
                UserName = "test-user",
                FacilityId = 1
            });

        Services.AddSingleton(userManager.Object);


        var component = Render<LabWorkbench>();

        Assert.Contains("MB Lab Workbench", component.Markup);
        Assert.Contains("Lab Patient", component.Markup);
        Assert.Contains("Malaria", component.Markup);
        Assert.Contains("CBC", component.Markup);
    }
}
